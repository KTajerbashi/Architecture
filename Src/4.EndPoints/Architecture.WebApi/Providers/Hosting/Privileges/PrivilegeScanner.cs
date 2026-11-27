using Architecture.SharedKernel.Enums;
using Architecture.WebApi.Common.Attributes;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace Architecture.WebApi.Providers.Hosting.Privileges;

public sealed class PrivilegeScanner : IPrivilegeScanner
{
    private readonly ApplicationPartManager _partManager;
    public PrivilegeScanner(ApplicationPartManager partManager) => _partManager = partManager;

    public IReadOnlyList<PrivilegeDescriptor> Scan()
    {
        var feature = new ControllerFeature();
        _partManager.PopulateFeature(feature);

        var result = new Dictionary<string, PrivilegeDescriptor>(StringComparer.OrdinalIgnoreCase);
        var sources = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var errors = new List<string>();

        var controllers = feature.Controllers
            .Select(t => new { Type = t.AsType(), Attr = t.GetCustomAttribute<PrivilegeAttribute>(true) })
            .Where(x => x.Attr?.Schema is not null)          // فقط Attribute سطح کنترلر
            .OrderBy(x => x.Attr!.Schema).ThenBy(x => x.Type.Name)
            .ToList();

        int schemaOrder = 0, controllerOrder = 0;

        foreach (var c in controllers)
        {
            var schema = c.Attr!.Schema;

            // ---- Level 0: Schema ----
            if (!result.ContainsKey(schema))
            {
                result[schema] = new(schema, schema, PrivilegeEnum.ModuleSchema, schemaOrder++, 0, null);
                sources[schema] = "schema";
            }

            // ---- Level 1: Controller ----
            var controllerCommand = $"{schema}.{c.Attr.Name}";
            var controllerTitle = string.IsNullOrWhiteSpace(c.Attr.Title) ? c.Attr.Name : c.Attr.Title;
            if (!Register(new(controllerCommand, controllerTitle, PrivilegeEnum.ModuleSchema,
                              controllerOrder++, 1, schema), c.Type.Name))
                continue;

            // ---- Level 2: Actions ----
            var actionOrder = 0;
            var methods = c.Type
                .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => !m.IsDefined(typeof(NonActionAttribute), true))
                .Select(m => new { Method = m, Attr = m.GetCustomAttribute<PrivilegeAttribute>(true) })
                .Where(x => x.Attr is not null)
                .OrderBy(x => x.Method.MetadataToken);

            foreach (var m in methods)
            {
                var actionTitle = string.IsNullOrWhiteSpace(m.Attr!.Title) ? m.Attr.Name : m.Attr.Title;

                var d = new PrivilegeDescriptor(
                    Command: $"{controllerCommand}.{m.Attr!.Name}",
                    Title: actionTitle,
                    Type: m.Attr.RequiredPrivilege ?? PrivilegeEnum.ModuleSchema,
                    Order: actionOrder,
                    Level: 2,
                    ParentCommand: controllerCommand
                );

                if (Register(d, $"{c.Type.Name}.{m.Method.Name}"))
                    actionOrder++;
            }
        }

        if (errors.Count > 0)
            throw new InvalidOperationException(
                "Duplicate privilege commands:" + Environment.NewLine + string.Join(Environment.NewLine, errors));

        return result.Values.OrderBy(d => d.Level).ThenBy(d => d.Order).ToList();

        bool Register(PrivilegeDescriptor d, string source)
        {
            if (result.TryAdd(d.Command, d)) { sources[d.Command] = source; return true; }
            errors.Add($" - '{d.Command}' → [{sources[d.Command]}] و [{source}]");
            return false;
        }
    }
}
