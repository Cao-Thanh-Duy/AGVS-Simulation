using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Bộ icon nét trắng của Design System AGVS (lưới 24, nét 1,75–2, đầu tròn) — 42 sprite
    /// Art/Textures/UI/Icons/T_UI_Icon_&lt;tên&gt;.png, tô màu bằng Image.color. Tên theo Design System ("log-out", "play"…).
    /// Asset UiIcons.asset do Editor tạo (AGVS.Editor.UiIconSetBuilder); giao diện giữ tham chiếu asset và gọi
    /// <see cref="UiIcons.Use"/> trước khi dựng / lúc chạy, giống font.
    /// </summary>
    [CreateAssetMenu(menuName = "AGVS/UI/Bộ icon", fileName = "UiIcons")]
    public sealed class UiIconSet : ScriptableObject
    {
        public const string Prefix = "T_UI_Icon_";

        [SerializeField] private List<Sprite> _sprites = new();
        private Dictionary<string, Sprite> _byName;

        public void SetSprites(IEnumerable<Sprite> sprites)
        {
            _sprites = new List<Sprite>(sprites);
            _byName = null;
        }

        public Sprite Get(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (_byName == null)
            {
                _byName = new Dictionary<string, Sprite>();
                foreach (var s in _sprites)
                    if (s != null) _byName[s.name.StartsWith(Prefix) ? s.name.Substring(Prefix.Length) : s.name] = s;
            }
            return _byName.TryGetValue(name.Replace('-', '_'), out var sprite) ? sprite : null;
        }
    }
}
