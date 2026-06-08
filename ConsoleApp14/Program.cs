using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sample data setup
            List<Product> ProductList = new List<Product>
            {
                new Product { ProductID = 1, Name = "Chai", Category = "Beverages", UnitPrice = 18.00m, UnitsInStock = 39 },
                new Product { ProductID = 3, Name = "Chang", Category = "Beverages", UnitPrice = 19.00m, UnitsInStock = 17 },
                new Product { ProductID = 5, Name = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10.00m, UnitsInStock = 13 },
                new Product { ProductID = 7, Name = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22.00m, UnitsInStock = 53 },
                new Product { ProductID = 9, Name = "Boston Crab Meat", Category = "Seafood", UnitPrice = 18.40m, UnitsInStock = 123 },
                new Product { ProductID = 11, Name = "Jack's New England Clam Chowder", Category = "Seafood", UnitPrice = 9.65m, UnitsInStock = 0 },
                new Product { ProductID = 13, Name = "Konbu", Category = "Seafood", UnitPrice = 6.00m, UnitsInStock = 24 },
                new Product { ProductID = 15, Name = "Röd Kaviar", Category = "Seafood", UnitPrice = 15.00m, UnitsInStock = 15 },
                new Product { ProductID = 18, Name = "Carnarvon Tigers", Category = "Seafood", UnitPrice = 62.50m, UnitsInStock = 42 },
                new Product { ProductID = 20, Name = "Ikura", Category = "Seafood", UnitPrice = 31.00m, UnitsInStock = 31 }
            };

            List<Customer> CustomerList = new List<Customer>
            {
                new Customer { CustomerID = 1, CompanyName = "Alfreds Futterkiste", Country = "Germany" },
                new Customer { CustomerID = 2, CompanyName = "Ana Trujillo Emparedados y helados", Country = "France" },
                new Customer { CustomerID = 3, CompanyName = "Antonio Moreno Taquería", Country = "UK" },
                new Customer { CustomerID = 4, CompanyName = "Around the Horn", Country = "Spain" },
                new Customer { CustomerID = 5, CompanyName = "Berglunds snabbköp", Country = "USA" }
            };

            // Q1: Get top 3 most expensive products
            Console.WriteLine("=== Q1: Top 3 Most Expensive Products ===");
            var top3Expensive = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
            foreach (var product in top3Expensive)
            {
                Console.WriteLine($"{product.Name}: {product.UnitPrice:C}");
            }

            // Q2: Show page 2 of products, with page size = 5
            Console.WriteLine("\n=== Q2: Page 2 (Page Size 5) ===");
            int pageSize = 5;
            int pageNumber = 2;
            var page2 = ProductList.Skip((pageNumber - 1) * pageSize).Take(pageSize);
            foreach (var product in page2)
            {
                Console.WriteLine($"{product.Name} - {product.UnitPrice:C}");
            }

            // Q3: Take products as long as UnitPrice is less than $25 (list ordered by price)
            Console.WriteLine("\n=== Q3: Products While Price < $25 ===");
            var productsUnder25 = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
            foreach (var product in productsUnder25)
            {
                Console.WriteLine($"{product.Name}: {product.UnitPrice:C}");
            }

            // Q4: Check if ALL products in "Seafood" category are in stock
            Console.WriteLine("\n=== Q4: All Seafood Products In Stock? ===");
            bool allSeafoodInStock = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            Console.WriteLine($"All Seafood products in stock: {allSeafoodInStock}");

            // Q5: Check if the ID list contains 9
            Console.WriteLine("\n=== Q5: Check if ID List Contains 9 ===");
            int[] ids = { 3, 9, 13, 18 };
            bool contains9 = ids.Contains(9);
            Console.WriteLine($"Contains 9: {contains9}");

            // Q6: Group all products by Category and print each group with product count
            Console.WriteLine("\n=== Q6: Products Grouped by Category with Count ===");
            var productsByCategory = ProductList.GroupBy(p => p.Category);
            foreach (var group in productsByCategory)
            {
                Console.WriteLine($"Category: {group.Key}, Count: {group.Count()}");
                foreach (var product in group)
                {
                    Console.WriteLine($"  - {product.Name}");
                }
            }

            // Q7: Group products by Category and project only product names per group
            Console.WriteLine("\n=== Q7: Products Grouped by Category (Names Only) ===");
            var productNamesByCategory = ProductList.GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, ProductNames = g.Select(p => p.Name) });
            foreach (var group in productNamesByCategory)
            {
                Console.WriteLine($"Category: {group.Category}");
                Console.WriteLine($"  Names: {string.Join(", ", group.ProductNames)}");
            }

            // Q8: Find all categories that have MORE THAN 3 products
            Console.WriteLine("\n=== Q8: Categories with More Than 3 Products ===");
            var categoriesWithMoreThan3 = ProductList.GroupBy(p => p.Category)
                .Where(g => g.Count() > 3)
                .Select(g => g.Key);
            foreach (var category in categoriesWithMoreThan3)
            {
                Console.WriteLine(category);
            }

            // Q9: Using QUERY SYNTAX, group customers by Country
            Console.WriteLine("\n=== Q9: Customers Grouped by Country (Query Syntax) ===");
            var customersByCountry = from customer in CustomerList
                                     group customer by customer.Country into countryGroup
                                     select new
                                     {
                                         Country = countryGroup.Key,
                                         Count = countryGroup.Count(),
                                         TotalOrderValue = countryGroup.Sum(c => (decimal?)c.TotalOrders) ?? 0
                                     };
            foreach (var group in customersByCountry)
            {
                Console.WriteLine($"Country: {group.Country}, Count: {group.Count}, Total Order Value: {group.TotalOrderValue:C}");
            }

            // Q10: Calculate total units in stock across all products
            Console.WriteLine("\n=== Q10: Total Units In Stock ===");
            int totalStock = ProductList.Sum(p => p.UnitsInStock);
            Console.WriteLine($"Total units in stock: {totalStock}");

            // Q11: Find cheapest and most expensive product prices
            Console.WriteLine("\n=== Q11: Cheapest and Most Expensive Prices ===");
            decimal cheapestPrice = ProductList.Min(p => p.UnitPrice);
            decimal mostExpensivePrice = ProductList.Max(p => p.UnitPrice);
            Console.WriteLine($"Cheapest price: {cheapestPrice:C}");
            Console.WriteLine($"Most expensive price: {mostExpensivePrice:C}");

            // Q12: Get distinct list of all product categories
            Console.WriteLine("\n=== Q12: Distinct Product Categories ===");
            var distinctCategories = ProductList.Select(p => p.Category).Distinct();
            foreach (var category in distinctCategories)
            {
                Console.WriteLine(category);
            }

            // Q13: Find product IDs that are in setA but NOT in setB
            Console.WriteLine("\n=== Q13: IDs in SetA but Not in SetB ===");
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var inANotB = setA.Except(setB);
            Console.WriteLine($"IDs in A but not B: {string.Join(", ", inANotB)}");

            // Q14: Find countries that appear in list1 but NOT in list2 (case-insensitive)
            Console.WriteLine("\n=== Q14: Countries in List1 but Not List2 (Case-Insensitive) ===");
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var countriesInList1NotList2 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine($"Countries: {string.Join(", ", countriesInList1NotList2)}");

            // Q15: Build Dictionary<int, Product> keyed by ProductID, retrieve product with ID 18
            Console.WriteLine("\n=== Q15: Dictionary with Product ID 18 ===");
            Dictionary<int, Product> productDictionary = ProductList.ToDictionary(p => p.ProductID);
            if (productDictionary.TryGetValue(18, out Product product18))
            {
                Console.WriteLine($"Product ID 18: {product18.Name}, Price: {product18.UnitPrice:C}");
            }
            else
            {
                Console.WriteLine("Product with ID 18 not found");
            }

            // Q16: Get first product whose price is greater than $50
            Console.WriteLine("\n=== Q16: First Product with Price > $50 ===");
            var firstOver50 = ProductList.FirstOrDefault(p => p.UnitPrice > 50);
            if (firstOver50 != null)
            {
                Console.WriteLine($"First product over $50: {firstOver50.Name}, Price: {firstOver50.UnitPrice:C}");
            }
            else
            {
                Console.WriteLine("No product over $50 found");
            }

            // Q17: Try to get first product with price > $500 (returns null instead of throwing)
            Console.WriteLine("\n=== Q17: First Product with Price > $500 (Safe) ===");
            var firstOver500 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            if (firstOver500 != null)
            {
                Console.WriteLine($"Found: {firstOver500.Name}");
            }
            else
            {
                Console.WriteLine("No product over $500 found (null returned)");
            }

            // Q18: Generate multiplication table row for 7
            Console.WriteLine("\n=== Q18: Multiplication Table Row for 7 ===");
            var tableRow7 = Enumerable.Range(1, 10).Select(n => $"{7} x {n} = {7 * n}");
            foreach (var item in tableRow7)
            {
                Console.WriteLine(item);
            }

            // Q19: Generate even numbers between 1 and 30
            Console.WriteLine("\n=== Q19: Even Numbers 1-30 ===");
            var evenNumbers = Enumerable.Range(1, 30).Where(n => n % 2 == 0);
            Console.WriteLine(string.Join(", ", evenNumbers));

            // Q20: Concatenate first 3 product names with first 3 customer company names
            Console.WriteLine("\n=== Q20: First 3 Products + First 3 Customers ===");
            var first3Products = ProductList.Take(3).Select(p => p.Name);
            var first3Customers = CustomerList.Take(3).Select(c => c.CompanyName);
            var concatenatedSequence = first3Products.Concat(first3Customers);
            foreach (var item in concatenatedSequence)
            {
                Console.WriteLine(item);
            }

            // Q21: Pair each product with a customer (by position)
            Console.WriteLine("\n=== Q21: Product Sold To Customer (by position) ===");
            var productCustomerPairs = ProductList.Take(5).Zip(CustomerList, (product, customer) =>
                $"{product.Name} sold to {customer.CompanyName}");
            foreach (var pair in productCustomerPairs)
            {
                Console.WriteLine(pair);
            }
        }
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    public class Order
    {
        public string CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal OrderValue { get; set; }
    }

    public class Customer
    {
        public int CustomerID { get; set; }
        public string CompanyName { get; set; }
        public string Country { get; set; }
        public decimal TotalOrders { get; set; }
    }
}
