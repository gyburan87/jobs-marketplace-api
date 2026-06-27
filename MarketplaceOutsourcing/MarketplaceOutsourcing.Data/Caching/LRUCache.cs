using MarketplaceOutsourcing.Core.Interfaces;

namespace MarketplaceOutsourcing.Data.Caching
{
    /// <summary>
    /// LRU (Least Recently Used) Cache implementation for entities.
    /// O(1) operations for get, set, and eviction using Dictionary and LinkedList.
    /// </summary>
    public class LRUCache<T> where T : class
    {
        private readonly int _capacity;
        private readonly Dictionary<int, LinkedListNode<CacheEntry>> _cache;
        private readonly LinkedList<CacheEntry> _accessOrder;
        private readonly IRepository<T> _repository;

        private class CacheEntry
        {
            public int Key { get; set; }
            public T Value { get; set; }

            public CacheEntry(int key, T value)
            {
                Key = key;
                Value = value;
            }
        }

        public LRUCache(int capacity, IRepository<T> repository)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than 0", nameof(capacity));

            _capacity = capacity;
            _repository = repository;
            _cache = new Dictionary<int, LinkedListNode<CacheEntry>>(capacity);
            _accessOrder = new LinkedList<CacheEntry>();
        }

        public bool TryGet(int key, out T? value)
        {
            value = null;
            if (!_cache.TryGetValue(key, out var node))
                return false;

            // Move to end (most recently used)
            _accessOrder.Remove(node);
            _accessOrder.AddLast(node);
            value = node.Value.Value;
            return true;
        }

        public void Put(int key, T value)
        {
            if (_cache.TryGetValue(key, out var node))
            {
                // Update existing
                node.Value.Value = value;
                _accessOrder.Remove(node);
                _accessOrder.AddLast(node);
            }
            else
            {
                // Add new
                if (_cache.Count >= _capacity)
                {
                    // Evict least recently used (first in list)
                    var lru = _accessOrder.First;
                    if (lru != null)
                    {
                        _cache.Remove(lru.Value.Key);
                        _accessOrder.RemoveFirst();
                    }
                }

                var entry = new CacheEntry(key, value);
                var newNode = _accessOrder.AddLast(entry);
                _cache[key] = newNode;
            }
        }

        public void Remove(int key)
        {
            if (_cache.TryGetValue(key, out var node))
            {
                _cache.Remove(key);
                _accessOrder.Remove(node);
            }
        }

        public void Clear()
        {
            _cache.Clear();
            _accessOrder.Clear();
        }

        public int Count => _cache.Count;
        public int Capacity => _capacity;
    }
}
