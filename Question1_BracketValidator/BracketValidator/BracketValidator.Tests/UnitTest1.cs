using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BracketValidator.Tests
{
    [TestClass]
    public class BracketValidatorLogicTests
    {
        [TestMethod]
        public void ValidBracket_ReturnTrue()
        {
            Assert.IsTrue(
                BracketValidatorLogic.IsValid("([{}])")
            );
        }

        [TestMethod]
        public void InvalidBracket_ReturnFalse()
        {
            Assert.IsFalse(
                BracketValidatorLogic.IsValid("([)]")
            );
        }

        [TestMethod]
        public void OpenBracketOnly_ReturnFalse()
        {
            Assert.IsFalse(
                BracketValidatorLogic.IsValid("{")
            );
        }
    }
}
