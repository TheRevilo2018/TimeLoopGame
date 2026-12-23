using GreenRock.TimeWarp.Common.Recordable;
using NUnit.Framework;
using NSubstitute;
using System.Collections.Generic;
using GreenRock.TimeWarp.File;
using UnityEngine;
using System;

namespace GreenRock.TimeWarp.Test.Edit.Common.Recordable
{
    public class RecordedCharacterManagerTests
    {
        [Test]
        public void Constructor()
        {
            TestStructure ts = new TestStructure();
            ts.ConstructIut();

            Assert.False(ts.iut.Running);
        }

        [Test]
        public void LoadScene_NoItems_NothingHappens()
        {
            TestStructure ts = new TestStructure();
            ts.ConstructIut();

            ts.iut.LoadScene();

            ts.unityGateway.Received().GetAnchors();
        }

        [Test]
        public void LoadScene_OneItem_SetsEmptyList()
        {
            TestStructure ts = new();
            TestAnchor anchor = new(1);
            ts.unityGateway.GetAnchors().Returns(new IRecordedCharacterAnchor[] { anchor });
            ts.ConstructIut();

            //Act
            ts.iut.LoadScene();

            //Assert
            anchor.Player.Received().SetFrameList(Arg.Is<IReadOnlyList<XRFrame>>(x => x.Count == 0));
        }

        [Test]
        public void LoadScene_ThreeMixed_SetsOneList()
        {
            TestStructure ts = new TestStructure();

            TestAnchor recordedAnchor = new(1);
            TestAnchor emptyAnchor = new(3);
            ts.unityGateway.GetAnchors().Returns(new IRecordedCharacterAnchor[] { recordedAnchor, emptyAnchor });
            ts.fileGateway.ReadAll().Returns(new[]
            {
                new XRFrameList(1, new List<XRFrame>() {new()}),
                new XRFrameList(2, new List<XRFrame>() {new()}),
            });
            ts.ConstructIut();

            //Act
            ts.iut.LoadScene();

            //Assert
            recordedAnchor.Player.Received().SetFrameList(Arg.Is<IReadOnlyList<XRFrame>>(x => x.Count == 1));
            emptyAnchor.Player.Received().SetFrameList(Arg.Is<IReadOnlyList<XRFrame>>(x => x.Count == 0));
        }

        [Test]
        public void PlayRecordins_AnchorNotSet_StartsPlaying()
        {
            TestStructure ts = new();
            TestAnchor anchor = new(1);
            ts.unityGateway.GetAnchors().Returns(new IRecordedCharacterAnchor[] { anchor });
            ts.ConstructIut();
            ts.iut.LoadScene();

            //Act
            ts.iut.PlayRecordings(0);

            //Assert
            anchor.Player.Received().PlayRecording();
            ts.recordCreator.DidNotReceive().StartRecording();
            Assert.True(ts.iut.Running);
        }

        [Test]
        public void PlayRecordins_AnchorSet_NotPlaying()
        {
            TestStructure ts = new();
            TestAnchor anchor = new(1);
            ts.unityGateway.GetAnchors().Returns(new IRecordedCharacterAnchor[] { anchor });
            ts.ConstructIut();
            ts.iut.LoadScene();

            //Act
            ts.iut.SetRecordAnchor(1);
            ts.iut.PlayRecordings(0);

            //Assert
            anchor.Player.DidNotReceive().PlayRecording();
            ts.recordCreator.Received().StartRecording();
            Assert.True(ts.iut.Running);
        }

        [Test]
        public void SetAnchor_AlreadyRecording_ThrowsException()
        {
            TestStructure ts = new();
            TestAnchor anchor = new(1);
            ts.unityGateway.GetAnchors().Returns(new IRecordedCharacterAnchor[] { anchor });
            ts.ConstructIut();
            ts.iut.LoadScene();

            //Act
            ts.iut.PlayRecordings(0);
            Assert.Throws<InvalidOperationException>(() => ts.iut.SetRecordAnchor(1));
        }

        [Test]
        public void StopRecording_AnchorSet_WritesResult()
        {
            TestStructure ts = new();
            TestAnchor anchor = new(1);
            ts.unityGateway.GetAnchors().Returns(new IRecordedCharacterAnchor[] { anchor });
            ts.ConstructIut();
            ts.iut.LoadScene();
            ts.iut.SetRecordAnchor(1);
            ts.iut.PlayRecordings(0);

            //Act
            ts.iut.StopRecording();

            //Assert
            ts.recordCreator.Received().StopRecording();
            ts.fileGateway.Received().Write(1, Arg.Any<IReadOnlyList<XRFrame>>());
            Assert.False(ts.iut.Running);
        }

        [Test]
        public void StopRecording_AnchorNotSet_DoesNotWriteResult()
        {
            TestStructure ts = new();
            TestAnchor anchor = new(1);
            ts.unityGateway.GetAnchors().Returns(new IRecordedCharacterAnchor[] { anchor });
            ts.ConstructIut();
            ts.iut.LoadScene();
            ts.iut.PlayRecordings(0);

            //Act
            ts.iut.StopRecording();

            //Assert
            ts.recordCreator.DidNotReceive().StopRecording();
            ts.fileGateway.DidNotReceiveWithAnyArgs().Write(1, null);
            Assert.False(ts.iut.Running);
        }

        [Test]
        public void StopRecording_NotStarted_DoesNotWriteResult()
        {
            TestStructure ts = new();
            TestAnchor anchor = new(1);
            ts.unityGateway.GetAnchors().Returns(new IRecordedCharacterAnchor[] { anchor });
            ts.ConstructIut();
            ts.iut.LoadScene();
            ts.iut.SetRecordAnchor(1);

            //Act
            ts.iut.StopRecording();

            //Assert
            ts.recordCreator.DidNotReceive().StopRecording();
            ts.fileGateway.DidNotReceiveWithAnyArgs().Write(1, null);
            Assert.False(ts.iut.Running);
        }


        private class TestStructure
        {
            public IXRRecordCreator recordCreator;
            public IRecordCharacterManagerGateway unityGateway;
            public IFrameFileGateway fileGateway;

            public RecordedCharacterManager iut;

            public TestStructure()
            {
                recordCreator = Substitute.For<IXRRecordCreator>();
                unityGateway = Substitute.For<IRecordCharacterManagerGateway>();
                fileGateway = Substitute.For<IFrameFileGateway>();
            }

            public void ConstructIut()
            {
                iut = new(recordCreator, unityGateway, fileGateway);
            }
        }


        private class TestAnchor : IRecordedCharacterAnchor
        {
            public TestAnchor(int anchorId)
            {
                AnchorId = anchorId;
                Player = Substitute.For<IXRRecordPlayer>();
            }

            public int AnchorId { get; }

            public IXRRecordPlayer Player { get; }

            public Transform Transform => throw new System.NotImplementedException();

            public bool IsActive { get; set; } = true;
        }
    }
}
