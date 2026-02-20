using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;



public class UnitTests
{

    [Test]
    public void GameComponentCanBeAdded()
    {
        var go = new GameObject();
        var game = go.AddComponent<Game>();

        Assert.IsNotNull(game);
    }

    [Test]
    public void TestRandomContains()
    {
        GameObject testObject = new GameObject();
        Game game = testObject.AddComponent<Game>();

        List<int> numbers = new List<int> { 1, 2, 3, 4 };
        List<int> originalNumbers = new List<int>(numbers) ;

        int randomNum = game.GenerateRandom(numbers);

        Assert.IsFalse(numbers == originalNumbers);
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
    public void Chess960CreatesCorrectNumberOfPieces()
    {
        GameObject testObject = new GameObject();
        Game game = testObject.AddComponent<Game>();

        GameObject tempPiece = new GameObject();
        tempPiece.AddComponent<Chessman>();
        game.chesspiece = tempPiece;

        game.Chess960();

        Assert.AreEqual(16, game.playerWhite.Length);
        Assert.AreEqual(16, game.playerBlack.Length);

        Object.Destroy(testObject);
    }
}
