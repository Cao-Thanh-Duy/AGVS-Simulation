using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Mọi thứ người chơi nhắm tâm vào rồi bấm E / chuột trái.
    /// Lưu ý Unity: mỗi MonoBehaviour phải nằm trong file trùng tên lớp, nếu không cảnh mất tham chiếu script.
    /// </summary>
    public abstract class Interactable : MonoBehaviour
    {
        public abstract string DisplayName { get; }
        public virtual string ActionHint => "Xem thông tin";
        /// <summary>Tương tác được khi đang ngồi trong cabin.</summary>
        public virtual bool AvailableFromCabin => true;
        /// <summary>Tương tác được khi đứng ngoài xe.</summary>
        public virtual bool AvailableOutside => true;
        public abstract void Interact();
    }
}
