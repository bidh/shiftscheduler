using System.Text.RegularExpressions;
using Planday.Schedule.Infrastructure.Providers.Interfaces;

namespace Planday.Schedule.Infrastructure.Providers
{
    public class ConnectionStringProvider : IConnectionStringProvider
    {
        private readonly string _connectionString;

    
        public ConnectionStringProvider(string connectionString)
        {
            _connectionString = ProcessConnectionString(connectionString);
        }

        public string GetConnectionString()
        {
            return _connectionString;
        }

        private static string ProcessConnectionString(string connectionString)
        {
            const string pattern = "(.*=)(.*)(;.*)";
            var match = Regex.Match(connectionString, pattern);
            var apiBasePath = AppDomain.CurrentDomain.BaseDirectory;

            var solutionRoot = Path.GetFullPath(Path.Combine(apiBasePath, @"..\..\..\.."));

            var infrastructurePath = Path.Combine(solutionRoot, "Planday.Schedule.Infrastructure");

            var dbFullPath = Path.Combine(infrastructurePath, match.Groups[2].Value);

            return Regex.Replace(connectionString, pattern, $"$1{dbFullPath}$3");
        }
    }    
}

