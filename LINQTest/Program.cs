using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQTest
{
    class Program
    {
        static void Main(string[] args)
        {
            NorthClassesDataContext context = new NorthClassesDataContext();

            //var products = from p in context.Products
            //               where p.UnitPrice>50
            //               select p;

            //var products2 = context
            //    .Products
            //    .Where(p => p.UnitPrice > 50);

            //foreach (var p in products)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            //}


            var avg = context.Products.Average(p => p.UnitPrice);

            // Console.WriteLine($"Avg {avg}");
            //var products = from p in context.Products
            //               where p.UnitPrice > avg
            //               select p;


            //var products = from p in context.Products
            //               where p.UnitPrice > avg
            //               select new { Name=p.ProductName,Price=p.UnitPrice};

            //var products = from p in context.Products
            //               where p.UnitPrice > avg
            //               select new ProductModel { Name = p.ProductName, Price = p.UnitPrice };


            //var employees = from e in context.Employees
            //                where e.FirstName.Contains("a")
            //                orderby e.FirstName ascending
            //                select e;

            //foreach (var e in employees)
            //{
            //    Console.WriteLine($"{e.FirstName} {e.LastName}");
            //}
            ////1  2
            ////1  3
            ////2  4
            ////2  5
            ///

            ////1 Samsung
            ////1 Apple

            ////2 Xiomi
            ////2 Book
            ////2 Laptop


            ////    1   2
            ////    2   3

            //var result = from o in context.Orders
            //             group o by o.CustomerID into mygroup
            //             where mygroup.Count() > 10
            //             select new { CustomerId=mygroup.Key, ContactName = mygroup.First().Customer.ContactName,TotalCount=mygroup.Count()};

            //foreach (var r in result)
            //{
            //    Console.WriteLine($"{r.CustomerId} {r.ContactName} {r.TotalCount}");
            //}



            //var result = from c in context.Customers
            //             join o in context.Orders on c.CustomerID equals o.CustomerID
            //             join s in context.Shippers on o.ShipVia equals s.ShipperID
            //             join od in context.Order_Details on o.OrderID equals od.OrderID
            //             select new { c.ContactName, s.CompanyName, s.Phone, od.Quantity };

            //foreach (var r in result)
            //{
            //    Console.WriteLine($"{r.ContactName} {r.CompanyName} {r.Phone} {r.Quantity}");
            //}


            //var regions = from r in context.Regions
            //              select r;

            //foreach (var r in regions)
            //{
            //    Console.WriteLine($"{r.RegionID} - {r.RegionDescription}");
            //}

            //var region = new Region
            //{
            //     RegionID=3212,
            //      RegionDescription="Sumqayit"
            //};

            //context.Regions.InsertOnSubmit(region);
            //context.SubmitChanges();

            //var regions = from r in context.Regions
            //              where r.RegionID==3212
            //              select r;

            //foreach (var r in regions)
            //{
            //    Console.WriteLine($"{r.RegionID} - {r.RegionDescription}");
            //}

            //var region = context.Regions.FirstOrDefault(r => r.RegionID == 3212);
            //if (region != null)
            //{
            //    region.RegionDescription = "Gence";
            //    context.SubmitChanges();
            //}

            //var region = context.Regions.FirstOrDefault(r => r.RegionID == 3212);
            //if (region != null)
            //{
            //    context.Regions.DeleteOnSubmit(region);
            //    context.SubmitChanges();
            //}


            //var regions = from r in context.Regions
            //              where r.RegionID == 3212
            //              select r;

            //foreach (var r in regions)
            //{
            //    Console.WriteLine($"{r.RegionID} - {r.RegionDescription}");
            //}


            var result = context.Alphabetical_list_of_products;

        }
    }


    class ProductModel
    {
        public string Name { get; set; }
        public decimal? Price { get; set; }
    }

}
