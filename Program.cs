using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DataBaseFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
           using NorthwindContext context = new NorthwindContext();

            #region Running raw SQL queries
            #region Select statements
            // var Result = db.Products.FromSqlRaw("Select* from Products where ProductID=1");
            //int ProductId = 1;
            //var Result = db.Products.FromSqlInterpolated($"Select* from Products where ProductID= {ProductId}");
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item.ProductName);
            //}

            #endregion
            #region Update Statement
            //var Result = context.Database.ExecuteSqlRaw("update Products  set ProductName = 'laptop' where ProductID = 1");
            //int ProductId = 1;
            //Result = context.Database.ExecuteSqlInterpolated($"update Products  set ProductName = 'laptop' where ProductID = {ProductId}");
            #endregion
            #endregion

        }
    }
}
