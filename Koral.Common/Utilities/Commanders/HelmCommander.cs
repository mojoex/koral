namespace Koral.Common.Utilities.Commanders
{
    /// <summary>
    /// Executes helm commands locally
    /// </summary>
    public static class HelmCommander
    {
        /// <summary>
        /// Tries to retrieve the Helm version
        /// </summary>
        /// <returns></returns>
        public static bool TestHelm(string @namespace)
        {
            (string stdout, string stderr) = Commander.ExecuteProcess("helm", false, "list", "-n " + @namespace);

            if (!string.IsNullOrEmpty(stderr))
            {
                ConsoleUtils.Write(stderr);
            }

            return !string.IsNullOrEmpty(stdout);
        }

        /// <summary>
        /// Returns the revision of the specified deployment
        /// </summary>
        /// <param name="deploymentName"></param>
        /// <param name="namespace"></param>
        /// <returns></returns>
        public static int GetDeploymentRevision(string deploymentName, string @namespace)
        {
            (string stdout, string stderr) = Commander.ExecuteProcess("helm", false, "list", $"-n {@namespace}");

            if (!string.IsNullOrEmpty(stderr))
            {
                return -1;
            }

            else
            {
                // The helm list "REVISION" index is 2
                var rows = stdout.Split("\n");

                foreach (var row in rows)
                {
                    var columns = row.Split("\t");

                    if (columns[0].Trim() != deploymentName)
                    {
                        continue;
                    }

                    return Convert.ToInt32(columns[2].Trim());
                }

                return -1;
            }
        }

        /// <summary>
        /// Uninstalls all deployments
        /// </summary>
        /// <param name="namespace"></param>
        /// <param name="charts"></param>
        public static void UninstallAll(IEnumerable<string> charts, string @namespace)
        {
            Commander.ExecuteProcess("helm", false, "uninstall", $"{string.Join(" ", charts)}", "-n" + @namespace);
        }

        /// <summary>
        /// Deploy a chart
        /// </summary>
        /// <param name="chart"></param>
        /// <param name="path"></param>
        /// <param name="namespace"></param>
        /// <param name="setArgs"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static bool Deploy(string chart, string path, string @namespace, bool waitForDeployment, IEnumerable<string> setArgs, params string[] args)
        {
            (string stdout, _) = Commander.ExecuteProcess("helm", false, "upgrade", chart, path, "--values", $"{path}{"//values.yaml"}", "-n " + @namespace, "--install", waitForDeployment ? "--wait" : "", setArgs.Any() ? $"--set {string.Join(",", setArgs)}" : string.Empty);

            if (string.IsNullOrEmpty(stdout))
            {
                Console.WriteLine($"Could not deploy {chart}, please check {path}");
                return false;
            }
            else
            {
                return true;
            }

        }
    }
}
