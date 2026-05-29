using MathlasCSharp.Application.Abstractions;
using MathlasCSharp.Domain.Navigation;
using MathlasCSharp.Domain.Subjects;

namespace MathlasCSharp.Infrastructure.Navigation;

public sealed class MathlasNavigationCatalog : INavigationCatalog
{
    public IReadOnlyList<NavGroup> NavGroups { get; } =
    [
        new("Start",
        [
            new("Home", "/"),
            new("First-year roadmap", "/roadmaps/first-year/"),
            new("About", "/about/"),
            new("Contribute", "/contribute/"),
            new("Support", "/support/"),
            new("Community supports", "/community-supports/"),
            new("Exams review", "/exams-review/")
        ]),
        new("Analysis", [new("Real numbers", "/analysis/real-numbers/"), new("Compactness", "/analysis/compactness/")]),
        new("Linear Algebra", [new("Change of basis", "/linear-algebra/change-of-basis/")]),
        new("Discrete Mathematics", [new("Graphs", "/discrete-math/graphs/")]),
        new("Ordinary Differential Equations", [new("Lagrange variation method", "/ordinary-differential-equations/lagrange-variation-method/")]),
        new("Functional Analysis", [new("Lax-Milgram lemma", "/functional-analysis/lax-milgram/")]),
        new("Measure Theory", [new("Fatou lemma", "/measure-theory/fatou-lemma/")]),
        new("Abstract Algebra", [new("Burnside lemma", "/abstract-algebra/burnside-lemma/")]),
        new("Complex Analysis", [new("Cauchy theorem", "/complex-analysis/cauchy-theorem/")])
    ];

    public IReadOnlyList<SubjectCard> Subjects { get; } =
    [
        new("Analysis", @"\forall\varepsilon>0\ \exists\delta>0:\ |x-a|<\delta\Rightarrow |f(x)-f(a)|<\varepsilon", "#38bdf8", "Real numbers, sequences, continuity, compactness, and the habits of rigorous calculus.", "/analysis/real-numbers/"),
        new("Linear Algebra", @"A=PDP^{-1}", "#22c55e", "Vector spaces, bases, linear maps, matrix representations, and change of coordinates.", "/linear-algebra/change-of-basis/"),
        new("Combinatorics", @"R(s,t)\le \binom{s+t-2}{s-1}", "#a78bfa", "Counting, extremal methods, Ramsey theory, finite structures, and combinatorial proofs.", "/discrete-math/graphs/"),
        new("Differential Equations", @"y_p=-y_1\int\frac{y_2g}{W}\,dx+y_2\int\frac{y_1g}{W}\,dx", "#fb7185", "Linear equations, solution spaces, qualitative behavior, and Lagrange variation methods.", "/ordinary-differential-equations/lagrange-variation-method/"),
        new("Functional Analysis", @"a(u,v)=F(v)\quad\forall v\in V", "#f59e0b", "Normed spaces, Hilbert spaces, operators, weak convergence, and Lax-Milgram style existence.", "/functional-analysis/lax-milgram/"),
        new("Measure Theory", @"\int \liminf_{n\to\infty} f_n\,d\mu\le \liminf_{n\to\infty}\int f_n\,d\mu", "#06b6d4", "Sigma-algebras, measurable functions, integration, convergence, and Fatou lemma.", "/measure-theory/fatou-lemma/"),
        new("Abstract Algebra", @"|X/G|=\frac{1}{|G|}\sum_{g\in G}|X^g|", "#e879f9", "Groups, rings, fields, actions, orbits, stabilizers, and Burnside counting.", "/abstract-algebra/burnside-lemma/"),
        new("Complex Analysis", @"\oint_{\partial\Omega} f(z)\,dz=0", "#60a5fa", "Holomorphic functions, contour integrals, residues, and Cauchy theorem.", "/complex-analysis/cauchy-theorem/")
    ];
}
