using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using RouteKeeper.Beta;

static class ReportsScreenshotContract
{
    public static int Run(string root, ScenarioCatalog catalog)
    {
        int checks = 0;
        void Check(bool ok, string name) { if (!ok) throw new Exception(name); checks++; Console.WriteLine("PASS " + name); }
        void Refuses(Action action, string name)
        {
            try { action(); }
            catch (Exception e) when (e is IOException or InvalidDataException or InvalidOperationException or ArgumentException or JsonException) { Check(true, name); return; }
            throw new Exception("Accepted: " + name);
        }
        byte[] png = Png();
        foreach (int length in new[] { 0, 8, 32, 33, 44 })
            Refuses(() => Screenshot.Sanitize(png[..length]), "PNG truncation " + length);
        Refuses(() => Screenshot.ValidateDimensions(png[..32]), "header truncated before 33 bytes");
        var bad = png.ToArray(); bad[0] ^= 1;
        Refuses(() => Screenshot.ValidateDimensions(bad), "bad PNG signature");
        bad = png.ToArray(); bad[11] = 12;
        Refuses(() => Screenshot.ValidateDimensions(bad), "invalid IHDR length");
        bad = png.ToArray(); bad[12] = (byte)'X';
        Refuses(() => Screenshot.ValidateDimensions(bad), "invalid IHDR type");
        bad = png.ToArray(); bad[29] ^= 1;
        Refuses(() => Screenshot.ValidateDimensions(bad), "invalid IHDR CRC");
        bad = png.ToArray(); bad[^1] ^= 1;
        Refuses(() => Screenshot.Sanitize(bad), "invalid chunk CRC");
        foreach (var (w, h) in new[] { (0u, 1u), (8193u, 1u), (8192u, 8192u), (uint.MaxValue, 1u) })
            Refuses(() => Screenshot.ValidateDimensions(Png(w, h)), $"invalid dimensions {w}x{h}");
        byte[] metadata = Png(metadata: true);
        byte[] clean = Screenshot.Sanitize(metadata);
        Check(clean.SequenceEqual(Screenshot.Sanitize(png)), "all ancillary metadata removed while preserving pixel data");
        using (var compressed = new MemoryStream(clean, 41, (int)BinaryPrimitives.ReadUInt32BigEndian(clean.AsSpan(33, 4))))
        using (var inflater = new ZLibStream(compressed, CompressionMode.Decompress))
        using (var decoded = new MemoryStream())
        { inflater.CopyTo(decoded); Check(decoded.ToArray().SequenceEqual(new byte[] { 0, 12, 34, 56, 255 }), "sanitized PNG decompresses to original RGBA pixel"); }
        byte[] max = Png(padding: Screenshot.MaximumBytes - png.Length - 12);
        Check(max.Length == Screenshot.MaximumBytes && Screenshot.Sanitize(max).SequenceEqual(clean), "PNG exactly at byte cap accepted and sanitized");
        Refuses(() => Screenshot.ValidateDimensions([..max, 0]), "PNG above byte cap refused");
        Refuses(() => Screenshot.Sanitize([..max, 0]), "sanitizer refuses PNG above byte cap");

        string files = Path.Combine(root, "owned-contract"); Directory.CreateDirectory(files);
        string target = Path.Combine(files, "record"); File.WriteAllBytes(target, [1, 2, 3, 4]);
        Check(OwnedFiles.Read(target, 4).SequenceEqual(new byte[] { 1, 2, 3, 4 }), "Read accepts exact cap");
        Refuses(() => OwnedFiles.Read(target, 3), "Read refuses cap plus one");
        Refuses(() => OwnedFiles.Create(target, [9]), "Create refuses existing file");
        Refuses(() => OwnedFiles.CommitNew(target, [9]), "CommitNew refuses existing file");
        Check(File.ReadAllBytes(target).SequenceEqual(new byte[] { 1, 2, 3, 4 }) && Directory.GetFiles(files, "*.pending-*").Length == 0, "failed CommitNew preserves target and cleans temporary file");
        string directoryTarget = Path.Combine(files, "directory-target"); Directory.CreateDirectory(directoryTarget);
        Refuses(() => OwnedFiles.Replace(directoryTarget, [9]), "Replace refuses directory target");
        Check(Directory.Exists(directoryTarget) && Directory.GetFiles(files, "*.pending-*").Length == 0, "failed Replace preserves target and cleans temporary file");
        OwnedFiles.Replace(target, [7, 8]); Check(File.ReadAllBytes(target).SequenceEqual(new byte[] { 7, 8 }), "Replace publishes complete contents");
        string fresh = Path.Combine(files, "fresh"); OwnedFiles.CommitNew(fresh, [5, 6]);
        Check(File.ReadAllBytes(fresh).SequenceEqual(new byte[] { 5, 6 }), "CommitNew publishes complete contents");
        if (!OperatingSystem.IsWindows())
        {
            string link = Path.Combine(files, "link"); File.CreateSymbolicLink(link, target);
            Refuses(() => OwnedFiles.NoLinks(link), "NoLinks refuses file symlink");
            string parent = Path.Combine(files, "parent-link"); Directory.CreateSymbolicLink(parent, files);
            Refuses(() => OwnedFiles.NoLinks(Path.Combine(parent, "child")), "NoLinks refuses symlink in parent");
        }

        var store = new SessionStore(Path.Combine(root, "report-contract-sessions"), catalog);
        var session = store.Create(new SessionConfiguration("en", "Passive", "secret-build", "secret-version", "secret-display"));
        session = store.Record(session.Id, session.Revision, "f10", "exercise", TestResult.PASS, "secret observation");
        session = store.Attach(session.Id, session.Revision, "f10", "exercise", png, false);
        var unreviewed = session.Attachments[0];
        session = store.Attach(session.Id, session.Revision, "f10", "confirm", Png(color: 99), true);
        var reviewed = session.Attachments[1];
        session = store.ReportBug(session.Id, session.Revision, "f10", "confirm", "secret expected", "secret actual", "secret reproduction", "P2", [reviewed.Id]);
        var summary = Reports.Summarize(session, catalog).Single(x => x.Id == "f10");
        Check(summary.HumanExecutionStatus == "IN_PROGRESS" && summary.HumanReportedResult == TestResult.NOT_RUN, "summary reflects partially executed scenario");
        Check(Reports.Coverage(session, catalog).Single(x => x.Dimension == "Total").Total == catalog.Scenarios.Length, "coverage counts catalog scenarios");
        var report = Reports.Build(session, catalog, new(true, ["secret"]));
        Check(report.Evidence.Length == 1 && report.Evidence[0].Id == reviewed.Id, "Build includes only reviewed evidence");
        string export = Path.Combine(root, "report-contract-export");
        Reports.Export(store, session.Id, session.Revision, catalog, export, new(true, ["secret"]));
        Reports.VerifyExport(export);
        foreach (string name in new[] { "report.json", "report.html", "summary.csv" })
            Check(!File.ReadAllText(Path.Combine(export, name)).Contains("secret", StringComparison.OrdinalIgnoreCase), "export redacts text in " + name);
        Check(!File.Exists(Path.Combine(export, unreviewed.Id + ".png")), "unreviewed screenshot omitted from export");
        string image = Path.Combine(export, reviewed.Id + ".png");
        Check(File.Exists(image) && OwnedFiles.HashFile(image) == reviewed.Sha256, "reviewed export screenshot matches recorded hash");
        Refuses(() => Reports.Export(store, session.Id, session.Revision, catalog, export, new(true, [])), "export refuses existing directory");
        if (!OperatingSystem.IsWindows())
        {
            string link = Path.Combine(root, "report-contract-link"); Directory.CreateSymbolicLink(link, files);
            Refuses(() => Reports.Export(store, session.Id, session.Revision, catalog, Path.Combine(link, "export"), new(false, [])), "export refuses symlinked parent");
            Refuses(() => Reports.Export(store, session.Id, session.Revision, catalog, link, new(false, [])), "export refuses symlink target");
        }
        string json = Path.Combine(export, "report.json"); byte[] original = File.ReadAllBytes(json); File.AppendAllText(json, " ");
        Refuses(() => Reports.VerifyExport(export), "verification detects changed report JSON"); File.WriteAllBytes(json, original);
        byte[] originalImage = File.ReadAllBytes(image); File.AppendAllText(image, "tampered");
        Refuses(() => Reports.VerifyExport(export), "verification detects changed screenshot"); File.WriteAllBytes(image, originalImage);
        File.Delete(image); Refuses(() => Reports.VerifyExport(export), "verification detects missing screenshot"); File.WriteAllBytes(image, originalImage);
        File.Delete(json); Refuses(() => Reports.VerifyExport(export), "verification detects missing report JSON");
        return checks;
    }

