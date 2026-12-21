
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GreenRock.TimeWarp.File
{
    public class FrameFileGateway : IFrameFileGateway
    {
        public IReadOnlyList<XRFrame> Read(int anchorId)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<XRFrameList> ReadAll()
        {
            throw new NotImplementedException();
        }

        public bool Write(int anchorId, IReadOnlyList<XRFrame> frameList)
        {
            throw new NotImplementedException();
        }

        public bool Write(XRFrameList frameList)
        {
            throw new NotImplementedException();
        }
    }


    public class XRFrameList
    {
        public XRFrameList(int anchorId, IReadOnlyList<XRFrame> frames)
        {
            AnchorId = anchorId;
            Frames = frames;
        }

        public int AnchorId { get; }
        public IReadOnlyList<XRFrame> Frames { get; }
    }


    public interface IFrameFileGateway
    {
        bool Write(int anchorId, IReadOnlyList<XRFrame> frameList);
        bool Write(XRFrameList frameList);
        IReadOnlyList<XRFrame> Read(int anchorId);
        IReadOnlyList<XRFrameList> ReadAll();
    }
}