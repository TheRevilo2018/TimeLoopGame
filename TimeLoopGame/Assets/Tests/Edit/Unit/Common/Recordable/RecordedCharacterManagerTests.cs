using GreenRock.TimeWarp.Common.Recordable;
using NUnit.Framework;
using NSubstitute;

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
            RecordedCharacterManager iut = new(recordCreator, gateway);
            gateway.GetAnchors().Returns(new RecordedCharacterAnchor[] { new RecordedCharacterAnchor() });

            iut.LoadScene();

            gateway.Received().GetAnchors();
        }
    }
}
