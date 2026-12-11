using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using System.Transactions;

namespace Sample
{
    internal class Program
    {
        static async Task  Main(string[] args)
        {

             string cs = Environment.GetEnvironmentVariable("DbConnection")!;  

    //        using var conn = new SqlConnection(cs);
    //        #region Basic ConnectionString
    //        //conn.Open();
    //        //Console.WriteLine($"State: {conn.State}");
    //        //Console.WriteLine($"Database: {conn.Database}");

    //        //using var cmd = new SqlCommand("SELECT COUNT(*) FROM Products", conn);
    //        //int count = (int)cmd.ExecuteScalar()!;
    //        //Console.WriteLine($"Products: {count}");

    //        //var parts = new SqlConnectionStringBuilder(cs);
    //        //Console.WriteLine($"Encrypt: {parts.Encrypt}");
    //        #endregion
    //        #region multipleResults
    //        using var cmd1 = new SqlCommand(
    //"SELECT COUNT(*) FROM Products;" +
    //"SELECT Id,CategoryName from Categories;" +
    //"SELECT SUM(TotalPrice) FROM Orders;", conn);
    //        using var reader = cmd1.ExecuteReader();

    //        reader.Read();
    //        Console.WriteLine($"Products: {reader.GetInt32(0)}");

    //        reader.NextResult();
    //        while (reader.Read())
    //            Console.WriteLine($"{reader.GetInt32(0)} ({reader.GetString(1)})");

    //        reader.NextResult();                                    // result 3
    //        reader.Read();
    //        Console.WriteLine($"Order total: {reader.GetDecimal(0)}");
            #endregion
            #region executing Asyncfunction
            //string cs = Environment.GetEnvironmentVariable("DbConnection")!;
            //await using var conn = new SqlConnection(cs);
            //await conn.OpenAsync();

            //await using var cmd = new SqlCommand("SELECT ProductName, Price FROM Products " +
            //    "WHERE Price > @min ORDER BY Price", conn);
            //cmd.Parameters.Add("@min", SqlDbType.Decimal).Value = 100m;

            //await using (var reader = await cmd.ExecuteReaderAsync())
            //{
            //    while (await reader.ReadAsync())
            //        Console.WriteLine($"{reader.GetString(0)}: {reader.GetDecimal(1)}");
            //}
            #endregion
            #region Transaction

            conn.Open();
            using var tx = conn.BeginTransaction(IsolationLevel.ReadCommitted);
            try
            {
                using var stock = new SqlCommand(
                    "UPDATE Products SET Price= Price - 5 WHERE ProductId = 3", conn, tx);
                stock.ExecuteNonQuery();

                using var order = new SqlCommand(
                    """
                     Insert Into Orders(UserId,OrderDate,TotalPrice,ShippingStatus) values(500,GetDate(),3995,'shipped')

                    """, conn, tx);

                order.Parameters.Add("@c", SqlDbType.Int).Value = 10;
                order.ExecuteNonQuery();
                tx.Commit();                                          // both saved
                Console.WriteLine("Committed: stock and order saved");
            }
            catch (SqlException ex)
            {
                tx.Rollback();                                        // neither saved
                Console.WriteLine($"Rolled back: {ex.Message}");
            }

            #endregion
            #region Bulk copy
            //int maxId = 0;
            //using (var conn = new SqlConnection(cs))
            //{
            //    await conn.OpenAsync();
            //    using var cmd = new SqlCommand(
            //        "SELECT ISNULL(MAX(CAST(ProductId AS INT)), 0) FROM dbo.Products",
            //        conn);
            //    maxId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            //}

            //var table = new DataTable();
            //table.Columns.Add("ProductId", typeof(int));
            //table.Columns.Add("ProductName", typeof(string));
            //table.Columns.Add("CategoryId", typeof(int));
            //table.Columns.Add("Price", typeof(decimal));

            //for (int i = 1; i <= 10_000; i++)
            //    table.Rows.Add(maxId + i, $"Bulk {i}", 1, 10m + i % 50);

            //using var bulk = new SqlBulkCopy(cs)
            //{
            //    DestinationTableName = "Products",
            //    BatchSize = 1000
            //};
            //foreach (DataColumn c in table.Columns)
            //    bulk.ColumnMappings.Add(c.ColumnName, c.ColumnName);

            //var sw = Stopwatch.StartNew();
            //await bulk.WriteToServerAsync(table);
            //Console.WriteLine($"Inserted 10,000 rows in {sw.ElapsedMilliseconds} ms");

            #endregion
            #region SQLBulkCopy
            //int maxId1 = 0;
            //using (var conn = new SqlConnection(cs))
            //{
            //    await conn.OpenAsync();
            //    using var cmd = new SqlCommand(
            //        "SELECT ISNULL(MAX(CAST(ProductId AS INT)), 0) FROM dbo.Products",
            //        conn);
            //    maxId1 = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            //}

            //var table1 = new DataTable();
            //table1.Columns.Add("ProductId", typeof(int));
            //table1.Columns.Add("ProductName", typeof(string));
            //table1.Columns.Add("CategoryId", typeof(int));
            //table1.Columns.Add("Price", typeof(decimal));

            //for (int i = 1; i <= 10_000; i++)
            //    table1.Rows.Add(maxId1 + i, $"Bulk 2-{i}", 1, 10m + i % 50);

            //using var bulk1 = new SqlBulkCopy(cs)
            //{
            //    DestinationTableName = "Products",
            //    BatchSize = 5000
            //};

            //foreach (DataColumn c in table1.Columns)
            //    bulk1.ColumnMappings.Add(c.ColumnName, c.ColumnName);

            //Console.WriteLine($"Starting from maxId: {maxId1}");
            //var sw1 = Stopwatch.StartNew();
            //await bulk1.WriteToServerAsync(table1);
            //Console.WriteLine($"Inserted 10,000 rows in {sw1.ElapsedMilliseconds} ms");

            //#endregion
            //#region Pagination and Offset
            //string cs = Environment.GetEnvironmentVariable("SHOPDB")!;
            //using var conn = new SqlConnection(cs);
            //conn.Open();
            //for (int page = 1; page <= 3; page++)
            //    Console.WriteLine($"Page {page}: {GetPage(conn, page, 2)}");

            //static string GetPage(SqlConnection conn, int page, int size)
            //{
            //    using var cmd = new SqlCommand(
            //        "SELECT Name FROM Products ORDER BY Id " +
            //        "OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY", conn);
            //    cmd.Parameters.Add("@skip", SqlDbType.Int).Value = (page - 1) * size;
            //    cmd.Parameters.Add("@take", SqlDbType.Int).Value = size;

            //    var names = new List<string>();
            //    using var reader = cmd.ExecuteReader();
            //    while (reader.Read()) names.Add(reader.GetString(0));
            //    return string.Join(", ", names);
            #endregion

            #region Offset pagination
            string cs = Environment.GetEnvironmentVariable("DbConnection")!;
            using var conn = new SqlConnection(cs);
            conn.Open();
            for (int page = 1; page <= 3; page++)
                Console.WriteLine($"Page {page}: {GetPage(conn, page, 2)}");

            static string GetPage(SqlConnection conn, int page, int size)
            {
                using var cmd = new SqlCommand(
                    "SELECT ProductName FROM Products ORDER BY ProductId " +
                    "OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY", conn);
                cmd.Parameters.Add("@skip", SqlDbType.Int).Value = (page - 1) * size;
                cmd.Parameters.Add("@take", SqlDbType.Int).Value = size;

                var names = new List<string>();
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) names.Add(reader.GetString(0));
                return string.Join(", ", names);
            }

            #endregion

        }


    }
}

