using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using StringSorterLogic;

namespace StringSorterTests.cs
{
    [TestClass]
    public class StringSorterTests
    {
        [TestMethod]
        public void Sort_TH19_SG20_TH2_Return_SG20_TH2_TH19()
        {
            string[] input =
            {
                "TH19",
                "SG20",
                "TH2"
            };

            string[] expected =
            {
                "SG20",
                "TH2",
                "TH19"
            };

            CollectionAssert.AreEqual(
                expected,
                StringSorter.Sort(input)
            );
        }

        [TestMethod]
        public void Sort_TH10_TH3Netflix_TH1_TH7_Return_TH1_TH3Netflix_TH7_TH10()
        {
            string[] input =
            {
                "TH10",
                "TH3Netflix",
                "TH1",
                "TH7"
            };

            string[] expected =
            {
                "TH1",
                "TH3Netflix",
                "TH7",
                "TH10"
            };

            CollectionAssert.AreEqual(
                expected,
                StringSorter.Sort(input)
            );
        }
    }
}
