using System.Collections.Generic;
using AGVS.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AGVS.Scenarios.Apron
{
    /// <summary>
    /// Cảnh chính sân đỗ (vd. <c>Apron_TSN</c>) nạp cộng dồn các cảnh con (Logic, Ground, Props, Buildings, Lighting) —
    /// mỗi người khoá một cảnh con khi sửa, không xung đột UVC. Cảnh con nào đã mở sẵn (Editor) thì không nạp lại.
    /// </summary>
    public sealed class ApronSceneSet : MonoBehaviour
    {
        [Tooltip("Tên cảnh con theo thứ tự nạp (phải có trong Build Settings)")]
        [SerializeField] private List<string> _parts = new();

        public IReadOnlyList<string> Parts => _parts;
        public void Setup(List<string> parts) => _parts = parts;

        private void Awake()
        {
            foreach (var part in _parts)
            {
                if (string.IsNullOrEmpty(part) || SceneManager.GetSceneByName(part).isLoaded) continue;
                if (!Application.CanStreamedLevelBeLoaded(part))
                {
                    AgvsLog.Info("Apron", $"Thiếu cảnh con {part} trong Build Settings");
                    continue;
                }
                SceneManager.LoadScene(part, LoadSceneMode.Additive);
            }
        }
    }
}
