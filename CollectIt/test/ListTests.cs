using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CollectIt
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void A_List_Can_Insert()
        {
            var integers = new List<int> {1,2,3};
            integers.Insert(1, 6);

            Assert.AreEqual(6, integers[1]);
        }

        [TestMethod]
        public void A_List_Can_Remove()
        {
            //Given
            var integers = new List<int> {1, 2, 3};
            //When
            integers.Remove(2);
        
            //Then
            Assert.IsTrue(integers.SequenceEqual(new [] {1, 3}));
        }

        [TestMethod]
        public void A_List_Can_Find_Things()
        {
            //Given
            var integers = new List<int> {1, 2, 3};
            //When
            
            //Then
            Assert.AreEqual(integers.IndexOf(3), 2);
        }
    }
}
