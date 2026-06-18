using System.Linq.Expressions;
using System.Reflection;
using HousingAnalysis.Engine.Inputs;
using HousingAnalysis.Engine.Scenarios;

namespace HousingAnalysis.Engine.Sensitivity;

/// <summary>
/// Runs a 1-D sensitivity sweep: holds the baseline scenario fixed and varies one
/// numeric input across a range, returning the simulated outcome at each step.
/// </summary>
/// <remarks>
/// Two overloads pick the variable to vary. <see cref="Sweep"/> uses a strongly-typed
/// expression so refactoring tools follow renames; <see cref="SweepByPath"/> uses a
/// dotted string path so the CLI can wire it from a command-line argument.
/// </remarks>
public static class SensitivitySweep
{
    /// <summary>
    /// Sweeps a typed input field across <c>[from, to]</c> in steps of <paramref name="step"/>,
    /// running a simulation for each value.
    /// </summary>
    /// <param name="baseline">Baseline scenario; left unmodified.</param>
    /// <param name="target">Property-access expression identifying which double field to vary, e.g. <c>s => s.Investment.ExpectedNominalReturnPctAnnual</c>.</param>
    /// <param name="from">Inclusive start value.</param>
    /// <param name="to">Inclusive end value (a small epsilon is allowed to handle floating-point drift).</param>
    /// <param name="step">Increment per iteration. Must be positive.</param>
    public static SensitivityResult Sweep(
        ScenarioInputs baseline,
        Expression<Func<ScenarioInputs, double>> target,
        double from, double to, double step)
    {
        var path = ExtractPath(target);
        return RunSweep(baseline, path, string.Join('.', path), from, to, step);
    }

    /// <summary>
    /// String-path variant of <see cref="Sweep"/>. The path is dotted property names
    /// from <see cref="ScenarioInputs"/>, e.g. <c>"Purchase.HomeAppreciationPctAnnual"</c>.
    /// Used by the CLI to wire <c>--sweep</c>.
    /// </summary>
    public static SensitivityResult SweepByPath(
        ScenarioInputs baseline,
        string dottedPath,
        double from, double to, double step)
    {
        var path = dottedPath.Split('.', StringSplitOptions.RemoveEmptyEntries);
        return RunSweep(baseline, path, dottedPath, from, to, step);
    }

    /// <summary>
    /// Shared sweep engine for both public entry points. Iterates <paramref name="from"/>→
    /// <paramref name="to"/> in <paramref name="step"/> increments, overriding the input at
    /// <paramref name="path"/> each time and running a full simulation.
    /// </summary>
    /// <param name="label">Display label for the resulting <see cref="SensitivityResult.VariablePath"/>.</param>
    private static SensitivityResult RunSweep(
        ScenarioInputs baseline,
        IReadOnlyList<string> path,
        string label,
        double from, double to, double step)
    {
        ValidateRange(from, to, step);

        var points = new List<SensitivityPoint>();
        for (var v = from; v <= to + step * 1e-9; v += step)
        {
            var sim = ScenarioRunner.Run(SetDoubleValue(baseline, path, v));
            points.Add(new SensitivityPoint(
                v,
                sim.BuyerFinalNetWealth,
                sim.RenterFinalNetWealth,
                sim.FinalDelta,
                sim.BreakEvenMonth));
        }

        return new SensitivityResult(label, points);
    }

    private static void ValidateRange(double from, double to, double step)
    {
        if (step <= 0) throw new ArgumentOutOfRangeException(nameof(step));
        if (to < from) throw new ArgumentException("'to' must be >= 'from'.");
    }

    /// <summary>
    /// Walks an expression like <c>s => s.A.B.C</c> and returns the property names as a list.
    /// Strips a leading <c>Convert</c> if the expression returns a non-<c>object</c> type.
    /// </summary>
    internal static IReadOnlyList<string> ExtractPath(LambdaExpression expr)
    {
        var path = new List<string>();
        Expression? body = expr.Body;
        if (body is UnaryExpression u && u.NodeType == ExpressionType.Convert)
            body = u.Operand;

        while (body is MemberExpression member)
        {
            path.Add(member.Member.Name);
            body = member.Expression;
        }

        if (body is not ParameterExpression)
            throw new ArgumentException("Expression must be a chain of property accesses on the parameter.");

        path.Reverse();
        return path;
    }

    /// <summary>
    /// Returns a new <see cref="ScenarioInputs"/> with one numeric leaf overridden. Walks the
    /// dotted <paramref name="path"/>, cloning each record level via the compiler-generated
    /// record clone, then sets the leaf via reflection. The baseline scenario is not mutated.
    /// </summary>
    internal static ScenarioInputs SetDoubleValue(ScenarioInputs root, IReadOnlyList<string> path, double value)
    {
        var clonedRoot = Clone(root);
        object node = clonedRoot;

        for (var i = 0; i < path.Count - 1; i++)
        {
            var prop = node.GetType().GetProperty(path[i])
                ?? throw new ArgumentException($"Property '{path[i]}' not found on {node.GetType().Name}.");
            var childOriginal = prop.GetValue(node)
                ?? throw new InvalidOperationException($"Property '{path[i]}' is null.");
            var childClone = Clone(childOriginal);
            prop.SetValue(node, childClone);
            node = childClone;
        }

        var leaf = node.GetType().GetProperty(path[^1])
            ?? throw new ArgumentException($"Property '{path[^1]}' not found on {node.GetType().Name}.");
        var converted = Convert.ChangeType(value, leaf.PropertyType);
        leaf.SetValue(node, converted);

        return (ScenarioInputs)clonedRoot;
    }

    /// <summary>
    /// Invokes the compiler-generated <c>&lt;Clone&gt;$</c> method that every C# record has.
    /// Used by <see cref="SetDoubleValue"/> to clone-along-the-path without touching the original tree.
    /// </summary>
    private static object Clone(object source)
    {
        var clone = source.GetType().GetMethod("<Clone>$", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"Type {source.GetType().Name} is not a record (no <Clone>$ method).");
        return clone.Invoke(source, null)!;
    }
}
