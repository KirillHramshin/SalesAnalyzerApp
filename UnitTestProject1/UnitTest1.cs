using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using SalesAnalyzerApp;

namespace UnitTestProject1
{
    [TestClass]
    public class SalesAnalyzerTests
    {
        private List<Order> GetTestData()
        {
            return new List<Order>
            {
                new Order { ProductName = "Телефон", Quantity = 2, Price = 10000 },
                new Order { ProductName = "Ноутбук", Quantity = 1, Price = 50000 },
                new Order { ProductName = "Телефон", Quantity = 1, Price = 10000 },
                new Order { ProductName = "Мышь", Quantity = 5, Price = 1000 }
            };
        }

        [TestMethod]
        public void Test_TotalRevenue()
        {
            var orders = GetTestData();
            var result = SalesAnalyzer.GetTotalRevenue(orders);
            Assert.AreEqual(10000 * 3 + 50000 + 1000 * 5, result);
        }

        [TestMethod]
        public void Test_MostPopularProduct()
        {
            var result = SalesAnalyzer.GetMostPopularProduct(GetTestData());
            Assert.AreEqual("Мышь", result);
        }

        [TestMethod]
        public void Test_TotalItemsSold()
        {
            var result = SalesAnalyzer.GetTotalItemsSold(GetTestData());
            Assert.AreEqual(2 + 1 + 1 + 5, result);
        }

        [TestMethod]
        public void Test_TopRevenueProduct()
        {
            var result = SalesAnalyzer.GetTopRevenueProduct(GetTestData());
            Assert.AreEqual("Ноутбук", result);
        }

        [TestMethod]
        public void Test_EmptyList()
        {
            var result = SalesAnalyzer.GetTotalRevenue(new List<Order>());
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void Test_NullList()
        {
            var result = SalesAnalyzer.GetTotalItemsSold(null);
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void Test_OneOrder()
        {
            var orders = new List<Order>
            {
                new Order { ProductName = "Клавиатура", Quantity = 2, Price = 2000 }
            };

            var result = SalesAnalyzer.GetMostPopularProduct(orders);
            Assert.AreEqual("Клавиатура", result);
        }

        [TestMethod]
        public void Test_SameProducts()
        {
            var orders = new List<Order>
            {
                new Order { ProductName = "SSD", Quantity = 1, Price = 5000 },
                new Order { ProductName = "SSD", Quantity = 2, Price = 5000 }
            };

            var result = SalesAnalyzer.GetMostPopularProduct(orders);
            Assert.AreEqual("SSD", result);
        }

        [TestMethod]
        public void Test_LargeData()
        {
            var orders = new List<Order>();

            for (int i = 0; i < 1000; i++)
            {
                orders.Add(new Order { ProductName = "A", Quantity = 1, Price = 10 });
            }

            var result = SalesAnalyzer.GetTotalItemsSold(orders);
            Assert.AreEqual(1000, result);
        }

        [TestMethod]
        public void Test_DifferentRevenue()
        {
            var orders = new List<Order>
            {
                new Order { ProductName = "A", Quantity = 1, Price = 100 },
                new Order { ProductName = "B", Quantity = 5, Price = 10 }
            };

            var result = SalesAnalyzer.GetTopRevenueProduct(orders);
            Assert.AreEqual("A", result);
        }
    }
}