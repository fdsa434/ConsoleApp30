using static ConsoleApp30.data.ListGenerators;
namespace ConsoleApp30
{
    internal class Program
    {
        public static void swap<T>(ref T num1, ref T num2)
        {
            T temp = num1;
            num1 = num2;
            num2 = temp;
        }
        static void Main(string[] args)
        {
            //1
            //int c = 4;
            //int x = 5;
            //swap<int>(ref c, ref x);
            //string a = "mo";
            //string b = "ah";
            //swap<string>(ref a, ref b);
            //2
            //var res = ProductList.GroupBy(p => p.Category).Select(g => new {
            //    cat = g.Select(p => p.Category),
            //    orderprice = g.Average(p => p.UnitPrice)
            //});
            //foreach (var item in res)
            //{
            //    Console.WriteLine( item);
            //}
            //3
            //var res = ProductList.Where(p => p.Category == "seafood").OrderByDescending(p => p.UnitPrice).Take(5);


            //foreach (var item in res)
            //{
            //    Console.WriteLine( item);
            //}

            //4
            // var res2 = ProductList.Where(p => p.UnitsInStock == 0).OrderBy(p => p.ProductName);
            //foreach (var item in res2)
            //{
            //    Console.WriteLine( item);
            //}
            //5
            //  var res = CustomerList.Where(p => p.Orders.Count() > 10).Select(p => p.CustomerName);

            //foreach (var item in res)
            //{
            //    Console.WriteLine( item);
            //}
            //6
            // var res = ProductList.Where(p => p.Category == "condiments");

            //foreach (var item in res)
            //{
            //    Console.WriteLine( item);
            //}
            // 8
            //var res = ProductList.Where(p => p.ProductName[0] == 'c');

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //9
            //var res = CustomerList.Where(p => p.Orders.Any(o => o.Total > 300));

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}



        }
    }
}
