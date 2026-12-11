using RouteKeeper.Saves;
using System.Text;

if (args is ["--authentic", var inputDirectory])
{
    var before = SaveInventory.Inspect(inputDirectory);
    var parsed = before.Where(x => x.Kind is SaveKind.Playthrough or SaveKind.PersistentEncounter or SaveKind.Recovery)
        .Select(x => SaveInventory.ReadLines(Path.Combine(inputDirectory, x.Name))).ToArray();
    var after = SaveInventory.Inspect(inputDirectory);
    if (!before.SequenceEqual(after)) throw new Exception("Input changed during read-only inspection.");
    if (parsed.Length == 0) throw new Exception("No supplied line saves inspected.");
    Console.WriteLine($"PASS: authentic read-only save inspection; {parsed.Length} line saves, {before.Count} recognized files; bytes unchanged; positional field mapping NOT_RUN");
    return;
}

var directory = Path.Combine(Path.GetTempPath(), "routekeeper-saves-" + Guid.NewGuid());
Directory.CreateDirectory(directory);
var checks = 0;
void Check(bool condition, string message) { if (!condition) throw new Exception(message); checks++; }
void RejectSave(string name, byte[] bytes, string diagnostic)
{
    var path = Path.Combine(directory, name);
    File.WriteAllBytes(path, bytes);
    try
    {
        SaveInventory.ReadLines(path);
        throw new Exception($"{name} accepted invalid input; expected {diagnostic}");
    }
    catch (InvalidDataException error)
    {
        Check(error.Message.Contains(name, StringComparison.Ordinal) &&
            error.Message.Contains(diagnostic, StringComparison.Ordinal), error.Message);
    }
}

