using static Assignment_Session01_LINQ.ListGenerator;
namespace Assignment_Session01_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Restriction Operators

            #region 1. Find all products that are out of stock.
            //Query Syntax
            var Result = from p in ProductsList
                         where p.UnitsInStock == 0
                         select p;
            //Fluecy Syntax
            Result = ProductsList.Where(p => p.UnitsInStock == 0);

            foreach (var item in Result)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");
            #endregion

            #region 2. Find all products that are in stock and cost more than 3.00 per unit.
            //Query Syntax  
            var Result02 = from p in ProductsList
                          where p.UnitsInStock > 0 && p.UnitPrice > 3.00M
                          select p;
            //Fluecy Syntax
            Result02 = ProductsList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M);
            
            foreach (var item in Result02)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");
            #endregion

            #region 3. Returns digits whose name is shorter than their value.
            String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //Query Syntax
            var Result03 = from d in Arr
                           where d.Length < Array.IndexOf(Arr, d)
                           select d;

            //Fluecy Syntax
            Result03 = Arr.Where(d => d.Length < Array.IndexOf(Arr, d));
            
            foreach (var item in Result03)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");
            #endregion

            #endregion

            #region LINQ - Element Operators

            #region 1. Get first Product out of Stock 

            var Result04 = ProductsList.First(p => p.UnitsInStock == 0);
            Console.WriteLine(Result04);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

            var Result05 = ProductsList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(Result05);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 3. Retrieve the second number greater than 5 
            int[] Arr01 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var Result06 = Arr01.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine(Result06);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            #region 1. Uses Count to get the number of odd numbers in the array
            // use Arr01

            var Result07 = Arr01.Count(n => n % 2 != 0);
            Console.WriteLine(Result07);
            Console.WriteLine( "--------------------------------------------------");

            #endregion

            #region 2. Return a list of customers and how many orders each has.
            // Query Syntax
            var Result08 = from c in CustomersList
                           from o in c.Orders
                           select new
                           {
                               c.CustomerID,
                               c.CustomerName,
                               OrdersCount = c.Orders.Length
                           };

            //Fluency Syntax
            Result08 = CustomersList.Select(c => new
            {
                c.CustomerID,
                c.CustomerName,
                OrdersCount = c.Orders.Length
            });
            foreach (var item in Result08)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");
            
            #endregion

            #region 3. Return a list of categories and how many products each has

            var Result09 = from p in ProductsList
                           group p by p.Category into g
                           select new
                           {
                               Category = g.Key,
                               ProductsCount = g.Count()
                           };
            foreach (var item in Result09)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 4. Get the total of the numbers in an array.
            // use Arr01

            Console.WriteLine($"the total of the numbers in an array : {Arr01.Sum()}");
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            string[] DictionaryEnglish = System.IO.File.ReadAllLines("dictionary_english.txt");

            var Result10 = DictionaryEnglish.Sum(w => w.Length);
            Console.WriteLine(Result10);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            var Result11 = DictionaryEnglish.Min(w => w.Length);
            Console.WriteLine(Result11);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            var Result12 = DictionaryEnglish.Max(w => w.Length);
            Console.WriteLine(Result12);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            var Result13 = DictionaryEnglish.Average(w => w.Length);
            Console.WriteLine(Result13);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #endregion

            #region LINQ - Ordering Operators

            #region 1. Sort a list of products by name

            //Query Syntax
            var Result14 = from p in ProductsList
                           orderby p.ProductName
                           select p;

            //Fluency Syntax
            Result14 = ProductsList.OrderBy(p => p.ProductName);

            foreach (var item in Result14)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");
            

            #endregion

            #region 2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            String[] Arr02 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //Query Syntax
            var Result15 = from w in Arr02
                           orderby w.ToLower()
                           select w;
            //Fluency Syntax
            Result15 = Arr02.OrderBy(w => w.ToLower());
            foreach (var item in Result15)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");
            #endregion

            #region 3. Sort a list of products by units in stock from highest to lowest.

            //Query Syntax
            var Result16 = from p in ProductsList
                           orderby p.UnitsInStock descending
                           select p;
            //Fluency Syntax
            Result16 = ProductsList.OrderByDescending(p => p.UnitsInStock);
            
            foreach (var item in Result16)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            // use Arr
            var Result17 = Arr.OrderBy(w => w.Length).ThenBy(w => w);
            
            foreach (var item in Result17)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");
            #endregion

            #region 5. Sort first by-word length and then by a case-insensitive sort of the words in an array.
            // use Arr02
            var Result18 = Arr02.OrderBy(w => w.Length).ThenBy(w => w.ToLower());
            
            foreach (var item in Result18)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 6. Sort a list of products, first by category, and then by unit price, from highest to lowest.

            var Result19 = ProductsList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            
            foreach (var item in Result19)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            // use Arr02
            var Result20 = Arr02.OrderBy(w => w.Length).ThenByDescending(w => w.ToLower());
            
            foreach (var item in Result20)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            // use Arr

            var Result21 = Arr.Where(w => w.Length > 1 && w[1] == 'i').Reverse();
            
            foreach (var item in Result21)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #endregion

            #region LINQ – Transformation Operators

            #region 1. Return a sequence of just the names of a list of products.

            var Result22 = ProductsList.Select(p => p.ProductName);
            
            foreach (var item in Result22)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            var Result23 = words.Select(w => new
            {
                Upper = w.ToUpper(),
                Lower = w.ToLower()
            });
            
            foreach (var item in Result23)
                Console.WriteLine(item);
            
            Console.WriteLine("--------------------------------------------------");
            #endregion

            #region 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.

            var Result24 = ProductsList.Select(p => new
            {
                p.ProductID,
                p.ProductName,
                Price = p.UnitPrice
            });
            
            foreach (var item in Result24)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 4. Determine if the value of int in an array matches their position in the array.
            // use Arr01

            var Result25 = Arr01.Select((n, index) => new
            {
                Number = n,
                IsMatchPosition = n == index
            });

            foreach (var item in Result25)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var Result26 = from a in numbersA
                           from b in numbersB
                           where a < b
                           select new
                           {
                               A = a,
                               B = b
                           };

            foreach (var item in Result26)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 6. Select all orders where the order total is less than 500.00.

            var Result27 = from c in CustomersList
                           from o in c.Orders
                           where o.Total < 500.00M
                           select new
                           {
                               c.CustomerID,
                               c.CustomerName,
                               o.OrderID,
                               o.Total
                           };
            foreach (var item in Result27)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #region 7. Select all orders where the order was made in 1998 or later.

            var Result28 = from c in CustomersList
                           from o in c.Orders
                           where o.OrderDate.Year >= 1998
                           select new
                           {
                               c.CustomerID,
                               c.CustomerName,
                               o.OrderID,
                               o.OrderDate
                           };

            foreach (var item in Result28)
                Console.WriteLine(item);
            Console.WriteLine("--------------------------------------------------");

            #endregion

            #endregion
        }
    }
}
