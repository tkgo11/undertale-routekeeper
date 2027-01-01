"""Synthetic content drift tests; no repository creation or game access."""
import copy
import json
import sys
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch
import audit_inventory as audit


class Inventory(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory(); self.addCleanup(self.tmp.cleanup)
        self.root = Path(self.tmp.name)
        (self.root / 'source.txt').write_text('REVIEWED SYNTHETIC ONLY', encoding='utf-8', newline='\n')
        self.paths = {'source.txt', audit.MANIFEST}
        self.row = dict(path='source.txt', method='MANUAL_FULL_TEXT', inspection='COMPLETE', verification='PASS', **audit.facts(self.root, 'source.txt'))
        self.manifest = dict(files=[self.row, dict(path=audit.MANIFEST, method='SELF_MANIFEST_FULL_SET_CHECK', inspection='COMPLETE')],
                             files_count=2, coverage_counts={'MANUAL_FULL_TEXT': 1, 'SELF_MANIFEST_FULL_SET_CHECK': 1})

    def check(self, manifest=None, reviewed=None):
        with patch.object(audit, 'tracked', return_value=self.paths), patch.object(audit.subprocess, 'check_output', return_value=b'baseline-head\n'):
            return audit.reconcile(self.root, manifest or self.manifest, reviewed)

    def test_complete_set_and_content(self):
        self.assertEqual(self.check(), self.manifest)

    def test_unsafe_manifest_and_reviewed_paths(self):
        for path in ['/outside/file', '../outside', 'nested/../source.txt',
                     r'C:\outside\file', r'C:relative', r'\\server\share\file', r'nested\..\file']:
            with self.subTest(path=path):
                manifest = copy.deepcopy(self.manifest)
                manifest['files'].append(dict(path=path))
                with self.assertRaisesRegex(ValueError, 'Unsafe audit path'):
                    self.check(manifest)
                with self.assertRaisesRegex(ValueError, 'Unsafe audit path'):
                    self.check(reviewed={path})

    def test_symlink_escaping_root_rejected(self):
        with tempfile.TemporaryDirectory() as outside:
            (self.root / 'escape').symlink_to(outside, target_is_directory=True)
            manifest = copy.deepcopy(self.manifest)
            manifest['files'].append(dict(path='escape/file.txt'))
            with self.assertRaisesRegex(ValueError, 'Unsafe audit path'):
                self.check(manifest)
            with self.assertRaisesRegex(ValueError, 'Unsafe audit path'):
                self.check(reviewed={'escape/file.txt'})

    def test_valid_nested_path(self):
        (self.root / 'nested').mkdir()
        (self.root / 'nested' / 'file.txt').write_text('nested', encoding='utf-8', newline='\n')
        self.paths.add('nested/file.txt')
        self.manifest['files'].append(dict(path='nested/file.txt', method='MANUAL_FULL_TEXT',
                                           inspection='COMPLETE', **audit.facts(self.root, 'nested/file.txt')))
        self.manifest['files_count'] += 1
        self.manifest['coverage_counts']['MANUAL_FULL_TEXT'] += 1
        self.assertEqual(self.check(), self.manifest)
        self.assertEqual(self.check(reviewed={'nested/file.txt'})['files_count'], 3)

    def test_audit_mode_reports_unsafe_path_without_writing_manifest(self):
        file = self.root / audit.MANIFEST
        file.parent.mkdir()
        self.manifest['files'].append(dict(path='../outside'))
        original = json.dumps(self.manifest)
        file.write_text(original, encoding='utf-8', newline='\n')
        with patch.object(audit, 'ROOT', self.root), patch.object(audit, 'tracked', return_value=self.paths), \
                patch.object(sys, 'argv', ['audit_inventory.py']):
            with self.assertRaisesRegex(ValueError, 'Unsafe audit path'):
                audit.main()
        self.assertEqual(file.read_text(encoding='utf-8'), original)

    def test_unreviewed_changes_cannot_be_blessed_by_refresh(self):
        (self.root / 'source.txt').write_text('CHANGED', encoding='utf-8', newline='\n')
        with self.assertRaises(ValueError): self.check()
        with self.assertRaises(ValueError): self.check(reviewed=set())
        fresh = self.check(reviewed={'source.txt'})
        self.check(fresh)
        self.assertNotEqual(fresh['files'][1]['sha256'], self.row['sha256'])

    def test_missing_extra_duplicate_and_incomplete_records_refused(self):
        for change in ['missing', 'extra', 'duplicate', 'incomplete']:
            m = copy.deepcopy(self.manifest)
            if change == 'missing': m['files'].pop()
            if change == 'extra': m['files'].append(dict(path='../not-a-tracked-file'))
            if change == 'duplicate': m['files'].append(dict(self.row))
            if change == 'incomplete': m['files'][0]['inspection'] = 'NOT_REVIEWED'
            with self.subTest(change=change), self.assertRaises(ValueError): self.check(m)


if __name__ == '__main__':
    unittest.main()
