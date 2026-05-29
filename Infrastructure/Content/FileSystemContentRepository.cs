using MathlasCSharp.Application.Abstractions;
using MathlasCSharp.Domain.Content;

namespace MathlasCSharp.Infrastructure.Content;

public sealed class FileSystemContentRepository(
    IWebHostEnvironment environment,
    IMarkdownRenderer markdownRenderer) : IContentRepository
{
    private readonly Lazy<IReadOnlyList<DocPage>> _docs = new(() =>
    {
        var contentRoot = Path.Combine(environment.ContentRootPath, "Content");
        if (!Directory.Exists(contentRoot))
        {
            return [];
        }

        return Directory
            .EnumerateFiles(contentRoot, "*.*", SearchOption.AllDirectories)
            .Where(file => file.EndsWith(".md", StringComparison.OrdinalIgnoreCase)
                || file.EndsWith(".mdx", StringComparison.OrdinalIgnoreCase))
            .Select(file => CreateDocPage(contentRoot, file, markdownRenderer))
            .OrderBy(page => page.Path)
            .ToArray();
    });

    public IReadOnlyList<DocPage> GetAll() => _docs.Value;

    public DocPage? GetByPath(string path)
    {
        var normalized = path.EndsWith('/') ? path : $"{path}/";
        return _docs.Value.FirstOrDefault(page => page.Path.Equals(normalized, StringComparison.OrdinalIgnoreCase));
    }

    private static DocPage CreateDocPage(string contentRoot, string file, IMarkdownRenderer markdownRenderer)
    {
        var raw = File.ReadAllText(file);
        var (frontmatter, body) = ParseMarkdown(raw);
        var relative = Path.GetRelativePath(contentRoot, file).Replace('\\', '/');
        var slug = Path.ChangeExtension(relative, null)?.Replace("/index", string.Empty) ?? "index";
        var path = slug == "index" ? "/" : $"/{slug}/";

        return new DocPage(slug, path, frontmatter.Title, frontmatter.Description, body, markdownRenderer.Render(body));
    }

    private static (Frontmatter Frontmatter, string Body) ParseMarkdown(string raw)
    {
        var normalized = raw.Replace("\r\n", "\n");
        if (!normalized.StartsWith("---\n", StringComparison.Ordinal))
        {
            return (new Frontmatter("Untitled", null), normalized);
        }

        var end = normalized.IndexOf("\n---\n", 4, StringComparison.Ordinal);
        if (end < 0)
        {
            return (new Frontmatter("Untitled", null), normalized);
        }

        var title = "Untitled";
        string? description = null;
        var frontmatter = normalized[4..end];

        foreach (var line in frontmatter.Split('\n'))
        {
            var separator = line.IndexOf(':', StringComparison.Ordinal);
            if (separator < 0)
            {
                continue;
            }

            var key = line[..separator].Trim();
            var value = line[(separator + 1)..].Trim().Trim('"', '\'');
            if (key.Equals("title", StringComparison.OrdinalIgnoreCase))
            {
                title = value;
            }
            else if (key.Equals("description", StringComparison.OrdinalIgnoreCase))
            {
                description = value;
            }
        }

        return (new Frontmatter(title, description), normalized[(end + 5)..]);
    }
}
