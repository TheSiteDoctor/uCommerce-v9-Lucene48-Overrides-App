using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;

[assembly: System.Web.PreApplicationStartMethod(typeof(Tsd.Ucommerce.AppsResolver), "Start")]

namespace Tsd.Ucommerce
{
    /// <summary>
    /// Makes assemblies that ship only inside <c>Ucommerce\Apps\*\bin</c> loadable.
    ///
    /// Ucommerce Apps register their components by type name (for example
    /// <c>Ucommerce.Sanitization.TextSanitizer, Ucommerce.Sanitization</c>), but the
    /// assemblies backing those types live in the App's own bin folder, which is not
    /// a .NET probing path. Ucommerce normally handles this by installing an
    /// <see cref="AppDomain.AssemblyResolve"/> handler during pre-application start.
    /// On Sitefinity 15.4 that handler does not end up active, so Castle Windsor
    /// cannot convert the type names and <c>UcommerceModule</c>'s constructor throws:
    ///
    ///     ConverterException - Could not convert string
    ///     'Ucommerce.Sanitization.TextSanitizer, Ucommerce.Sanitization' to a type.
    ///     Assembly was not found.
    ///
    /// This class reinstates equivalent resolution independently of Ucommerce
    /// internals, so it is not tied to a particular Ucommerce version.
    ///
    /// Do not rename the assembly. ASP.NET runs pre-application start methods in an
    /// order derived from assembly name, and this one is deliberately named to sort
    /// before the <c>Ucommerce.*</c> assemblies. Renaming it may stop it running.
    /// </summary>
    public static class AppsResolver
    {
        private const string DiagnosticsSetting = "Tsd:UcommerceAppsResolver:Diagnostics";

        private static readonly Dictionary<string, string> AssembliesByName =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private static bool _diagnosticsEnabled;
        private static string _diagnosticsPath;

        public static void Start()
        {
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;

            ConfigureDiagnostics(baseDirectory);

            var appsDirectory = Path.Combine(baseDirectory, Path.Combine("Ucommerce", "Apps"));
            if (!Directory.Exists(appsDirectory))
            {
                // Not a Ucommerce site, or a layout we do not recognise. Do nothing.
                Trace("Apps directory not found: " + appsDirectory);
                return;
            }

            foreach (var assemblyPath in Directory.GetFiles(appsDirectory, "*.dll", SearchOption.AllDirectories))
            {
                if (IsDisabled(appsDirectory, assemblyPath))
                {
                    continue;
                }

                // Last one wins, matching Ucommerce's own behaviour for duplicate names.
                AssembliesByName[Path.GetFileNameWithoutExtension(assemblyPath)] = assemblyPath;
            }

            AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;

            Trace("Indexed " + AssembliesByName.Count + " assemblies from " + appsDirectory);
        }

        /// <summary>
        /// Honours Ucommerce's <c>.disabled</c> convention, which may be applied to a
        /// file or to any folder in the path.
        /// </summary>
        private static bool IsDisabled(string appsDirectory, string assemblyPath)
        {
            var relativePath = assemblyPath.Substring(appsDirectory.Length);

            return relativePath
                .Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                .Any(segment => segment.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase));
        }

        private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            var simpleName = GetSimpleName(args.Name);

            string assemblyPath;
            if (!AssembliesByName.TryGetValue(simpleName, out assemblyPath))
            {
                // Not one of ours. Let the runtime carry on failing normally.
                return null;
            }

            try
            {
                var assembly = Assembly.LoadFrom(assemblyPath);
                Trace("Resolved " + simpleName + " -> " + assemblyPath);
                return assembly;
            }
            catch (Exception exception)
            {
                Trace("Failed to load " + simpleName + " from " + assemblyPath + ": " + exception.Message);
                return null;
            }
        }

        private static string GetSimpleName(string assemblyFullName)
        {
            try
            {
                return new AssemblyName(assemblyFullName).Name;
            }
            catch
            {
                return assemblyFullName;
            }
        }

        private static void ConfigureDiagnostics(string baseDirectory)
        {
            bool enabled;
            _diagnosticsEnabled =
                bool.TryParse(ConfigurationManager.AppSettings[DiagnosticsSetting], out enabled) && enabled;

            if (_diagnosticsEnabled)
            {
                _diagnosticsPath = Path.Combine(
                    baseDirectory,
                    Path.Combine("App_Data", "Tsd.Ucommerce.AppsResolver.log"));
            }
        }

        private static void Trace(string message)
        {
            if (!_diagnosticsEnabled)
            {
                return;
            }

            try
            {
                File.AppendAllText(
                    _diagnosticsPath,
                    DateTime.Now.ToString("o") + "  " + message + Environment.NewLine);
            }
            catch
            {
                // Diagnostics must never break application start.
            }
        }
    }
}