var lines = Enumerable.Repeat("0.000000", 549).ToArray();
lines[0] = "NAME";
lines[1] = "1.000000";
lines[2] = "20.000000";
lines[30 + 202] = "7.000000";
lines[542] = "16.500000";
try
{
    File.WriteAllText(Path.Combine(directory, "file0"), string.Join("\r\n", lines) + "\r\n");
    File.WriteAllText(Path.Combine(directory, "system_information_962"), "synthetic history");
    var first = SaveInventory.Inspect(directory);
    var save = SaveInventory.ReadLines(Path.Combine(directory, "file0"));
    Check(save.Lines.SequenceEqual(lines) && save.Newline == "\r\n" && save.TrailingNewline, "CRLF file0 parsing");
    Check(save.Lines is not IList<string> { IsReadOnly: false }, "Validated save lines must not be mutable");
    Check(first.Count == 2 && first.Single(x => x.Name == "system_information_962").Kind == SaveKind.PermanentHistory, "classification");
    Check(SaveInventory.PermanentHistoryUnchanged(first, SaveInventory.Inspect(directory)), "read-only inventory");
    File.WriteAllText(Path.Combine(directory, "file0"), "reset");
    Check(SaveInventory.PermanentHistoryUnchanged(first, SaveInventory.Inspect(directory)), "ordinary reset does not imply history reset");
    File.Delete(Path.Combine(directory, "system_information_962"));
    Check(!SaveInventory.PermanentHistoryUnchanged(first, SaveInventory.Inspect(directory)), "deleted history detected");
    File.WriteAllText(Path.Combine(directory, "system_information_unknown"), "protected");
    Check(SaveInventory.Inspect(directory).Any(x => x.Kind == SaveKind.PermanentHistory), "unknown history protected");
    File.WriteAllText(Path.Combine(directory, "file0"), "bad\0data");
    try { SaveInventory.ReadLines(Path.Combine(directory, "file0")); throw new Exception("binary accepted"); }
    catch (InvalidDataException) { checks++; }
    string caseHistory=Path.Combine(directory,"SYSTEM_INFORMATION_963");File.WriteAllText(caseHistory,"synthetic case variant");
    var withCaseHistory=SaveInventory.Inspect(directory);
    Check(withCaseHistory.Any(x=>x.Name=="SYSTEM_INFORMATION_963"&&x.Kind==SaveKind.PermanentHistory),"Case-variant history must be conservatively protected");
    File.Delete(caseHistory);
    Check(!SaveInventory.PermanentHistoryUnchanged(withCaseHistory,SaveInventory.Inspect(directory)),"Case-variant history deletion must be detected");
    using(var exact=new MemoryStream(new byte[1024*1024].Select(_=>(byte)'a').ToArray()))
        Check(SaveInventory.ReadLines(exact).Lines[0].Length==1024*1024,"Exact byte bound must be accepted");
    using(var growing=new UnderreportedStream(new byte[1024*1024+1].Select(_=>(byte)'a').ToArray())){
        bool refused=false;try{SaveInventory.ReadLines(growing);}catch(InvalidDataException){refused=true;}
        Check(refused&&growing.CanRead,"Actual read bound, not reported Length; caller retains ownership");
    }

    RejectSave("file0", "NAME\n0\n"u8.ToArray(), "549 lines");
    RejectSave("file0", Encoding.UTF8.GetBytes(string.Join('\n', lines.Append("0"))), "549 lines");
    var malformed = (string[])lines.Clone();
    malformed[0] = " ";
    RejectSave("file0", Encoding.UTF8.GetBytes(string.Join('\n', malformed)), "line 1");
    malformed[0] = lines[0];
    malformed[11] = "-1";
    RejectSave("file0", Encoding.UTF8.GetBytes(string.Join('\n', malformed)), "line 12 (kill count)");
    malformed[11] = "1.5";
    RejectSave("file0", Encoding.UTF8.GetBytes(string.Join('\n', malformed)), "line 12 (kill count)");
    malformed[11] = "1.00000000000000000000000000001";
    RejectSave("file0", Encoding.UTF8.GetBytes(string.Join('\n', malformed)), "line 12 (kill count)");
    malformed[11] = lines[11];
    malformed[30 + 203] = "NaN";
    RejectSave("file0", Encoding.UTF8.GetBytes(string.Join('\n', malformed)), "line 234 (flag 203)");
    malformed[30 + 203] = "1e6";
    RejectSave("file0", Encoding.UTF8.GetBytes(string.Join('\n', malformed)), "line 234 (flag 203)");
    malformed[30 + 203] = "-1";
    RejectSave("file0", Encoding.UTF8.GetBytes(string.Join('\n', malformed)), "line 234 (flag 203)");

    RejectSave("file8", [], "empty");
    RejectSave("file8", " \n\n"u8.ToArray(), "empty");
    RejectSave("file8", "1\r\n2\n"u8.ToArray(), "mixed line endings at line 2");
    RejectSave("file8", "1\n2\r\n"u8.ToArray(), "mixed line endings at line 2");
    RejectSave("file8", "1\r2\r"u8.ToArray(), "bare carriage return at line 1");
    RejectSave("file8", "1\n\0\n"u8.ToArray(), "control character at line 2");
    RejectSave("file8", [0xCE], "invalid UTF-8");
    RejectSave("file8", [0xEF, 0xBB, 0xBF, 0xCE], "invalid UTF-8");
    RejectSave("file8", [0xFF, 0xFE, 0x31, 0x00, 0x00, 0xD8], "invalid UTF-16");
    RejectSave("file8", [0x00, 0x00, 0xFE, 0xFF, 0x00, 0x11, 0x00, 0x00], "invalid UTF-32");

    foreach (var encoding in new Encoding[] { new UTF8Encoding(true), Encoding.Unicode,
        Encoding.BigEndianUnicode, Encoding.UTF32, new UTF32Encoding(true, true) })
    {
        var path = Path.Combine(directory, "file0");
        File.WriteAllText(path, string.Join('\n', lines), encoding);
        var encoded = SaveInventory.ReadLines(path);
        Check(encoded.Lines.SequenceEqual(lines) && encoded.Newline == "\n" && !encoded.TrailingNewline,
            $"{encoding.EncodingName} BOM with LF and no final newline");
    }
    Console.WriteLine($"PASS: {checks} save preservation and validation checks (synthetic)");
}
finally { Directory.Delete(directory, true); }

sealed class UnderreportedStream(byte[] bytes):MemoryStream(bytes) { public override long Length=>0; }
