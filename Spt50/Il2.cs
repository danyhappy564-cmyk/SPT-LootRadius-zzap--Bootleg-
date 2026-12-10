#nullable disable
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;

namespace Spt50
{
    /// <summary>IL2CPP 게임 객체를 다룰 때 C# 기본 문법 대신 쓰는 것들.</summary>
    internal static class Il2
    {
        /// <summary>C# <c>as</c> 대신. 래퍼는 선언된 형식만 알기 때문에 실제 게임 클래스를 물어본다.</summary>
        internal static T As<T>(object o) where T : Il2CppObjectBase => (o as Il2CppObjectBase)?.TryCast<T>();

        /// <summary>C# <c>is</c> 대신.</summary>
        internal static bool Is<T>(object o) where T : Il2CppObjectBase => As<T>(o) != null;

        internal static bool Is<T>(object o, out T value) where T : Il2CppObjectBase => (value = As<T>(o)) != null;

        /// <summary>ReferenceEquals 대신. 같은 게임 객체가 다른 래퍼로 올 수 있어 네이티브 포인터를 비교한다.</summary>
        internal static bool Same(object a, object b) =>
            ReferenceEquals(a, b) || (a is Il2CppObjectBase x && b is Il2CppObjectBase y && x.Pointer == y.Pointer);
    }

    /// <summary>
    /// 게임 객체를 열쇠로 쓰는 표(ConditionalWeakTable 대신). 래퍼를 강하게 붙잡으므로 레이드가 끝나면 표를 버리거나 Clear한다.
    /// </summary>
    internal sealed class GameKeyTable<TKey, TValue> where TKey : Il2CppObjectBase
    {
        private readonly Dictionary<IntPtr, (TKey Key, TValue Value)> _map = new();
        private readonly object _gate = new();

        internal bool TryGetValue(TKey key, out TValue value)
        {
            lock (_gate)
            {
                if (key != null && _map.TryGetValue(key.Pointer, out var e)) { value = e.Value; return true; }
            }
            value = default;
            return false;
        }

        internal void Set(TKey key, TValue value) { lock (_gate) _map[key.Pointer] = (key, value); }

        internal bool ContainsKey(TKey key) { lock (_gate) return key != null && _map.ContainsKey(key.Pointer); }

        internal TValue this[TKey key]
        {
            get => TryGetValue(key, out var value) ? value : throw new KeyNotFoundException();
            set => Set(key, value);
        }

        internal int Count { get { lock (_gate) return _map.Count; } }

        /// <summary>지금 들어 있는 열쇠의 사본. 도는 동안 표에 넣고 빼도 된다.</summary>
        internal List<TKey> Keys
        {
            get
            {
                lock (_gate)
                {
                    var keys = new List<TKey>(_map.Count);
                    foreach (var e in _map.Values) keys.Add(e.Key);
                    return keys;
                }
            }
        }

        internal bool Remove(TKey key) { lock (_gate) return key != null && _map.Remove(key.Pointer); }

        internal TValue GetOrAdd(TKey key, Func<TKey, TValue> create)
        {
            lock (_gate)
            {
                if (_map.TryGetValue(key.Pointer, out var e)) return e.Value;
                var v = create(key);
                _map[key.Pointer] = (key, v);
                return v;
            }
        }

        internal void Clear() { lock (_gate) _map.Clear(); }
    }
}