    static byte[] Png(uint width = 1, uint height = 1, bool metadata = false, int padding = -1, byte color = 12)
    {
        using var output = new MemoryStream(); output.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        byte[] header = new byte[13]; BinaryPrimitives.WriteUInt32BigEndian(header, width); BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(4), height); header[8] = 8; header[9] = 6;
        Chunk(output, "IHDR", header);
        if (metadata) foreach (string type in new[] { "tEXt", "iTXt", "zTXt", "eXIf" }) Chunk(output, type, Encoding.ASCII.GetBytes("private metadata"));
        if (padding >= 0) Chunk(output, "tEXt", new byte[padding]);
        using var compressed = new MemoryStream();
        using (var zip = new ZLibStream(compressed, CompressionLevel.SmallestSize, true)) zip.Write(new byte[] { 0, color, 34, 56, 255 });
        Chunk(output, "IDAT", compressed.ToArray()); Chunk(output, "IEND", []); return output.ToArray();
    }
    static void Chunk(Stream output, string type, byte[] payload)
    {
        Span<byte> number = stackalloc byte[4]; BinaryPrimitives.WriteInt32BigEndian(number, payload.Length); output.Write(number);
        byte[] bytes = [..Encoding.ASCII.GetBytes(type), ..payload]; output.Write(bytes);
        uint crc = uint.MaxValue;
        foreach (byte b in bytes) { crc ^= b; for (int i = 0; i < 8; i++) crc = (crc >> 1) ^ ((crc & 1) != 0 ? 0xedb88320u : 0u); }
        BinaryPrimitives.WriteUInt32BigEndian(number, ~crc); output.Write(number);
    }
}
