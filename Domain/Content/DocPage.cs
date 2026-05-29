namespace MathlasCSharp.Domain.Content;

public sealed record DocPage(
    string Slug,
    string Path,
    string Title,
    string? Description,
    string Body,
    string Html);
