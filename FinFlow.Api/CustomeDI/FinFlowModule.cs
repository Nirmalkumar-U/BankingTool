using System.Reflection;
using System.Text.RegularExpressions;
using Autofac;

namespace FinFlow.Api.CustomeDI
{
    public class FinFlowModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            var assemblies = ContainerBuilderExtensions.GetAssembly();

            foreach (var assembly in assemblies)
            {
                builder.RegisterAssemblyTypes(assembly)
                    .AsImplementedInterfaces()
                    .InstancePerDependency();
            }
        }
    }

    public static class ContainerBuilderExtensions
    {
        public static List<Assembly> GetAssembly()
        {
            string[] assemblyScanerPattern = new[] { @"FinFlow.Repository.*.dll", @"FinFlow.Service.*.dll" };

            Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);

            List<Assembly> assemblies =
            [
                .. Directory.EnumerateFiles(Directory.GetCurrentDirectory(), "*.dll", SearchOption.AllDirectories)
                         .Where(filename => assemblyScanerPattern.Any(pattern => Regex.IsMatch(filename, pattern)))
                         .Select(Assembly.LoadFrom)
            ];

            return assemblies;
        }
    }
}
