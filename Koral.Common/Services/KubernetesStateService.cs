using k8s;

namespace Koral.Common.Services
{
    public class KubernetesStateService<T> : IDisposable
    {
        private string _currentNamespace = "default";

        private T? _selectedItem;

        private Dictionary<string, T> _items = [];

        private readonly Dictionary<string, Watcher<T>> _watchers = [];

        private IKubernetes? _client;

        public string Namespace { get => _currentNamespace; set => _currentNamespace = value; }

        public T? SelectedItem { get => _selectedItem; set => _selectedItem = value; }

        public Dictionary<string, Watcher<T>> Watchers => _watchers;

        public Dictionary<string, T> Items => _items;

        public void Dispose()
        {
            GC.SuppressFinalize(this);

            _items.Clear();
            _selectedItem = default;
            _client?.Dispose();
            _client = null;
            foreach (var watcher in _watchers.Values)
            {
                watcher.Dispose();
            }
            _watchers.Clear();
        }
    }
}
