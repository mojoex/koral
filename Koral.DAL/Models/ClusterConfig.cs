using k8s;
using LiteDB;
using System.ComponentModel.DataAnnotations;

namespace Koral.DAL.Models
{
    public class ClusterConfig
    {
        [BsonId]
        [Required]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string KubeContext { get; set; } = string.Empty;

        [Required]
        public Dictionary<string, string> Preferences { get; set; } = [];

        [BsonIgnore]
        public IKubernetes Client { get; set; } = null!;
    }
}
