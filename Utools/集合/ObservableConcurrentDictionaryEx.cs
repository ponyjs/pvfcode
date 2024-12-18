using Collections.Pooled;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace Utools
{
    /// <summary>
    /// Provides a thread-safe dictionary for use with data binding.
    /// </summary>
    /// <typeparam name="TKey">Specifies the type of the keys in this collection.</typeparam>
    /// <typeparam name="TValue">Specifies the type of the values in this collection.</typeparam>
    [DebuggerDisplay("Count={Count}")]
    public class ObservableConcurrentDictionaryEx<TKey, TValue> :
        ICollection<KeyValuePair<TKey, TValue>>, IDictionary<TKey, TValue>,
        INotifyCollectionChanged, INotifyPropertyChanged
    {
        private readonly SynchronizationContext _context;
        private readonly PooledDictionary<TKey, TValue> _dictionary;

        ~ObservableConcurrentDictionaryEx()
        {
            _dictionary?.Dispose();
        }
        public void Dispose()
        {
            _dictionary?.Dispose();
        }
        /// <summary>
        /// 初始化类ObservableConcurrentDictionary的一个实例。
        /// </summary>
        public ObservableConcurrentDictionaryEx()
        {
            _context = AsyncOperationManager.SynchronizationContext;
            _dictionary = new();
        }

        public ObservableConcurrentDictionaryEx(int count)
        {
            _context = AsyncOperationManager.SynchronizationContext;
            _dictionary = new(count);
        }

        /// <summary>当集合更改时引发的事件。</summary>
        public event NotifyCollectionChangedEventHandler CollectionChanged;

        /// <summary>当集合上的属性更改时引发的事件.</summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 通知CollectionChanged或PropertyChanged的观察者字典的更新。
        /// </summary>
        public void NotifyObserversOfChange()
        {
            var collectionHandler = CollectionChanged;
            var propertyHandler = PropertyChanged;
            if (collectionHandler != null || propertyHandler != null)
            {
                _context.Post(s =>
                {
                    if (collectionHandler != null)
                    {
                        collectionHandler(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
                    }
                    if (propertyHandler != null)
                    {
                        propertyHandler(this, new PropertyChangedEventArgs("Count"));
                        propertyHandler(this, new PropertyChangedEventArgs("Keys"));
                        propertyHandler(this, new PropertyChangedEventArgs("Values"));
                    }
                }, null);
            }
        }

        public void DoNotify(string properName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(properName));
        }

        /// <summary>
        /// 通知CollectionChanged或PropertyChanged的观察者字典的更新。
        /// </summary>
        public void NotifyObserversOfChangeRemove()
        {
            this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove));
        }

        protected void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
        {
            if (this.CollectionChanged != null)
            {
                this.CollectionChanged(this, e);
            }
        }

        /// <summary>尝试向字典中添加一个项，并将任何更改通知观察者。</summary>
        /// <param name="item">需要添加的项目.</param>
        /// <returns>添加是否成功.</returns>
        private bool TryAddWithNotification(KeyValuePair<TKey, TValue> item)
        {
            return TryAddWithNotification(item.Key, item.Value);
        }

        /// <summary>尝试向字典中添加一个项，并将任何更改通知观察者.</summary>
        /// <param name="key">The key of the item to be added.</param>
        /// <param name="value">The value of the item to be added.</param>
        /// <returns>Whether the add was successful.</returns>
        private bool TryAddWithNotification(TKey key, TValue value)
        {
            bool result = _dictionary.TryAdd(key, value);
            if (result) NotifyObserversOfChange();
            return result;
        }

        //待完善 尝试自己实现支持多线程
        //添加数据使用Task
        //数据添加完成后再返回到主线程 更新数据
        public bool AddTry(TKey key, TValue value)
        {
            return _dictionary.TryAdd(key, value);
            //lock (this)
            //{
            //}
        }

        public void Clear()
        {
            //if (_dictionary != null)
            //{
            //    foreach (var item in _dictionary)
            //    {
            //        this.Remove(item.Key);
            //    }
            //}
            _dictionary.Clear();
            NotifyObserversOfChange();
        }

        /// <summary>尝试从字典中删除一个项，并通知观察者任何更改.</summary>
        /// <param name="key">The key of the item to be removed.</param>
        /// <param name="value">The value of the item removed.</param>
        /// <returns>Whether the removal was successful.</returns>
        private bool TryRemoveWithNotification(TKey key, out TValue value)
        {
            bool result = _dictionary.Remove(key, out value);
            if (result) NotifyObserversOfChange();
            return result;
        }

        /// <summary>尝试在字典中添加或更新一个条目，并通知观察者任何更改s.</summary>
        /// <param name="key">The key of the item to be updated.</param>
        /// <param name="value">The new value to set for the item.</param>
        /// <returns>Whether the update was successful.</returns>
        private void UpdateWithNotification(TKey key, TValue value)
        {
            _dictionary[key] = value;
            NotifyObserversOfChange();
        }

        #region ICollection<KeyValuePair<TKey,TValue>> Members

        void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
        {
            TryAddWithNotification(item);
        }

        void ICollection<KeyValuePair<TKey, TValue>>.Clear()
        {
            ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).Clear();
            NotifyObserversOfChange();
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
        {
            return ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).Contains(item);
        }

        void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).CopyTo(array, arrayIndex);
        }

        int ICollection<KeyValuePair<TKey, TValue>>.Count
        {
            get { return ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).Count; }
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly
        {
            get { return ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).IsReadOnly; }
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
        {
            TValue temp;
            return TryRemoveWithNotification(item.Key, out temp);
        }

        #endregion ICollection<KeyValuePair<TKey,TValue>> Members

        #region IEnumerable<KeyValuePair<TKey,TValue>> Members

        IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
        {
            return ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((ICollection<KeyValuePair<TKey, TValue>>)_dictionary).GetEnumerator();
        }

        #endregion IEnumerable<KeyValuePair<TKey,TValue>> Members

        #region IDictionary<TKey,TValue> Members

        public void Add(TKey key, TValue value)
        {
            TryAddWithNotification(key, value);
        }

        /// <summary>
        /// 这个方法效率有待验证
        /// </summary>
        /// <param name="keyValuePair"></param>
        public void Add(KeyValuePair<TKey, TValue> keyValuePair)
        {
            this._dictionary.AddRange(keyValuePair);
        }

        public bool ContainsKey(TKey key)
        {
            return _dictionary.ContainsKey(key);
        }

        public ICollection<TKey> Keys
        {
            get { return _dictionary.Keys; }
        }

        public bool Remove(TKey key)
        {
            TValue temp;
            return TryRemoveWithNotification(key, out temp);
        }

        public bool RemoveTry(TKey key)
        {
            lock (this)
            {
                return _dictionary.Remove(key, out var value);
            }
        }

        public bool Removes(List<TKey> keys)
        {
            foreach (var key in keys)
            {
                if (_dictionary.ContainsKey(key))
                {
                    this._dictionary.Remove(key, out TValue temp);
                }
            }
            NotifyObserversOfChange();
            return true;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            return _dictionary.TryGetValue(key, out value);

            //lock (this)
            //{
            //}
        }

        public ICollection<TValue> Values
        {
            get { return _dictionary.Values; }
        }

        public TValue this[TKey key]
        {
            get { return _dictionary[key]; }
            set { UpdateWithNotification(key, value); }
        }

        #endregion IDictionary<TKey,TValue> Members
    }
}