using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;



public class UnitTests
{
    [Test]
    public void TestRandomContains()
    {
        GameObject testObject = new GameObject();
        Game game = testObject.AddComponent<Game>();

        List<int> numbers = new List<int> { 1, 2, 3, 4 };
        List<int> originalNumbers = numbers;

        int randomNum = game.GenerateRandom(numbers);
        Assert.Contains(randomNum, numbers);
    }

    [Test]
    public void TestRandomRemoves()
    {
        GameObject testObject = new GameObject();
        Game game = testObject.AddComponent<Game>();

        List<int> numbers = new List<int> { 1, 2, 3, 4 };
        List<int> originalNumbers = numbers;

        int randomNum = game.GenerateRandom(numbers);
        Assert.IsFalse(numbers.Contains(randomNum));
    }

    [Test]
    public void TestRandomCountDecrease()
    {
        GameObject testObject = new GameObject();
        Game game = testObject.AddComponent<Game>();

        List<int> numbers = new List<int> { 1, 2, 3, 4 };
        List<int> originalNumbers = numbers;

        int randomNum = game.GenerateRandom(numbers);
        Assert.AreEqual(3,numbers.Count);

        Object.Destroy(testObject);
    }

    [Test]
    public void Chess960WhiteHasUniquePosition()
    {
        GameObject testObject = new GameObject();
        Game game = testObject.AddComponent<Game>();

        game.Chess960();

        List<int> positions = new List<int>();

        for (int i = 0; i < 8; i++)
        {
            int xPosition = (int)game.playerWhite[i].transform.position.x;
            Assert.IsFalse(positions.Contains(xPosition));
            positions.Add(xPosition);
        }

        Object.Destroy(testObject);
    }

    [Test]
    public void Chess960CreatesCorrectNumberOfPieces()
    {
        GameObject testObject = new GameObject();
        Game game = testObject.AddComponent<Game>();

        game.Chess960();

        Assert.AreEqual(16, game.playerWhite.Length);
        Assert.AreEqual(16, game.playerBlack.Length);

        Object.Destroy(testObject);
    }
}
