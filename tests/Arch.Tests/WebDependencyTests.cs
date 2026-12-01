using Microsoft.VisualStudio.TestPlatform.TestHost;
using NetArchTest.Rules;
using Xunit;

namespace TicketFlow.ArchTests;

public sealed class WebDependencyTests
{
    [Fact]
    public void Web_application_code_should_not_depend_directly_on_modules_infrastructure()
    {
        var infrastructureAssemblyNames = ModuleMap.All.Select(m => m.Infrastructure.GetName().Name!).ToArray();

        var result = Types.InAssembly(ModuleMap.Api).ShouldNot().HaveDependencyOnAny(infrastructureAssemblyNames)
            .GetResult();

        var failingTypes = result.FailingTypes?.Where(type => type != typeof(Program)).ToArray() ??
                           Enumerable.Empty<Type>().ToArray();

        var isSuccessful = failingTypes.Length == 0;

        Assert.True(isSuccessful,
            "SchoolPortal.Api depends directly on a module's Infrastructure layer. " +
            "Only Program.cs is allowed to reference Infrastructure. " + "Offending types: " +
            string.Join(", ", failingTypes.Select(type => type.Name)));
    }
}
