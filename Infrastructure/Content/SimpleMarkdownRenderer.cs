using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using MathlasCSharp.Application.Abstractions;

namespace MathlasCSharp.Infrastructure.Content;

public sealed partial class SimpleMarkdownRenderer : IMarkdownRenderer
{
    public string Render(string markdown)
    {
        var normalized = markdown.Replace("\r\n", "\n");
        var context = new RenderContext();
        return RenderBlocks(normalized, context);
    }

    private static string RenderBlocks(string markdown, RenderContext context)
    {
        var html = new StringBuilder();
        var lines = markdown.Split('\n');

        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index].TrimEnd();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var environmentMatch = EnvironmentBoxStartRegex().Match(line.Trim());
            if (environmentMatch.Success)
            {
                var environmentName = environmentMatch.Groups["name"].Value;
                var environment = ResolveEnvironment(environmentName);
                var title = environmentMatch.Groups["title"].Value.Trim();
                var environmentNumber = ++context.EnvironmentIndex;
                var environmentBody = new StringBuilder();
                index++;

                while (index < lines.Length && lines[index].Trim() != $"</{environmentName}>")
                {
                    environmentBody.AppendLine(lines[index]);
                    index++;
                }

                html.Append("<div class=\"math-env math-env--")
                    .Append(environment.CssName)
                    .Append("\"><div class=\"math-env__title\"><span class=\"math-env__label\">")
                    .Append(WebUtility.HtmlEncode(environment.Label))
                    .Append(' ')
                    .Append(environmentNumber)
                    .Append('.')
                    .Append("</span>");

                if (!string.IsNullOrWhiteSpace(title))
                {
                    html.Append("<span class=\"math-env__name\">(")
                        .Append(WebUtility.HtmlEncode(title))
                        .Append(")</span>");
                }

                html.Append("</div>")
                    .Append("<div class=\"math-env__body\">")
                    .Append(RenderBlocks(environmentBody.ToString(), context))
                    .Append("</div>")
                    .AppendLine("</div>");
                continue;
            }

            var proofMatch = ProofStartRegex().Match(line.Trim());
            if (proofMatch.Success)
            {
                var proofLabel = proofMatch.Groups["label"].Success ? proofMatch.Groups["label"].Value : "Proof";
                var proofBody = new StringBuilder();
                index++;

                while (index < lines.Length && lines[index].Trim() != "</Proof>")
                {
                    proofBody.AppendLine(lines[index]);
                    index++;
                }

                html.Append("<div class=\"math-proof\"><span class=\"math-proof__title\">")
                    .Append(WebUtility.HtmlEncode(proofLabel))
                    .Append(".</span>")
                    .Append(RenderBlocks(proofBody.ToString(), context))
                    .Append("<span class=\"math-proof__qed\">□</span></div>");
                continue;
            }

            var bracketMathMatch = SingleLineBracketMathRegex().Match(line.Trim());
            if (bracketMathMatch.Success)
            {
                html.Append("<div class=\"math-block\">")
                    .Append(WebUtility.HtmlEncode(bracketMathMatch.Groups["body"].Value.Trim()))
                    .AppendLine("</div>");
                continue;
            }

            if (line == "$$" || line.TrimStart().StartsWith(@"\[", StringComparison.Ordinal))
            {
                var isBracketMath = line.TrimStart().StartsWith(@"\[", StringComparison.Ordinal);
                var closingMarker = line == "$$" ? "$$" : @"\]";
                var math = new StringBuilder();

                if (isBracketMath)
                {
                    var firstLine = line.TrimStart()[2..].Trim();
                    if (!string.IsNullOrWhiteSpace(firstLine))
                    {
                        math.AppendLine(firstLine);
                    }
                }

                index++;

                while (index < lines.Length && lines[index].Trim() != closingMarker)
                {
                    var mathLine = lines[index];
                    var closingIndex = mathLine.IndexOf(closingMarker, StringComparison.Ordinal);
                    if (closingIndex >= 0)
                    {
                        math.AppendLine(mathLine[..closingIndex]);
                        break;
                    }

                    math.AppendLine(mathLine);
                    index++;
                }

                html.Append("<div class=\"math-block\">")
                    .Append(WebUtility.HtmlEncode(math.ToString().Trim()))
                    .AppendLine("</div>");
                continue;
            }

            if (line.StartsWith("### ", StringComparison.Ordinal))
            {
                html.Append("<h3>").Append(RenderInline(line[4..])).AppendLine("</h3>");
                continue;
            }

            if (line.StartsWith("## ", StringComparison.Ordinal))
            {
                html.Append("<h2>").Append(RenderInline(line[3..])).AppendLine("</h2>");
                continue;
            }

            if (line.StartsWith("# ", StringComparison.Ordinal))
            {
                html.Append("<h1>").Append(RenderInline(line[2..])).AppendLine("</h1>");
                continue;
            }

