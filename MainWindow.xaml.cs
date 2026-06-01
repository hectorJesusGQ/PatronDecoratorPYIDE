using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Documents;
using ProyectoIDE.Student.Models;
using ProyectoIDE.Student.Services;

namespace ProyectoIDE.Student;

public partial class MainWindow : Window
{
    private readonly ScriptSignatureStore signatureStore = new();
    private Script? currentScript;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void LoadButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Selecciona un script de Python",
            Filter = "Python (*.py)|*.py|Todos los archivos (*.*)|*.*"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        LoadScript(dialog.FileName);
    }

    private void SignButton_Click(object sender, RoutedEventArgs e)
    {
        if (currentScript is null)
        {
            return;
        }

        var signed = new SignedScriptDecorator(currentScript, signatureStore).Sign();
        SignatureBox.Text = $"Script firmado.\nHash: {signed.Signature}\nFecha: {signed.SignedAt:yyyy-MM-dd HH:mm:ss}";
        SignatureInfoText.Text = $"Firma guardada para: {System.IO.Path.GetFileName(currentScript.GetPath())}";
        StatusText.Text = "Firma guardada en el archivo local de firmas.";
    }

    private void VerifyButton_Click(object sender, RoutedEventArgs e)
    {
        if (currentScript is null)
        {
            return;
        }

        if (!File.Exists(currentScript.GetPath()))
        {
            StatusText.Text = "El archivo ya no existe en disco.";
            return;
        }

        var diskText = File.ReadAllText(currentScript.GetPath());
        currentScript = new PlainScript(currentScript.GetPath(), diskText);
        RefreshView();

        var signed = new SignedScriptDecorator(currentScript, signatureStore);
        var stored = signed.GetStoredSignature();

        if (stored is null)
        {
            SignatureBox.Text = "No hay una firma guardada para este script.";
            SignatureInfoText.Text = "No existe firma previa para este archivo.";
            StatusText.Text = "Primero firma el script.";
            return;
        }

        if (signed.VerifySignature())
        {
            SignatureBox.Text = $"Firma válida.\nHash: {stored.Signature}\nFirmado: {stored.SignedAt:yyyy-MM-dd HH:mm:ss}";
            SignatureInfoText.Text = $"Firma válida para: {System.IO.Path.GetFileName(currentScript.GetPath())}";
            StatusText.Text = "La firma coincide con el contenido actual del archivo.";
        }
        else
        {
            SignatureBox.Text = $"Firma inválida.\nFirma guardada: {stored.Signature}\nFirmado: {stored.SignedAt:yyyy-MM-dd HH:mm:ss}";
            SignatureInfoText.Text = $"El archivo cambió después de firmarse: {System.IO.Path.GetFileName(currentScript.GetPath())}";
            StatusText.Text = "El archivo fue modificado fuera de la aplicación o ya no coincide.";
        }
    }

    private void LoadScript(string filePath)
    {
        var text = File.ReadAllText(filePath);
        currentScript = new PlainScript(filePath, text);
        RefreshView();

        SignButton.IsEnabled = true;
        VerifyButton.IsEnabled = true;
        SignatureInfoText.Text = $"Archivo cargado: {System.IO.Path.GetFileName(filePath)}";
        SignatureBox.Text = "Listo para firmar o verificar.";
        StatusText.Text = "Script cargado.";
    }

    private void RefreshView()
    {
        if (currentScript is null)
        {
            return;
        }

        PathBox.Text = currentScript.GetPath();
        RawScriptBox.Text = currentScript.GetText();

        var formatted = new ScriptFormattedDecorator(currentScript);
        HighlightedBox.Document = formatted.GetFormattedDocument();
    }
}
