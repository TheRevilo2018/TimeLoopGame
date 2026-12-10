using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using GreenRock.TimeWarp.Common.Recordable;

namespace GreenRock.TimeWarp.Tests.Unit.Common.Recordable
{

    public class WorldTimeTests
    {
        [UnityTest]
        public IEnumerator Constructor()
        {
            //Arrange
            //Act
            GameObject go = new();
            var iut = go.AddComponent<WorldTimer>();
            yield return null;

            //Assert
            Assert.Zero(iut.Elapsed);
            Assert.Zero(iut.Frames);
            Assert.Zero(iut.FixedFrames);
            Assert.False(iut.Running);
        }

        [UnityTest]
        public IEnumerator Start_OneSecond_FiftyFrames()
        {
            //Arrange
            GameObject go = new();
            var iut = go.AddComponent<WorldTimer>();
            yield return null;

            //Act
            iut.StartTime(1.0f);

            //Assert
            Assert.AreEqual(1, iut.Elapsed, 0.001);
            Assert.AreEqual(0, iut.Frames);
            Assert.AreEqual(50, iut.FixedFrames);
            Assert.True(iut.Running);
        }

        [UnityTest]
        public IEnumerator Start_FiftyFrames_OneSecond()
        {
            //Arrange
            GameObject go = new();
            var iut = go.AddComponent<WorldTimer>();
            yield return null;

            //Act
            iut.StartTime(50);

            //Assert
            Assert.AreEqual(1, iut.Elapsed, 0.001);
            Assert.AreEqual(0, iut.Frames);
            Assert.AreEqual(50, iut.FixedFrames);
            Assert.True(iut.Running);
        }

        [UnityTest]
        public IEnumerator Start_SeveralFrames_UpdateCounts()
        {
            //Arrange
            GameObject go = new();
            var iut = go.AddComponent<WorldTimer>();

            //Act
            iut.StartTime();
            yield return new WaitForSeconds(0.1f);

            //Assert
            Assert.AreEqual(0.1, iut.Elapsed, 0.005);
            Assert.AreEqual(5, iut.FixedFrames);
            Assert.True(iut.Running);
        }
    }
}