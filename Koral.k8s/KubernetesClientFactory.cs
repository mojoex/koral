using k8s;

namespace Koral.Kubernetes
{
    public static class KubernetesClientFactory
    {
        /// <summary>
        /// Creates a Kubernetes client instance. Defaults to local kubeconfig.
        /// </summary>
        /// <param name="contextName">Optional kube context name (for multi-context configs)</param>
        /// <returns>An IKubernetes client</returns>
        public static IKubernetes CreateClient(string? contextName = null)
        {
            var userProfilePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string localConfigPath = Path.Combine(userProfilePath, ".kube/config");

            if (!File.Exists(localConfigPath))
            {
                throw new FileNotFoundException(
                    "Kubeconfig file not found. Please ensure you have a valid kubeconfig at ~/.kube/config or specify a context name.",
                    localConfigPath
                );
            }

            var config = KubernetesClientConfiguration.BuildConfigFromConfigFile(
                kubeconfigPath: localConfigPath,
                currentContext: contextName   // null = use current-context
            );

            return new k8s.Kubernetes(config);
        }

        /// <summary>
        /// Creates a client from a raw kubeconfig string or file.
        /// Useful for connecting to remote clusters or via API.
        /// </summary>
        public static IKubernetes CreateFromKubeConfig(string kubeConfigYaml)
        {
            var config = KubernetesClientConfiguration.BuildConfigFromConfigFile(
                new MemoryStream(System.Text.Encoding.UTF8.GetBytes(kubeConfigYaml))
            );

            return new k8s.Kubernetes(config);
        }
    }
}