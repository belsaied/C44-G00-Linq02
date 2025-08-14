using System.Collections;
using System.Runtime.Intrinsics.Arm;
using System.Threading;
using static C44_G00_Linq02.ListGenerator;
namespace C44_G00_Linq02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Element Operators
            #region 1. Get first Product out of Stock
            //var firstOutOfStock = ProductsList.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine(firstOutOfStock?.ToString() ?? "No products out of stock");
            #endregion
            #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var expensiveProduct = ProductsList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(expensiveProduct?.ToString() ?? "No product found with price > 1000");
            #endregion
            #region 3. Retrieve the second number greater than 5 
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var numbersGreaterThan5 = arr.Where(n => n > 5).ToArray();    // An array of all numbers that are greater than 5
            //var secondGreaterThan5 = numbersGreaterThan5.Length > 1 ? numbersGreaterThan5[1] : 0;
            //// if there is more than just 1 number is greater than 5 in this array return the second number of them index [1].
            //Console.WriteLine($"Second number > 5 : {secondGreaterThan5}");
            #endregion
            #endregion

            #region Aggregate Operators
            #region 1. Uses Count to get the number of odd numbers in the array
            //var oddCount = arr.Count(n => n % 2 == 1);
            //Console.WriteLine($"Count of odd numbers: {oddCount}");
            #endregion
            #region 2. Return a list of customers and how many orders each has.
            //var customersOrderCount = CustomersList.Select(c => new { CustomerName = c.CustomerName, OrderCount = c.Orders?.Length ?? 0 });

            //foreach (var customer in customersOrderCount)
            //{
            //    Console.WriteLine($"{customer.CustomerName}: {customer.OrderCount} orders");
            //}
            #endregion
            #region 3. Return a list of categories and how many products each has
            //var categoriesProductCount = ProductsList.GroupBy(p => p.Category).Select(g => new { Category = g.Key, ProductCount = g.Count() }).ToList();


            //foreach (var category in categoriesProductCount)
            //{
            //    Console.WriteLine($"{category.Category}: {category.ProductCount} products");
            //}

            #endregion
            #region 4. Get the total of the numbers in an array.
            //var total = arr.Sum();
            //Console.WriteLine($"Total: {total}");
            #endregion
            #region 5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
             string[] words = File.ReadAllLines("dictionary_english.txt");
            //int totalChars = words.Sum(w => w.Length);
            //Console.WriteLine($"Total characters in all words: {totalChars}");
            #endregion
            #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var shortestLength = words.Min(w => w.Length);
            //Console.WriteLine($"Shortest word length: {shortestLength}");

            #endregion
            #region 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var longestLength = words.Max(w => w.Length);
            //Console.WriteLine($"Longest word length: {longestLength}");
            #endregion
            #region 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var averageLength = words.Average(w => w.Length);
            //Console.WriteLine($"Avg length of the words : {averageLength}");
            #endregion
            #endregion

            #region  Ordering Operators
            #region 1. Sort a list of products by name
            //var productsByName = ProductsList.OrderBy(p => p.ProductName);
            //foreach (var product in productsByName)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.Category}");
            //}
            #endregion
            #region 2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortedWords = Arr.OrderBy(w => w, new CaseInsensitiveComparer()).ToList();
            //sortedWords.ForEach(X => Console.WriteLine(X));
            #endregion
            #region 3. Sort a list of products by units in stock from highest to lowest.
            //var productsByStock = ProductsList.OrderByDescending(p => p.UnitsInStock);
            //foreach (var product in productsByStock)
            //{
            //    Console.WriteLine($"{product.ProductName}: {product.UnitsInStock} units");
            //}
            #endregion
            #region 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var sortedDigits = Arr.OrderBy(d => d.Length).ThenBy(d => d);
            //foreach (var digit in sortedDigits)
            //{
            //    Console.WriteLine(digit);
            //}

            #endregion
            #region 5. Sort first by-word length and then by a case-insensitive sort of the words in an array.
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortedWordsByLength = Arr.OrderBy(w => w.Length).ThenBy(w => w, new CaseInsensitiveComparer());
            //foreach (var word in sortedWordsByLength)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion
            #region 6. Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //var productsByCategoryPrice = ProductsList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var product in productsByCategoryPrice)
            //{
            //    Console.WriteLine($"{product.Category} - {product.ProductName}: ${product.UnitPrice}");
            //}
            #endregion
            #region 7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortedWordsDesc = Arr.OrderBy(w => w.Length).ThenByDescending(w => w,new CaseInsensitiveComparer()).ToList();
            //sortedWordsDesc.ForEach(x => Console.WriteLine(x));
            #endregion
            #region 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var digitsWithI = Arr.Where(d => d.Length > 1 && d[1] == 'i').Reverse().ToList();
            //digitsWithI.ForEach(x => Console.WriteLine(x));
            #endregion
            #endregion

            #region Transformation Operators
            #region 1. Return a sequence of just the names of a list of products.

            //var productNames = ProductsList.Select(p => p.ProductName);
            //foreach(var product in productNames)
            //{
            //    Console.WriteLine(product);
            //}
            #endregion
            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            //String[] words_Arr = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var caseVersions = words_Arr.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            //foreach (var version in caseVersions)
            //{
            //    Console.WriteLine($"-Upper: {version.Upper}\n -Lower: {version.Lower}");
            //}
            #endregion
            #region 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            //var productInfo = ProductsList.Select(p => new
            //{
            //    p.ProductName,
            //    p.Category,
            //    Price = p.UnitPrice,
            //    p.UnitsInStock
            //});
            //foreach (var info in productInfo)
            //{
            //    Console.WriteLine($"{info.ProductName} - {info.Category} - **Price: ${info.Price} - Stock: {info.UnitsInStock}");
            //}
            #endregion
            #region 4. Determine if the value of int in an array matches their position in the array.

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var matchingPositions = arr.Select((value, index) => new { Value = value, Index = index, InPlace = value == index });
            //foreach (var match in matchingPositions)
            //{
            //    Console.WriteLine($"Value: {match.Value}, Index: {match.Index}, Matches: {match.InPlace}");
            //}
            #endregion
            #region 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            //        int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //        int[] numbersB = { 1, 3, 5, 7, 8 };
            //        var pairs = numbersA.SelectMany(a => numbersB, (a, b) => new { A = a, B = b }).Where(pair => pair.A < pair.B).ToList();
            //pairs.ForEach(pair => Console.WriteLine($"{pair.A} is less than {pair.B}"));
            #endregion
            #region 6. Select all orders where the order total is less than 500.00.
            //var smallOrders = CustomersList.SelectMany(c => c.Orders ?? new Order[0]).Where(o => o.Total < 500.00m);
            //foreach (var order in smallOrders)
            //{
            //    Console.WriteLine($"Order {order.OrderID}: ${order.Total} on {order.OrderDate.ToShortDateString()}");
            //}
            #endregion
            #region 7. Select all orders where the order was made in 1998 or later.
            //var recentOrders = CustomersList.SelectMany(c => c.Orders ?? new Order[0]).Where(o => o.OrderDate.Year >= 1998);
            //foreach (var order in recentOrders)
            //{
            //    Console.WriteLine($"Order {order.OrderID}: ${order.Total} on {order.OrderDate.ToShortDateString()}");
            //}
            #endregion
            #endregion

            #region Task_Of_The_Lecture
            List<string> names = new List<string> { "Ahmed", "Ali", "Mona", "Sara", "Omar", "Samir", "Salma", "Mostafa" };
            List<int> numbers = new List<int> { 10, 3, 7, 15, 22, 5, 8, 30 };
            #region Filteration :
            //// names starts with S
            //var namesStartingWithS = names.Where(n => n.StartsWith("S")).ToList();
            //namesStartingWithS.ForEach(n => Console.WriteLine(n));
            //Console.WriteLine(new string('-',50));

            //// numbers bigger than 10.
            //var numbersGreaterThan10 = numbers.Where(n => n > 10).ToList();
            //numbersGreaterThan10.ForEach(n => Console.WriteLine(n));
            //Console.WriteLine(new string('-', 50));
            #endregion

            #region Element.
            //// first name in the list.
            //var firstName = names.First();
            //Console.WriteLine($"First name: {firstName}");
            //Console.WriteLine(new string('-', 50));

            //// last num in the list of numbers.
            //var lastNumber = numbers.Last();
            //Console.WriteLine($"Last number: {lastNumber}");
            //Console.WriteLine(new string('-', 50));

            //// first number bigger than 20 (if not exist ) -> 0
            //var firstGreaterThan20 = numbers.FirstOrDefault(n => n > 20);
            //Console.WriteLine($"First number > 20: {firstGreaterThan20}");
            #endregion

            #region Casting.
            ArrayList mixedNumbers = new ArrayList() { 1, 2.5, 3, 4.75, 5 };
            //// Cast all elements to double using OfType<T>()
            /// i don't use Cast<T>() because if he find element he can't cast directly it will throw excepion.
            var doubles = mixedNumbers.OfType<double>().ToList();
            doubles.ForEach(d => Console.WriteLine(d));
            Console.WriteLine(new string('-', 50));

            #endregion

            #region Generation
            // Generate sequence from the first 5 even numbers using Enumerable.Range
            //var evenNumbers = Enumerable.Range(1, 5).Select(x => x * 2).ToList();                    
            //evenNumbers.ForEach(n => Console.WriteLine(n));
            //Console.WriteLine(new string('-', 50));

            #endregion

            #region Ordering
            //// Sort names in ascending order
            //var sortedNamesAscending = names.OrderBy(n => n).ToList();
            //sortedNamesAscending.ForEach(n => Console.WriteLine(n));
            //Console.WriteLine(new string('-', 50));

            //// Sort numbers in descending order
            //var sortedNumbersDescending = numbers.OrderByDescending(n => n).ToList();
            //sortedNumbersDescending.ForEach(n => Console.WriteLine(n));
            //Console.WriteLine(new string('-', 50));
            #endregion
            #endregion
        }
    }
}
