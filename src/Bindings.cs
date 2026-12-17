using System.Reflection;

namespace BowConditionHUD;

// Resolve only public generated wrappers. No offsets, native hooks or game binaries in the build.
internal static class Bindings
{
    internal static Type Resolve(string name, string assembly)
    {
        var loaded = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(candidate => candidate.GetName().Name == assembly);
        return (loaded ?? Assembly.Load(assembly)).GetType(name, throwOnError: true)!;
    }

    internal static PropertyInfo Property(Type owner, string name) =>
        owner.GetProperty(name) ?? throw new MissingMemberException(owner.FullName, name);

    internal static MethodInfo Method(Type owner, string name, params Type[] parameters) =>
        owner.GetMethod(name, parameters) ?? throw new MissingMethodException(owner.FullName, name);

    internal static Func<object?, object?> Getter(Type owner, string name, out Type result)
    {
        if (owner.GetProperty(name) is { } property)
        {
            result = property.PropertyType;
            return property.GetValue;
        }
        var field = owner.GetField(name) ?? throw new MissingMemberException(owner.FullName, name);
        result = field.FieldType;
        return field.GetValue;
    }

    // Some generated wrappers expose optional arguments. Use their declared defaults.
    internal static Func<object?, object?> Call(Type owner, string name, Type? panel = null)
    {
        var method = owner.GetMethods()
            .Where(m => m.Name == name && m.GetGenericArguments().Length == (panel == null ? 0 : 1))
            .Where(m => m.GetParameters().All(p => p.HasDefaultValue))
            .OrderBy(m => m.GetParameters().Length).FirstOrDefault()
            ?? throw new MissingMethodException(owner.FullName, name);
        if (panel != null) method = method.MakeGenericMethod(panel);
        var defaults = method.GetParameters().Select(p => p.DefaultValue).ToArray();
        return target => method.Invoke(target, defaults);
    }
}