            if (OrderedListRegex().IsMatch(line.TrimStart()))
            {
                html.AppendLine("<ol>");
                while (index < lines.Length && OrderedListRegex().IsMatch(lines[index].TrimStart()))
                {
                    var listMatch = OrderedListRegex().Match(lines[index].TrimStart());
                    html.Append("<li>")
                        .Append(RenderInline(listMatch.Groups["body"].Value))
                        .AppendLine("</li>");
                    index++;
                }

                index--;
                html.AppendLine("</ol>");
                continue;
            }

            if (line.StartsWith("- ", StringComparison.Ordinal))
            {
                html.AppendLine("<ul>");
                while (index < lines.Length && lines[index].TrimStart().StartsWith("- ", StringComparison.Ordinal))
                {
                    html.Append("<li>")
                        .Append(RenderInline(lines[index].TrimStart()[2..]))
                        .AppendLine("</li>");
                    index++;
                }

                index--;
                html.AppendLine("</ul>");
                continue;
            }

            var paragraph = new StringBuilder(line);
            while (index + 1 < lines.Length
                && !string.IsNullOrWhiteSpace(lines[index + 1])
                && !lines[index + 1].TrimStart().StartsWith('#')
                && !lines[index + 1].TrimStart().StartsWith("- ")
                && !OrderedListRegex().IsMatch(lines[index + 1].TrimStart())
                && !EnvironmentBoxStartRegex().IsMatch(lines[index + 1].Trim())
                && !ProofStartRegex().IsMatch(lines[index + 1].Trim())
                && lines[index + 1].Trim() != "$$"
                && lines[index + 1].Trim() != @"\["
                && !SingleLineBracketMathRegex().IsMatch(lines[index + 1].Trim()))
            {
                paragraph.Append(' ').Append(lines[index + 1].Trim());
                index++;
            }

            html.Append("<p>").Append(RenderInline(paragraph.ToString())).AppendLine("</p>");
        }

        return html.ToString();
    }

    private static string RenderInline(string value)
    {
        var encoded = WebUtility.HtmlEncode(value);
        encoded = BracketedInlineMathRegex().Replace(encoded, """<span class="math-inline">$1</span>""");
        encoded = ParenthesizedInlineMathRegex().Replace(encoded, """<span class="math-inline">$1</span>""");
        encoded = InlineMathRegex().Replace(encoded, """<span class="math-inline">$1</span>""");
        encoded = StrongRegex().Replace(encoded, "<strong>$1</strong>");
        encoded = EmphasisRegex().Replace(encoded, "<em>$1</em>");
        encoded = LinkRegex().Replace(encoded, "<a href=\"$2\">$1</a>");

        return encoded;
    }

    private static MathEnvironment ResolveEnvironment(string componentName)
    {
        return componentName switch
        {
            "LemmaBox" => new MathEnvironment("lemma", "Lemma"),
            "ClaimBox" => new MathEnvironment("claim", "Claim"),
            "DefinitionBox" => new MathEnvironment("definition", "Definition"),
            "RemarkBox" => new MathEnvironment("remark", "Remark"),
            "PropositionBox" => new MathEnvironment("proposition", "Proposition"),
            _ => new MathEnvironment("theorem", "Theorem")
        };
    }

    private sealed record MathEnvironment(string CssName, string Label);

    private sealed class RenderContext
    {
        public int EnvironmentIndex { get; set; }
    }

    [GeneratedRegex("""^<(?<name>TheoremBox|LemmaBox|ClaimBox|DefinitionBox|RemarkBox|PropositionBox)\s+title="(?<title>[^"]+)">\s*$""")]
    private static partial Regex EnvironmentBoxStartRegex();

    [GeneratedRegex("""^<Proof(?:\s+title="(?<label>[^"]+)")?>\s*$""")]
    private static partial Regex ProofStartRegex();

    [GeneratedRegex(@"^\\\[(?<body>[\s\S]+?)\\\]$")]
    private static partial Regex SingleLineBracketMathRegex();

    [GeneratedRegex(@"\$(.+?)\$")]
    private static partial Regex InlineMathRegex();

    [GeneratedRegex(@"\\\((.+?)\\\)")]
    private static partial Regex ParenthesizedInlineMathRegex();

    [GeneratedRegex(@"\\\[(.+?)\\\]")]
    private static partial Regex BracketedInlineMathRegex();

    [GeneratedRegex(@"^\d+\.\s+(?<body>.+)$")]
    private static partial Regex OrderedListRegex();

    [GeneratedRegex(@"\*\*(.+?)\*\*")]
    private static partial Regex StrongRegex();

    [GeneratedRegex(@"\*(.+?)\*")]
    private static partial Regex EmphasisRegex();

    [GeneratedRegex(@"\[(.+?)\]\((.+?)\)")]
    private static partial Regex LinkRegex();
}
