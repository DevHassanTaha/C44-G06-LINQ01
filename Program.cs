using Demo01;
using Demo01.Data;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Threading;
using static Demo01.ListGenerator;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace LinqDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ – Transformation Operators 
            #region 1. Return a sequence of just the names of a list of products. 
            //var productNames = from Product in ProductList
            //                   select Product.ProductName;


            //var productNames2 = ProductList.Select(product => product.ProductName);




            //foreach (var name in productNames2)
            //{
            //    Console.WriteLine(name);
            //}
            #endregion

            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types). 
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var query = words.Select(word => new
            //{
            //    Upper = word.ToUpper(),
            //    Lower = word.ToLower()
            //});
            //foreach (var item in query)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 3. Returns all pairs of numbers from both arrays such that the number from numbersA is less  than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var result = from a in numbersA
            //             from b in numbersB
            //             where a < b
            //             select new{a, b};
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.a} is less than {item.b}");
            //}
            #endregion

            #region 4. Select all orders where the order total is less than 500.00. 
            //var result = CustomerList.SelectMany(Customer => Customer.Orders)
            //                           .Where(Order => Order.Total < 500);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //var result2 = from customer in CustomerList
            //              from order in customer.Orders
            //              where order.Total < 500
            //              select order;
            //foreach (var item in result2)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 5.Determine if the value of int in an array match their position in the array. 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var matches = Arr.Select((num, index) => new { num, index, IsMatch = (num == index) });
            //foreach (var item in matches)
            //{
            //    Console.WriteLine($"Value: {item.num}, Index: {item.index}, Match: {item.IsMatch}");
            //}
            #endregion
            #endregion

            #region LINQ - Restriction Operators>< 
            #region 1. Find all products that are out of stock.
            //var result = from product in ProductList
            //             where product.UnitsInStock == 0
            //             select product;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}




            //var result2 = ProductList.Where(product => product.UnitsInStock == 0);
            //foreach (var item in result2)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 2. Find all products that are in stock and cost more than 3.00 per unit. 
            //var result = ProductList.Where(product => product.UnitsInStock >0 && product.UnitPrice > 3.00M);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 3.Returns Numbers whose Position is Match their value  int[] Arr = {3,4,2,0,1,5,6}; 
            //int[] Arr = { 3, 4, 2, 0, 1, 5, 6 };

            //var result = Arr.Select((num, index) => new { num, index })
            //                   .Where(x => x.num == x.index);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Value: {item.num}, Index: {item.index}");
            //}

            #endregion

            #region 4.Produce a sequence containing some properties of Products, including UnitPrice which is  renamed to Price in the result
            //var result = ProductList.Select(product => new
            //{
            //    product.ProductID,
            //    product.ProductName,
            //    Price = product.UnitPrice
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 5.Select all orders where the order was made in 1998 or later. 
            //var result = CustomerList.SelectMany(customer => customer.Orders)
            //                           .Where(order => order.OrderDate.Year >= 1998);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion

            #region LINQ - Ordering Operators 
            #region 1. Sort a list of products by name
            //var result = ProductList.OrderBy(product => product.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 2. Sort a list of products by units in stock from highest to lowest. 
            //var result = ProductList.OrderByDescending(product => product.UnitsInStock);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 3. Sort a list of digits, first by length of their name, and then alphabetically by the name itself. 
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.OrderBy(word => word.Length).ThenBy(word => word);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 4. Sort a list of products, first by category, and then by unit price, from highest to lowest. 
            //var result = ProductList.OrderBy(product => product.Category)
            //                    .ThenByDescending(product => product.UnitPrice);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 5. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(word => word.Length)
            //                    .ThenByDescending(word => word, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 6. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in  the original array
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.Where(word => word.Length >= 2 && word[1] == 'i')
            //                    .Reverse();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion 
            #endregion
        }
    }
}
