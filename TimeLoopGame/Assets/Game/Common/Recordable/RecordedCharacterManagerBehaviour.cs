using GreenRock.TimeWarp.File;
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
            Core = new RecordedCharacterManager(FindAnyObjectByType<XRRecordCreator>(), this, new FrameFileGateway());
        }
    }

    public interface IRecordCharacterManagerGateway
    {
        IRecordedCharacterAnchor[] GetAnchors();
    }

    public class RecordedCharacterManager
    {
        IXRRecordCreator creator;
        IRecordCharacterManagerGateway unityGateway;
        IFrameFileGateway fileGateway;

        IRecordedCharacterAnchor[] anchors;
        readonly Dictionary<int, IReadOnlyList<XRFrame>> frames = new Dictionary<int, IReadOnlyList<XRFrame>>();
        int anchorId;

        public event EventHandler RecordingFinished;

        public bool Running { get; private set; } = false;

        public RecordedCharacterManager(
            IXRRecordCreator creator,
            IRecordCharacterManagerGateway unityGateway,
            IFrameFileGateway fileGateway)
        {
            this.creator = creator;
            this.unityGateway = unityGateway;
            this.fileGateway = fileGateway;

            var frameLists = fileGateway.ReadAll();
            foreach (var frame in frameLists)
            {
                frames.Add(frame.AnchorId, frame.Frames);
            }
        }

        public void StopRecording()
        {
            if (Running && anchorId >= 0)
            {
                creator.StopRecording();
                frames[anchorId] = creator.Frames;
                fileGateway.Write(anchorId, creator.Frames);
            }
            Running = false;
            RecordingFinished?.Invoke(this, EventArgs.Empty);
        }

        public void LoadScene()
        {
            anchors = unityGateway.GetAnchors();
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
            anchorId = -1;
        }

        public IRecordedCharacterAnchor SetRecordAnchor(int anchorId)
        {
            if (Running) throw new InvalidOperationException("Cannot set a new record anchor while the recording is running.");

            var target = anchors.SingleOrDefault(x => x.AnchorId == anchorId) ?? throw new KeyNotFoundException("An anchor with ID " + anchorId + " cannot be found.");
            this.anchorId = anchorId;

            target.IsActive = false;
            return target;
        }

        public void PlayRecordings(int startFrame)
        {
            if (anchorId >= 0)
            {
                creator.StartRecording();
            }
            Running = true;
            foreach (var anchor in anchors)
            {
                if (anchor.IsActive)
                {
                    anchor.Player.PlayRecording();
                }
            }
        }
    }
}