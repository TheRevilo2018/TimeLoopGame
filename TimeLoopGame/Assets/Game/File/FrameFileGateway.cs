using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
            if (!Directory.Exists(framePath)) Directory.CreateDirectory(framePath);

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
            var itemToWrite = new XRFrameList(anchorId, frameList.ToList());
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
        public XRFrameList(int anchorId, List<XRFrame> frames)
        {
            AnchorId = anchorId;
            Frames = frames;
        }

        public XRFrameList() { }

        public int AnchorId { get; set; } = -1;
        public List<XRFrame> Frames { get; set; } = new List<XRFrame>();
    }


    public interface IFrameFileGateway
    {
        void Write(int anchorId, IReadOnlyList<XRFrame> frameList);
        void Write(XRFrameList frameList);
        IReadOnlyList<XRFrame> Read(int anchorId);
        IReadOnlyList<XRFrameList> ReadAll();
    }
}