using System;
using System.Reflection;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("ent")]
[assembly: Guid("db0aa432-d56f-4384-b16a-5295a04e672f")]
[assembly: AssemblyDescription("File entropy calculation")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyCopyright("")]
[assembly: AssemblyProduct("Entropy")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]
[assembly: ComVisible(false)]
[assembly: CLSCompliant(false)]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]

namespace Entropy;

internal sealed class AssemblyInfo
{
    private readonly Assembly _assembly;

    internal AssemblyInfo()
    {
        _assembly = typeof(Program).Assembly;
    }

    private T? GetAttribute<T>() where T : Attribute
    {
        return _assembly.GetCustomAttribute<T>();
    }

    internal string Title => GetAttribute<AssemblyTitleAttribute>()?.Title ?? "n/a";
    internal string Description => GetAttribute<AssemblyDescriptionAttribute>()?.Description ?? "n/a";
    internal string Copyright => GetAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? "n/a";
    internal string Version => _assembly.GetName().Version?.ToString(2) ?? "n/a";
}
