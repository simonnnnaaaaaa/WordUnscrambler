using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using WordUnscrambler;

namespace WordUnscrambler.Test.Unit
{
    [TestClass]
    public class WordMatcherTest
    {
        private readonly WordMatcher _wordMatcher = new WordMatcher();

        [TestMethod]
        public void ScrambledWordMatchesGivenWordInTheList()
        {
            string[] words = { "cat", "chair", "more" };
            string[] scrambledWords = {"omre"};

            var matchedWords = _wordMatcher.Match(scrambledWords, words);

            Assert.IsTrue(matchedWords.Count == 1);
            Assert.IsTrue(matchedWords[0].Word.Equals("more"));
            Assert.IsTrue(matchedWords[0].ScrambledWord.Equals("omre"));

        }

        [TestMethod]
        public void ScrambledWordMatchesGivenWordsInTheList()
        {
            string[] words = { "cat", "chair", "more" };
            string[] scrambledWords = { "atc", "omre" };

            var matchedWords = _wordMatcher.Match(scrambledWords, words);

            Assert.IsTrue(matchedWords.Count == 2);
            Assert.IsTrue(matchedWords[1].Word.Equals("more"));
            Assert.IsTrue(matchedWords[1].ScrambledWord.Equals("omre"));
            Assert.IsTrue(matchedWords[0].Word.Equals("cat"));
            Assert.IsTrue(matchedWords[0].ScrambledWord.Equals("atc"));

        }
    }
}
