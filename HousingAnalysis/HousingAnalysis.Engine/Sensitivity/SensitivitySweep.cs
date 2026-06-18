using System.Linq.Expressions;
using System.Reflection;
using HousingAnalysis.Engine.Inputs;
using HousingAnalysis.Engine.Scenarios;

namespace HousingAnalysis.Engine.Sensitivity;

public static class SensitivitySweep
{
    public static SensitivityResult Sweep(
        ScenarioInputs baseline,
        Expression<Func<ScenarioInputs, double>> target,
        double from, double to, double step)
    {
        if (step <= 0) throw new ArgumentOutOfRangeException(nameof(step));
        if (to < from) throw new ArgumentException("'to' must be >= 'from'.");

        var path = ExtractPath(target);
        var points = new List<SensitivityPoint>();

        for (var v = from; v <= to + step * 1e-9; v += step)
        {
            var modified = SetDoubleValue(baseline, path, v);
            var sim = ScenarioRunner.Run(modified);
            points.Add(new SensitivityPoint(
                v,
                sim.BuyerFinalNetWealth,
                sim.RenterFinalNetWealth,
                sim.FinalDelta,
                sim.BreakEvenMonth));
        }

        return new SensitivityResult(string.Join('.', path), points);
    }

    public static SensitivityResult SweepByPath(
        ScenarioInputs baseline,
        string dottedPath,
        double from, double to, double step)
    {
        if (step <= 0) throw new ArgumentOutOfRangeException(nameof(step));
        if (to < from) throw new ArgumentException("'to' must be >= 'from'.");

        var path = dottedPath.Split('.', StringSplitOptions.RemoveEmptyEntries);
        var points = new List<SensitivityPoint>();

        for (var v = from; v <= to + step * 1e-9; v += step)
        {
            var modified = SetDoubleValue(baseline, path, v);
            var sim = ScenarioRunner.Run(modified);
            points.Add(new SensitivityPoint(
                v,
                sim.BuyerFinalNetWealth,
                sim.RenterFinalNetWealth,
                sim.FinalDelta,
                sim.BreakEvenMonth));
        }

        return new SensitivityResult(dottedPath, points);
    }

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

    private static object Clone(object source)
    {
        var clone = source.GetType().GetMethod("<Clone>$", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"Type {source.GetType().Name} is not a record (no <Clone>$ method).");
        return clone.Invoke(source, null)!;
    }
}
