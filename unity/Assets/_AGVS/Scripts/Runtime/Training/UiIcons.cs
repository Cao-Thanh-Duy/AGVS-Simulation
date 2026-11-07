using UnityEngine;

namespace AGVS.Training
{
    /// <summary>Bộ icon đang dùng cho UiFactory.Icon (null = không vẽ icon, giao diện vẫn đủ chữ).</summary>
    public static class UiIcons
    {
        private static UiIconSet _set;

        public static void Use(UiIconSet set) => _set = set;

        // KHÔNG dùng ?. với UnityEngine.Object (null giả)
        public static Sprite Get(string name) => _set != null ? _set.Get(name) : null;
    }
}
