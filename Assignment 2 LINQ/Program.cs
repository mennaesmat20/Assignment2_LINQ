using Assignment_2_LINQ.DataSources;
using Assignment_2_LINQ.Models;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Assignment_2_LINQ
{
    internal class Program
    {
        static void PrintProducts(IEnumerable<string> products)
        {
            foreach (var product in products)
            {
                Console.WriteLine(product);
            }
        }
        static void Main(string[] args)
        {
            //1
            //var Result = Source.ProductList.OrderByDescending(p => p.UnitPrice).Take(3).Select(p => $"ProductName : {p.ProductName} ::: UnitPrice : {p.UnitPrice:C2}");
            //PrintProducts(Result);

            //2
            //int PageNumber = 2;
            //int PageSize = 5;
            //var Result = Source.ProductList.Skip((PageNumber - 1) * PageSize).Take(PageSize).Select(p => $"ProductId : {p.ProductID} ::: ProductName : {p.ProductName} ::: UnitPrice : {p.UnitPrice:C2}");
            //PrintProducts(Result);

            //3
            //var Rseult = Source.ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25).Select(p => $"ProductName : {p.ProductName} ::: UnitPrice : {p.UnitPrice:C2}");
            //PrintProducts(Rseult);

            //4
            //var Result = Source.ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            //Console.WriteLine(Result);

            //5
            //int[] ids = { 3, 9, 13, 18 };
            //bool Result = ids.Contains(9);
            //Console.WriteLine(Result);

            //6
            //var Result = Source.ProductList.GroupBy(p => p.Category);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Category: {item.Key}, Count: {item.Count()} Products");
            //    Console.WriteLine("===========================================");
            //}

            //7
            //var Result = Source.ProductList.GroupBy(p => p.Category);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Category: {item.Key}, Count: {item.Count()} Products");
            //    Console.WriteLine("===========================================");
            //    foreach (var item1 in item)
            //    {
            //        Console.WriteLine($"Product_Name : {item1.ProductName}");
            //    }
            //    Console.WriteLine("====================================================================");
            //}

            //8
            //var Result = Source.ProductList.GroupBy(p => p.Category).Where(g => g.Count() > 3);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Category: {item.Key}, Count: {item.Count()} Products");
            //    Console.WriteLine("===========================================");
            //    foreach (var item1 in item)
            //    {
            //        Console.WriteLine(item1);
            //    }
            //    Console.WriteLine("====================================================================");
            //}

            //9
            //var Result = from c in Source.CustomerList
            //             group c by c.Country
            //             into CustomerGroup
            //             // select { Country, Count, TotalOrderValue }. 
            //             select new
            //             {
            //                 Country = CustomerGroup.Key,
            //                 Count = CustomerGroup.Count(),
            //                 TotalOrderValue = CustomerGroup.Sum(c => c.Orders.Sum(o => o.Total))
            //             };
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Country: {item.Country}, Count: {item.Count} Customers, Total Order Value: {item.TotalOrderValue:C2}");
            //    Console.WriteLine();
            //}

            //10
            //var Result = Source.ProductList.GroupBy(p=>p.ProductName).Select(g => new { ProductName = g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) });
            //decimal TotalUnitsInStock = Result.Sum(p => p.TotalUnits);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Product: {item.ProductName} ::: Total Units in Stock: {item.TotalUnits}");
            //}
            //Console.WriteLine("============================================================================");
            //Console.WriteLine($"Total Units in Stock: {TotalUnitsInStock}");

            //11
            //var max = Source.ProductList.Max(p => p.UnitPrice);
            //var min = Source.ProductList.Min(p => p.UnitPrice);
            //Console.WriteLine($"Maximum Unit Price: {max:C2}");
            //Console.WriteLine($"Minimum Unit Price: {min:C2}");

            //12
            //var Result = Source.ProductList.Select(p => p.Category).Distinct();
            //Console.WriteLine("Distinct Product Categories:");
            //PrintProducts(Result);

            //13
            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };
            //var Result = setA.Except(setB);
            //Console.WriteLine("Product IDs in setA but not in setB:");
            //PrintProducts(Result.Select(s => $"ProductID: {s}"));

            //14
            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };
            //var Result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            //Console.WriteLine("Countries in list1 but not in list2:");
            //PrintProducts(Result);

            //15
            //var Result = Source.ProductList.ToDictionary(p => p.ProductID);
            //Console.WriteLine($"Product with ID 18: {Result[18]}");

            //16
            //var Result = Source.ProductList.First(p => p.UnitPrice > 50);
            //Console.WriteLine(Result);

            //17
            //var Result = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            //Console.WriteLine(Result);

            //18
            //int number = 7;
            //var Result = Enumerable.Range(1, 12).Select(i => $"{number} x {i} = {number * i}");
            //PrintProducts(Result);

            //19
            //var Result = Enumerable.Range(1, 30).Where(n => n % 2 == 0).Select(n => $"Even Number: {n}");
            //PrintProducts(Result);

            //20
            //var Result = Source.ProductList.Take(3).Select(p=>p.ProductName).Concat(Source.CustomerList.Take(3).Select(c => c.CompanyName));
            //PrintProducts(Result);

            //21
            //var Result = Source.ProductList.Zip(Source.CustomerList, (p, c) => $"ProductName: {p.ProductName} sold to CompanyName: {c.CompanyName}");
            //PrintProducts(Result);

        }
    }
}
