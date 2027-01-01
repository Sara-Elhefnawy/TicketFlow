using System.Reflection;

namespace TicketFlow.ArchTests;

internal static class ModuleMap
{
    public static readonly IReadOnlyList<ModuleAssemblies> All =
        new[] { "Ordering", "Reservations", "Catalog" }
            .Select(TryLoadModule)
            .Where(m => m is not null)
            .Select(m => m!)
            .ToArray();

    public static readonly Assembly? Api           = TryLoad("TicketFlow.Api");
    public static readonly Assembly? SharedKernel  = TryLoad("TicketFlow.SharedKernel");


    private static ModuleAssemblies? TryLoadModule(string name)
    {
        var domain = TryLoad($"TicketFlow.{name}.Domain");
        var app    = TryLoad($"TicketFlow.{name}.Application");
        var infra  = TryLoad($"TicketFlow.{name}.Infrastructure");

        if (domain is null || app is null || infra is null)
            return null; // module not fully built yet — skip its arch tests

        return new ModuleAssemblies(name, domain, app, infra);
    }

    private static Assembly? TryLoad(string name)
    {
        try { return Assembly.Load(name); }
        catch (FileNotFoundException) { return null; }
    }
}

public sealed record ModuleAssemblies(string Name, Assembly Domain, Assembly App, Assembly Infrastructure);
