#nullable disable
using System;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace Spt50
{
    /// <summary>
    /// 5.0의 BasePlugin은 MonoBehaviour가 아니라서 Unity가 Update 등을 불러 주지 않는다. 이 컴포넌트가 대신 받아 넘긴다.
    /// 플러그인 Load()에서: <c>PluginRunner.Start(this, update: OnUpdate);</c>
    /// </summary>
    public sealed class PluginRunner : MonoBehaviour
    {
        private static Action _update, _lateUpdate, _onGui;

        public PluginRunner(IntPtr pointer) : base(pointer) { }

        internal static void Start(BasePlugin plugin, Action update = null, Action lateUpdate = null, Action onGui = null)
        {
            _update = update;
            _lateUpdate = lateUpdate;
            _onGui = onGui;
            plugin.AddComponent<PluginRunner>();
        }

        private void Update() => _update?.Invoke();
        private void LateUpdate() => _lateUpdate?.Invoke();
        private void OnGUI() => _onGui?.Invoke();
    }
}
