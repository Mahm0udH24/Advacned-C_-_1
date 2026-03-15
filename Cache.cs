using System;
using System.Collections.Generic;
using System.Text;

namespace Advacned_C___1
{
    // Q 20

    using System;
    using System.Collections.Generic;

    public class Cache<TKey, TValue> where TKey : notnull
    {
     
        private struct CacheItem
        {
            public TValue Value { get; set; }
            public DateTime Expiry { get; set; }
        }

        private static readonly Dictionary<TKey, CacheItem> dictionary = new();
        private readonly Dictionary<TKey, CacheItem> _store = dictionary;

        
        public void Add(TKey key, TValue value, TimeSpan duration)
        {
            _store[key] = new()
            {
                Value = value,
                Expiry = DateTime.Now.Add(duration)
            };
        }

    
        public TValue Get(TKey key)
        {
            if (_store.TryGetValue(key, out CacheItem item))
            {
                if (DateTime.Now < item.Expiry)
                {
                    return item.Value;
                }

                
                _store.Remove(key);
            }
            return default!;
        }

        
        public bool Contains(TKey key)
        {
            if (_store.TryGetValue(key, out CacheItem item))
            {
                if (DateTime.Now < item.Expiry) return true;
                _store.Remove(key);
            }
            return false;
        }

       
        public bool Remove(TKey key)
        {
            return _store.Remove(key);
        }
    }
}
