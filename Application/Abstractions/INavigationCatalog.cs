using MathlasCSharp.Domain.Navigation;
using MathlasCSharp.Domain.Subjects;

namespace MathlasCSharp.Application.Abstractions;

public interface INavigationCatalog
{
    IReadOnlyList<NavGroup> NavGroups { get; }

    IReadOnlyList<SubjectCard> Subjects { get; }
}
