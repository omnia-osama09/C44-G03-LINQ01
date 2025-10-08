using System.Runtime.Intrinsics.Arm;
using System.Threading;
using static Assigment01.Data.ListGenerator;
namespace Assigment01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 LINQ - Restriction Operators
            //var Result = ProductList?.Where(p => p.UnitsInStock == 0);
            //Result = ProductList?.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            //string[] numbers = ["zero", "one", "two", "three", "four", 
            //    "five", "six", "seven", "eight", "nine"];
            //var Result = numbers.Select((W, I) => new { W, I }).Where(x => x.W.Length < x.I).Select(x => x.W);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region Part02 LINQ - Ordering Operators
            #region Q1
            //var Result = ProductList?.OrderBy(p => p.ProductName);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region Q2
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var Result = Arr.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region Q3
            //var Result = ProductList?.OrderByDescending(p => p.UnitsInStock); 
            #endregion
            #region Q4
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var Result = Arr.OrderBy(w => w.Length).ThenBy(w => w);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q5
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var Result = Arr.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            #endregion
            #region Q6
            //var Result = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q7
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var Result = Arr.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);

            //}
            #endregion
            #region Q8
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var Result = Arr.Where(w => w.Length > 1 && w[1] == 'i');
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #endregion

            #region Part03 LINQ – Transformation Operators
            #region Q1
            //var Result = ProductList.Select(p => new { ProductName = p.ProductName });
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q2
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var Result = words.Select(w => new
            //{
            //    Upper = w.ToUpper(),
            //    Lower = w.ToLower()
            //});
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q3
            //var Result = ProductList.Select(p => new
            //{
            //    p.ProductID,
            //    p.ProductName,
            //    Price = p.UnitPrice
            //});
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region Q4
            //int[] Numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var Result = Numbers.Select((value, index) => new { 
            //    Number = value,
            //    Index = value == index
            //});
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q5
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var Result = numbersA.SelectMany(a => numbersB, (a, b) => new
            //{
            //    A =a,
            //    B = b
            //}).Where(o => o.A < o.B);
            //Console.WriteLine("Pairs Where a < b");
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"{item.A} is less than {item.B}");
            //}
            #endregion
            #region Q6
            //var Result = CustomerList?.SelectMany(c => c.Orders).Where(o => o.Total < 500.00M);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region 7
            //var Result = CustomerList.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >= 1998);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion

        }
    }
}
