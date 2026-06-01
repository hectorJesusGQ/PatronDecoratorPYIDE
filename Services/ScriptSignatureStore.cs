using System.IO;
using System.Security.Cryptography;
using System.Text;
using ProyectoIDE.Student.Models;

namespace ProyectoIDE.Student.Services;

public sealed class ScriptSignatureStore
{
    private const string SignatureKey = "ProyectoIDE.Student.ScriptSignatureKey";
    private readonly string storePath;

    public ScriptSignatureStore()
    {
        // Store signatures.csv in the current working directory (project folder when running from IDE)
        var folder = Directory.GetCurrentDirectory();
        Directory.CreateDirectory(folder);
        storePath = Path.Combine(folder, "signatures.csv");
    }

    public static string ComputeSignature(string text)
    {
        var normalized = NormalizeNewlines(text);
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SignatureKey));
        var bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public void Save(SignatureRecord record)
    {
        var records = LoadAll()
            .Where(item => !string.Equals(item.ScriptPath, record.ScriptPath, StringComparison.OrdinalIgnoreCase))
            .ToList();

        records.Add(record);
        WriteAll(records);
    }

    public bool TryGet(string scriptPath, out SignatureRecord record)
    {
        record = LoadAll().FirstOrDefault(item => string.Equals(item.ScriptPath, scriptPath, StringComparison.OrdinalIgnoreCase))!;
        return record is not null;
    }

    private List<SignatureRecord> LoadAll()
    {
        if (!File.Exists(storePath))
        {
            return new List<SignatureRecord>();
        }

        var records = new List<SignatureRecord>();
        foreach (var line in File.ReadAllLines(storePath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(';');
            if (parts.Length < 3)
            {
                continue;
            }

            if (!DateTimeOffset.TryParse(parts[2], out var signedAt))
            {
                signedAt = DateTimeOffset.MinValue;
            }

            records.Add(new SignatureRecord(parts[0], parts[1], signedAt));
        }

        return records;
    }

    private void WriteAll(IEnumerable<SignatureRecord> records)
    {
        var lines = records.Select(record => string.Join(';', record.ScriptPath, record.Signature, record.SignedAt.ToString("o")));
        File.WriteAllLines(storePath, lines);
    }

    private static string NormalizeNewlines(string value)
    {
        return value.Replace("\r\n", "\n").Replace("\r", "\n");
    }
}
