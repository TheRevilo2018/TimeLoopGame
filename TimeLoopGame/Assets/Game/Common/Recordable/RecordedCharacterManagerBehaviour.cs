using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GreenRock.TimeWarp.Common.Recordable
{
    public class RecordedCharacterManagerBehaviour : MonoBehaviour, IRecordCharacterManagerGateway
    {
        public RecordedCharacterManager Core { get; private set; }

        public IRecordedCharacterAnchor[] GetAnchors()
        {
            return FindObjectsByType<RecordedCharacterAnchor>();
        }

        private void Awake()
        {
            Core = new RecordedCharacterManager(FindAnyObjectByType<XRRecordCreator>(), this);
        }
    }

    public interface IRecordCharacterManagerGateway
    {
        IRecordedCharacterAnchor[] GetAnchors();
    }

    public class RecordedCharacterManager
    {
        IXRRecordCreator creator;
        IRecordCharacterManagerGateway gateway;

        IRecordedCharacterAnchor[] anchors;
        readonly Dictionary<int, IReadOnlyList<XRFrame>> frames = new Dictionary<int, IReadOnlyList<XRFrame>>();
        int anchorId;

        public event EventHandler RecordingFinished;

        public bool Running { get; private set; } = false;

        public RecordedCharacterManager(IXRRecordCreator creator, IRecordCharacterManagerGateway gateway)
        {
            this.creator = creator;
            this.gateway = gateway;
        }

        public void StopRecording()
        {
            if (Running)
            {
                creator.StopRecording();
                frames[anchorId] = creator.Frames;
                Running = false;
                RecordingFinished?.Invoke(this, EventArgs.Empty);
            }
        }

        public void LoadScene()
        {
            anchors = gateway.GetAnchors();
            foreach (var anchor in anchors)
            {
                if (frames.ContainsKey(anchor.AnchorId))
                {
                    anchor.Player.SetFrameList(frames[anchor.AnchorId]);
                }
                else
                {
                    anchor.Player.SetFrameList(new XRFrame[0]);
                }
            }
        }

        public IRecordedCharacterAnchor RecordAnchor(int anchorId)
        {
            var target = anchors.SingleOrDefault(x => x.AnchorId == anchorId) ?? throw new KeyNotFoundException("An anchor with ID " + anchorId + " cannot be found.");
            this.anchorId = anchorId;

            target.gameObject.SetActive(false);
            return target;
        }

        public void PlayRecordings(int startFrame)
        {
            creator.StartRecording();
            Running = true;
            foreach (var anchor in anchors)
            {
                if (anchor.isActiveAndEnabled)
                {
                    anchor.Player.PlayRecording();
                }
            }
        }
    }
}