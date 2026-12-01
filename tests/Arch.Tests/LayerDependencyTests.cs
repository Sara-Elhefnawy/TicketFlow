using NetArchTest.Rules;
using Xunit;

namespace TicketFlow.ArchTests;

public sealed class LayerDependencyTests
{
    public static IEnumerable<object[]> Modules => ModuleMap.All.Select(m => new object[] { m });

    [Theory(Skip = "App/Infrastructure projects not created yet.")]
    [MemberData(nameof(Modules))]
    public void Domain_should_not_depend_on_outer_layers(ModuleAssemblies module)
    {
        var result = Types.InAssembly(module.Domain).ShouldNot().HaveDependencyOnAny(module.App.GetName().Name!,
            module.Infrastructure.GetName().Name!, "TicketFlow.Api").GetResult();

        Assert.True(result.IsSuccessful, Format(result, module.Name, "Domain"));
    }

    private static string Format(TestResult testResult, string module, string layer) =>
        $"{module}.{layer} has a forbidden dependency. Offending types: " + string.Join(", ",
            testResult.FailingTypes?.Select(t => t.Name) ?? []);
}
