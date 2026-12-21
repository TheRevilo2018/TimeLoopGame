using UnityEngine;

namespace GreenRock.TimeWarp.Common.Recordable
{
    public class RecordedCharacterAnchor : MonoBehaviour, IRecordedCharacterAnchor
    {
        public int anchorId = -1;
        public int AnchorId => anchorId;

        public XRRecordPlayer player;
        public IXRRecordPlayer Player => player;

        public bool IsActive
        {
            get => isActiveAndEnabled;
            set => gameObject.SetActive(value);
        }

        public Transform Transform => transform;
    }

    public interface IRecordedCharacterAnchor
    {
        int AnchorId { get; }
        IXRRecordPlayer Player { get; }

        Transform Transform { get; }
        bool IsActive { get; set; }
    }
}