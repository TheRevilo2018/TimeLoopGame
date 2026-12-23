using GreenRock.TimeWarp.Common.Exceptions;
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

        private void Awake()
        {
            if (anchorId == -1) throw new UnityArgumentEmptyException(nameof(anchorId));
            if (player == null) throw new UnityArgumentEmptyException(nameof(player));
        }
    }

    public interface IRecordedCharacterAnchor
    {
        int AnchorId { get; }
        IXRRecordPlayer Player { get; }

        Transform Transform { get; }
        bool IsActive { get; set; }
    }
}