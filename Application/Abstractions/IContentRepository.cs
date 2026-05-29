using MathlasCSharp.Domain.Content;

namespace MathlasCSharp.Application.Abstractions;

public interface IContentRepository
{
    IReadOnlyList<DocPage> GetAll();

    DocPage? GetByPath(string path);
}
