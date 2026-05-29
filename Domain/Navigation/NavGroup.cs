namespace MathlasCSharp.Domain.Navigation;

public sealed record NavGroup(string Label, IReadOnlyList<NavItem> Items);
