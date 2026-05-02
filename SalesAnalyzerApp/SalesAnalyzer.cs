using System;
using System.Collections.Generic;
using System.Linq;

namespace SalesAnalyzerApp
{
    public class Order
    {
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public double Price { get; set; }
    }

    public class SalesAnalyzer
    {
        // Общая выручка
        public static double GetTotalRevenue(List<Order> orders)
        {
            if (orders == null || orders.Count == 0)
                return 0;

            return orders.Sum(o => o.Price * o.Quantity);
        }

        // Самый популярный товар (по количеству)
        public static string GetMostPopularProduct(List<Order> orders)
        {
            if (orders == null || orders.Count == 0)
                return "";

            return orders
                .GroupBy(o => o.ProductName)
                .OrderByDescending(g => g.Sum(o => o.Quantity))
                .First().Key;
        }

        // Общее количество проданных товаров
        public static int GetTotalItemsSold(List<Order> orders)
        {
            if (orders == null)
                return 0;

            return orders.Sum(o => o.Quantity);
        }

        // Товар с максимальной выручкой
        public static string GetTopRevenueProduct(List<Order> orders)
        {
            if (orders == null || orders.Count == 0)
                return "";

            return orders
                .GroupBy(o => o.ProductName)
                .OrderByDescending(g => g.Sum(o => o.Quantity * o.Price))
                .First().Key;
        }
    }
}