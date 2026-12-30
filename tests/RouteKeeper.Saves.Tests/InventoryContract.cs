using RouteKeeper.Saves;

static class InventoryContract
{
    public static void Run()
    {
        var root = Path.Combine(Path.GetTempPath(), "inventory-contract-" + Guid.NewGuid());
        Directory.CreateDirectory(root);
        void Check(bool value, string message) { if (!value) throw new Exception(message); }
        void Reject<T>(Action action) where T : Exception
        {
            try { action(); } catch (T) { return; }
            throw new Exception($"Expected {typeof(T).Name}");
        }
        string FileAt(string name) => Path.Combine(root, name);
        try
        {
            Check(SaveInventory.Inspect(root).Count == 0, "empty inventory");
            Reject<DirectoryNotFoundException>(() => SaveInventory.Inspect(FileAt("missing")));
            File.WriteAllText(FileAt("unrelated"), "ignored");
            File.WriteAllText(FileAt("system_information_future"), "history");
            var inventory = SaveInventory.Inspect(root);
            Check(inventory.Count == 1 && inventory[0].Kind == SaveKind.PermanentHistory, "unknown history and ignored file");
            if (OperatingSystem.IsLinux())
            {
                File.CreateSymbolicLink(FileAt("file0"), FileAt("unrelated"));
                Reject<IOException>(() => SaveInventory.Inspect(root));
                File.Delete(FileAt("file0"));
            }
            var path = FileAt("file0");
            File.WriteAllBytes(path, new byte[1024 * 1024 + 1]);
            Reject<InvalidDataException>(() => SaveInventory.ReadLines(path));
            File.WriteAllBytes(path, new byte[] { 65, 0, 66 });
            Reject<InvalidDataException>(() => SaveInventory.ReadLines(path));
            File.WriteAllText(path, "a\rb");
            Reject<InvalidDataException>(() => SaveInventory.ReadLines(path));
            File.WriteAllBytes(path, new byte[] { 0xef, 0xbb, 0xbf, 65, 13, 10, 66, 13, 10 });
            var lines = SaveInventory.ReadLines(path);
            Check(lines.Lines.SequenceEqual(new[] { "A", "B" }) && lines.Newline == "\r\n" && lines.TrailingNewline, "BOM and CRLF");
            File.WriteAllText(path, "A\nB");
            lines = SaveInventory.ReadLines(path);
            Check(lines.Lines.SequenceEqual(new[] { "A", "B" }) && lines.Newline == "\n" && !lines.TrailingNewline, "no trailing newline");
            File.WriteAllText(path, "A\n\n");
            lines = SaveInventory.ReadLines(path);
            Check(lines.Lines.SequenceEqual(new[] { "A", "" }) && lines.TrailingNewline, "trailing blank line");
            var h = new SaveEntry("system_information_963", SaveKind.PermanentHistory, 4, "hash");
            var play = new SaveEntry("file0", SaveKind.Playthrough, 1, "old");
            var before = new[] { h, play };
            Check(SaveInventory.PermanentHistoryUnchanged(before, new[] { h, play with { Bytes = 2, Sha256 = "new" } }), "playthrough ignored");
            foreach (var changed in new[] { h with { Name = "system_information_962" }, h with { Bytes = 5 }, h with { Sha256 = "other" } })
                Check(!SaveInventory.PermanentHistoryUnchanged(before, new[] { changed, play }), "history change detected");
            Check(!SaveInventory.PermanentHistoryUnchanged(before, new[] { play }), "history removal detected");
            Check(!SaveInventory.PermanentHistoryUnchanged(before, new[] { h, play, h with { Name = "system_information_new" } }), "history addition detected");
            Console.WriteLine("PASS: adversarial save inventory contract (synthetic)");
        }
        finally { Directory.Delete(root, true); }
    }
}
