using GreenRock.TimeWarp.Common.Recordable;
using NUnit.Framework;
using NSubstitute;
using System.Collections.Generic;

namespace GreenRock.TimeWarp.Test.Edit.Common.Recordable
{
    public class RecordedCharacterManagerTests
    {
        [Test]
        public void Constructor()
        {
            IXRRecordCreator recordCreator = Substitute.For<IXRRecordCreator>();
            IRecordCharacterManagerGateway gateway = Substitute.For<IRecordCharacterManagerGateway>();

            RecordedCharacterManager iut = new(recordCreator, gateway);
        }

        [Test]
        public void LoadScene_NoItems_NothingHappens()
        {
            IXRRecordCreator recordCreator = Substitute.For<IXRRecordCreator>();
            IRecordCharacterManagerGateway gateway = Substitute.For<IRecordCharacterManagerGateway>();
            RecordedCharacterManager iut = new(recordCreator, gateway);

            iut.LoadScene();

            gateway.Received().GetAnchors();
        }

        [Test]
        public void LoadScene_OneItem_SetsEmptyList()
        {
            IXRRecordCreator recordCreator = Substitute.For<IXRRecordCreator>();
            IRecordCharacterManagerGateway gateway = Substitute.For<IRecordCharacterManagerGateway>();
            IRecordedCharacterAnchor anchor = Substitute.For<IRecordedCharacterAnchor>();
            RecordedCharacterManager iut = new(recordCreator, gateway);
            gateway.GetAnchors().Returns(new IRecordedCharacterAnchor[] { anchor });

            //Act
            iut.LoadScene();

            //Assert
            anchor.Player.Received().SetFrameList(Arg.Is<IReadOnlyList<XRFrame>>(x => x.Count == 0));
        }
    }
}
