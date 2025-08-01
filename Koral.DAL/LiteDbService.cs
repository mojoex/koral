using Koral.DAL.Models;
using LiteDB;

namespace Koral.DAL
{
    public class LiteDbService : IDisposable
    {
        private readonly LiteDatabase _db;

        public LiteDbService(string dbPath = "config.db")
        {
            _db = new(dbPath);

            var clusters = GetAll<ClusterConfig>("clusters");

            if (clusters == null || clusters.Count() == 0)
            {
                // Initialize with default cluster if no clusters exist
                var defaultCluster = new ClusterConfig
                {
                    Name = "Local Cluster",
                };
                Upsert("clusters", defaultCluster);
            }
        }

        public void Upsert<T>(string collectionName, T data) where T : class
        {
            var col = _db.GetCollection<T>(collectionName);
            col.Upsert(data);
        }

        public IEnumerable<T> GetAll<T>(string collectionName) where T : class
        {
            return _db.GetCollection<T>(collectionName).FindAll();
        }

        public T? GetById<T>(string collectionName, BsonValue id) where T : class
        {
            return _db.GetCollection<T>(collectionName).FindById(id);
        }

        public bool DeleteById<T>(string collectionName, BsonValue id) where T : class
        {
            return _db.GetCollection<T>(collectionName).Delete(id);
        }

        public void Dispose() => _db?.Dispose();
    }
}
