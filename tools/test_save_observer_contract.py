"""Subprocess contracts using synthetic data only; no game files or network."""
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys

import pytest

TOOLS = Path(__file__).resolve().parent
SCRIPT = TOOLS / 'save_observer.py'
# The real source hashes cannot be synthesized. Substitute only source provenance and
# the private root in a separate process; parsing, file guards and CLI remain real.
HARNESS = """
import sys
from pathlib import Path
sys.path.insert(0, sys.argv.pop(1))
import save_observer as observer
observer.s.ROOT = Path(sys.argv.pop(1))
observer.source_contract = lambda original, sources: observer.SOURCES
raise SystemExit(observer.main())
"""


def snapshot_tree(root):
    result = {}
    for path in sorted(root.rglob('*')):
        stat = path.lstat()
        if path.is_symlink():
            value = ('link', os.readlink(path))
        elif path.is_file():
            value = ('file', hashlib.sha256(path.read_bytes()).hexdigest())
        else:
            value = ('directory',)
        result[str(path.relative_to(root))] = (value, stat.st_mtime_ns)
    return result


def invoke(root, snapshot, *, synthetic=True, expected=None, original=None):
    digest = expected if expected is not None else hashlib.sha256(snapshot.read_bytes()).hexdigest()
    command = [sys.executable, '-B']
    if synthetic:
        command += ['-c', HARNESS, str(TOOLS), str(root)]
    else:
        command += [str(SCRIPT)]
    command += ['--snapshot', str(snapshot), '--expected-sha256', digest,
                '--original', str(original or root / 'original'), '--sources', str(root)]
    return subprocess.run(command, capture_output=True, text=True, check=False, cwd=root)


@pytest.fixture
def saves(tmp_path):
    root = tmp_path / 'private'
    directory = root / '.research' / 'save'
    directory.mkdir(parents=True)
    lines = ['SYNTHETIC'] + ['0'] * 548
    lines[1], lines[2] = '1', '20'
    (directory / 'file0').write_bytes(('\n'.join(lines) + '\n').encode())
    (directory / 'undertale.ini').write_bytes(b'[General]\n')
    (directory / 'system_information_963').write_bytes(b'history')
    return root, directory


def test_success_is_read_only_and_deterministic(saves):
    root, directory = saves
    before = snapshot_tree(root)
    first = invoke(root, directory / 'file0')
    second = invoke(root, directory / 'file0')
    assert first.returncode == second.returncode == 0, (first.stderr, second.stderr)
    assert first.stdout == second.stdout
    assert json.loads(first.stdout)['result'] == 'SAVED_STATE_OBSERVED'
    assert str(root) not in first.stdout + first.stderr
    assert snapshot_tree(root) == before


def test_symlink_refused_without_changes(saves):
    root, directory = saves
    (directory / 'file0').rename(directory / 'target')
    try:
        (directory / 'file0').symlink_to(directory / 'target')
    except (OSError, NotImplementedError):
        pytest.skip('symlinks unavailable')
    before = snapshot_tree(root)
    result = invoke(root, directory / 'file0')
    assert result.returncode != 0
    assert 'link' in result.stderr.lower()
    assert str(root) not in result.stdout + result.stderr
    assert snapshot_tree(root) == before


def test_missing_and_invalid_inputs_are_private_and_read_only(saves):
    root, directory = saves
    file = directory / 'file0'
    file.write_bytes(b'invalid')
    before = snapshot_tree(root)
    for snapshot, digest in [(file, hashlib.sha256(b'invalid').hexdigest()),
                             (directory / 'missing', '0' * 64), (file, 'bad')]:
        result = invoke(root, snapshot, expected=digest)
        assert result.returncode != 0
        assert json.loads(result.stderr)['result'] == 'BLOCKED'
        assert str(root) not in result.stdout + result.stderr
    assert snapshot_tree(root) == before


def test_cli_rejects_external_snapshot_without_changes(saves):
    root, directory = saves
    before = snapshot_tree(root)
    result = invoke(root, directory / 'file0', synthetic=False)
    assert result.returncode != 0
    assert json.loads(result.stderr)['reason']
    assert str(root) not in result.stdout + result.stderr
    assert snapshot_tree(root) == before


def test_os_errors_do_not_leak_absolute_paths(saves):
    root, directory = saves
    file = directory / 'file0'
    # A regular file used as a parent causes lstat to raise ENOTDIR.
    before = snapshot_tree(root)
    result = invoke(root, file / 'child', expected='0' * 64)
    assert result.returncode != 0
    assert json.loads(result.stderr)['reason']
    assert str(root) not in result.stdout + result.stderr
    assert snapshot_tree(root) == before
