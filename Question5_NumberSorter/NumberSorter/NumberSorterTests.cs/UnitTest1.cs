using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NumberSorter.Tests
{
   [TestClass]
    public class NumberSorterTests
    {
        [TestMethod]
        public void SortDescending_3008_Return8300()
        {
            int result = NumberSorter.SortDescending(3008);

            Assert.AreEqual(8300, result);
        }

        [TestMethod]
        public void SortDescending_1989_Return9981()
        {
            int result = NumberSorter.SortDescending(1989);

            Assert.AreEqual(9981, result);
        }

        [TestMethod]
        public void SortDescending_2679_Return9762()
        {
            int result = NumberSorter.SortDescending(2679);

            Assert.AreEqual(9762, result);
        }

        [TestMethod]
        public void SortDescending_9163_Return9631()
        {
            int result = NumberSorter.SortDescending(9163);

            Assert.AreEqual(9631, result);
        }
    }
}
