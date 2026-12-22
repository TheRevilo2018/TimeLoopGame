using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

namespace GreenRock.TimeWarp.File
{
    public class FrameFileGateway : IFrameFileGateway
    {
        readonly string framePath;
        readonly XmlSerializer serializer;

        public FrameFileGateway()
        {
            framePath = Path.Combine(Application.persistentDataPath, "SaveFiles", "Slot1", "MotionFrames");
            serializer = new XmlSerializer(typeof(XRFrameList));
        }

        public IReadOnlyList<XRFrame> Read(int anchorId)
        {
            return read(getPath(anchorId)).Frames;
        }

        public IReadOnlyList<XRFrameList> ReadAll()
        {
            var files = Directory.EnumerateFiles(framePath);
            List<XRFrameList> frames = new List<XRFrameList>();
            foreach(var file in files)
            {
                frames.Add(read(file));
            }
            return frames;
        }

        public void Write(int anchorId, IReadOnlyList<XRFrame> frameList)
        {
            var itemToWrite = new XRFrameList(anchorId, frameList);
            Write(itemToWrite);
        }

        public void Write(XRFrameList frameList)
        {
            FileStream stream = System.IO.File.OpenWrite(getPath(frameList.AnchorId));
            serializer.Serialize(stream, frameList);
        }

        private string getPath(int anchorId)
        {
            return Path.Combine(framePath, "frames" + anchorId + ".xml");
        }

        private XRFrameList read(string filePath)
        {
            FileStream stream = System.IO.File.OpenRead(filePath);
            return serializer.Deserialize(stream) as XRFrameList;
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
        void Write(int anchorId, IReadOnlyList<XRFrame> frameList);
        void Write(XRFrameList frameList);
        IReadOnlyList<XRFrame> Read(int anchorId);
        IReadOnlyList<XRFrameList> ReadAll();
    }
}