using ConsoleApp21.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Assignment 1
            List<Product> products = new List<Product>()
            {
                new Product { ProductID=1, ProductName="Apple", Category="Fruit", UnitPrice=2.5m, UnitsInStock=0 },
                new Product { ProductID=2, ProductName="Banana", Category="Fruit", UnitPrice=1.5m, UnitsInStock=10 },
                new Product { ProductID=3, ProductName="Laptop", Category="Electronics", UnitPrice=900m, UnitsInStock=5 },
                new Product { ProductID=4, ProductName="Pen", Category="Stationery", UnitPrice=4m, UnitsInStock=20 },
                new Product { ProductID=5, ProductName="Headphones", Category="Electronics", UnitPrice=50m, UnitsInStock=2 }
            };
            List<Customer> customers = new List<Customer>()
            {
                new Customer {
                    CustomerID="A1", CustomerName="Abdelaziz Tarek",
                    Orders = new List<Order> {
                        new Order { OrderID=1, OrderDate=new DateTime(1997,5,12), Total=300 },
                        new Order { OrderID=2, OrderDate=new DateTime(1998,12,1), Total=1200 },
                        new Order { OrderID=3, OrderDate=new DateTime(1999,3,4), Total=250 }
                    }.ToArray()
                }
            };
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            int[] numbersPosTest = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };


            //RESTRICTION OPERATORS
            #region Q1
            //var r1 = products.Where(p => p.UnitsInStock == 0);
            //Console.WriteLine("1) Out of stock products:");
            //foreach (var p in r1) Console.WriteLine(p.ProductName);
            #endregion

            #region Q2
            //var r2 = products.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3m);
            //Console.WriteLine("In stock & price > 3.00:");
            //foreach (var p in r2) Console.WriteLine(p.ProductName);
            #endregion

            #region Q3
            //var r3 = digits.Where((digit, index) => digit.Length < index);
            //Console.WriteLine("Digits with name shorter than index:");
            //foreach (var d in r3) Console.WriteLine(d);
            #endregion

            //ORDERING OPERATORS
            #region Q1
            //var o1 = products.OrderBy(p => p.ProductName);
            //Console.WriteLine("Products sorted by name:");
            //foreach (var p in o1) Console.WriteLine(p.ProductName);
            #endregion

            #region Q2
            //var o2 = words.OrderBy(w => w.ToLower());
            //Console.WriteLine("Case-insensitive sorted words:");
            //foreach (var w in o2) Console.WriteLine(w);
            #endregion

            #region Q3
            //var o3 = products.OrderByDescending(p => p.UnitsInStock);
            //Console.WriteLine("Products sorted by units in stock (desc):");
            //foreach (var p in o3) Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
            #endregion

            #region Q4
            //var o4 = digits.OrderBy(d => d.Length).ThenBy(d => d);
            //Console.WriteLine("Digits sorted by length then alphabetically:");
            //foreach (var d in o4) Console.WriteLine(d);
            #endregion

            #region Q5
            //var o5 = words.OrderBy(w => w.Length).ThenBy(w => w.ToLower());
            //Console.WriteLine("Words sorted by length then alphabetically:");
            //foreach (var w in o5) Console.WriteLine(w);
            #endregion

            #region Q6
            //var o6 = products.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //Console.WriteLine("Products sorted by category then price desc:");
            //foreach (var p in o6) Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q7
            //var o7 = words.OrderBy(w => w.Length).ThenByDescending(w => w.ToLower());
            //Console.WriteLine("Words sorted by length then alphabetical desc:"); 
            //foreach (var w in o7) Console.WriteLine(w);
            #endregion

            #region Q8
            //var o8 = digits.Where(d => d.Length > 1 && d[1] == 'i').Reverse();
            //Console.WriteLine("Digits with second letter 'i' reversed:");
            //foreach (var d in o8) Console.WriteLine(d);
            #endregion

            //TRANSFORMATION OPERATORS
            #region Q1
            //var t1 = products.Select(p => p.ProductName);
            //Console.WriteLine("Product names only:");
            //foreach (var p in t1) Console.WriteLine(p);
            #endregion

            #region Q2
            //var t2 = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            //Console.WriteLine("Uppercase & lowercase versions:");
            //foreach (var x in t2) Console.WriteLine($"{x.Upper} | {x.Lower}");
            #endregion

            #region Q3
            //var t3 = products.Select(p => new { p.ProductID, p.ProductName, Price = p.UnitPrice });
            //Console.WriteLine("Products with renamed price:");
            //foreach (var p in t3) Console.WriteLine($"{p.ProductName} - {p.Price}");
            #endregion

            #region Q4
            //var t4 = numbersPosTest.Select((val, index) => new { Number = val, MatchesIndex = val == index });
            //Console.WriteLine("\n4) Number matches its index:");
            //foreach (var x in t4) Console.WriteLine($"{x.Number} matches index = {x.MatchesIndex}");
            #endregion

            #region Q5
            //var t5 = from a in numbersA
            //         from b in numbersB
            //         where a < b
            //         select new { A = a, B = b };
            //Console.WriteLine("\n5) Pairs where A < B:");
            //foreach (var x in t5) Console.WriteLine($"{x.A} < {x.B}");
            #endregion

            #region Q6
            //var t6 = customers.SelectMany(c => c.Orders).Where(o => o.Total < 500);
            //Console.WriteLine("Orders with total < 500:");
            //foreach (var o in t6) Console.WriteLine($"{o.OrderID} - {o.Total}");
            #endregion

            #region Q7
            //var t7 = customers.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >= 1998);
            //Console.WriteLine("Orders from 1998 or later:");
            //foreach (var o in t7) Console.WriteLine($"{o.OrderID} - {o.OrderDate.ToShortDateString()}");
            #endregion
        }
    }
}
