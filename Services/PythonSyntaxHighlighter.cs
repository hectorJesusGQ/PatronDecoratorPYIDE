using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace ProyectoIDE.Student.Services;

public static class PythonSyntaxHighlighter
{
    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        "and", "as", "assert", "async", "await", "break", "class", "continue", "def",
        "del", "elif", "else", "except", "False", "finally", "for", "from", "global",
        "if", "import", "in", "is", "lambda", "None", "nonlocal", "not", "or", "pass",
        "raise", "return", "True", "try", "while", "with", "yield"
    };

    public static FlowDocument BuildDocument(string text)
    {
        var document = new FlowDocument
        {
            FontFamily = new FontFamily("Consolas"),
            FontSize = 13,
            PagePadding = new Thickness(0),
            TextAlignment = TextAlignment.Left
        };

        var normalized = text.Replace("\r\n", "\n").Replace("\r", "\n");
        var lines = normalized.Split('\n');
        foreach (var line in lines)
        {
            var paragraph = new Paragraph { Margin = new Thickness(0) };
            AddHighlightedRuns(paragraph.Inlines, line);
            document.Blocks.Add(paragraph);
        }

        return document;
    }

    private static void AddHighlightedRuns(InlineCollection inlines, string line)
    {
        var index = 0;
        while (index < line.Length)
        {
            var remaining = line[index..];

            if (remaining.StartsWith('#'))
            {
                AddRun(inlines, remaining, Brushes.ForestGreen);
                break;
            }

            if (remaining[0] == '"' || remaining[0] == '\'')
            {
                var (token, length) = ReadStringLiteral(remaining);
                AddRun(inlines, token, Brushes.Brown);
                index += length;
                continue;
            }

            var identifierMatch = Regex.Match(remaining, "^[A-Za-z_][A-Za-z0-9_]*");
            if (identifierMatch.Success)
            {
                var token = identifierMatch.Value;
                AddRun(inlines, token, Keywords.Contains(token) ? Brushes.BlueViolet : Brushes.Black);
                index += token.Length;
                continue;
            }

            var numberMatch = Regex.Match(remaining, "^\\d+(?:\\.\\d+)?");
            if (numberMatch.Success)
            {
                var token = numberMatch.Value;
                AddRun(inlines, token, Brushes.DarkCyan);
                index += token.Length;
                continue;
            }

            AddRun(inlines, remaining[0].ToString(), Brushes.Black);
            index++;
        }
    }

    private static void AddRun(InlineCollection inlines, string text, Brush brush)
    {
        inlines.Add(new Run(text) { Foreground = brush });
    }

    private static (string Token, int Length) ReadStringLiteral(string text)
    {
        var quote = text[0];
        var index = 1;
        var escaped = false;

        while (index < text.Length)
        {
            var current = text[index];
            if (escaped)
            {
                escaped = false;
            }
            else if (current == '\\')
            {
                escaped = true;
            }
            else if (current == quote)
            {
                index++;
                break;
            }

            index++;
        }

        return (text[..Math.Min(index, text.Length)], Math.Min(index, text.Length));
    }
}
