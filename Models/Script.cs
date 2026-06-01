using System.Windows.Documents;
using ProyectoIDE.Student.Services;

namespace ProyectoIDE.Student.Models;

public abstract class Script
{
    protected Script(string filePath, string text)
    {
        FilePath = filePath;
        Text = text;
    }

    public string FilePath { get; }
    public string Text { get; }

    public virtual string GetPath() => FilePath;
    public virtual string GetText() => Text;
}

public class PlainScript : Script
{
    public PlainScript(string filePath, string text)
        : base(filePath, text)
    {
    }
}

public abstract class ScriptDecorator : Script
{
    protected ScriptDecorator(Script inner)
        : base(inner.GetPath(), inner.GetText())
    {
        Inner = inner;
    }

    protected Script Inner { get; }

    public override string GetPath() => Inner.GetPath();
    public override string GetText() => Inner.GetText();
}

public class SignedScriptDecorator : ScriptDecorator
{
    private readonly ScriptSignatureStore store;

    public SignedScriptDecorator(Script inner, ScriptSignatureStore store)
        : base(inner)
    {
        this.store = store;
    }

    public SignatureRecord Sign()
    {
        var record = new SignatureRecord(
            GetPath(),
            ScriptSignatureStore.ComputeSignature(GetText()),
            DateTimeOffset.UtcNow);

        store.Save(record);
        return record;
    }

    public bool VerifySignature()
    {
        return store.TryGet(GetPath(), out var stored) &&
               string.Equals(stored.Signature, ScriptSignatureStore.ComputeSignature(GetText()), StringComparison.Ordinal);
    }

    public SignatureRecord? GetStoredSignature()
    {
        return store.TryGet(GetPath(), out var stored) ? stored : null;
    }
}

public class ScriptFormattedDecorator : ScriptDecorator
{
    public ScriptFormattedDecorator(Script inner)
        : base(inner)
    {
    }

    public FlowDocument GetFormattedDocument() => PythonSyntaxHighlighter.BuildDocument(GetText());
}

public class SignatureRecord
{
    public SignatureRecord(string scriptPath, string signature, DateTimeOffset signedAt)
    {
        ScriptPath = scriptPath;
        Signature = signature;
        SignedAt = signedAt;
    }

    public string ScriptPath { get; }
    public string Signature { get; }
    public DateTimeOffset SignedAt { get; }
}
