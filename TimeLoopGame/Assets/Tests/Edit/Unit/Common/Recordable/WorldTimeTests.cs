using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using GreenRock.TimeWarp.Common.Recordable;

public class WorldTimeTests
{
    // A Test behaves as an ordinary method
    [Test]
    public void EditTestsSimplePasses()
    {
        // Use the Assert class to test conditions
    }

    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
    [UnityTest]
    public IEnumerator Constructor()
    {
        //Arrange
        //Act
        GameObject go = new GameObject();
        var iut = go.AddComponent<WorldTimer>();
        yield return null;

        //Assert
        Assert.Zero(iut.Elapsed);
        Assert.Zero(iut.Frames);
        Assert.Zero(iut.FixedFrames);
        Assert.False(iut.Running);
    }
}