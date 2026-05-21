using System;
using System.Data.SQLite;

namespace TODOLISTSQl
{
    public class DatabaseHelper
    {
        string connectionString =
                    @"Data Source=" + System.IO.Path.Combine(Environment.CurrentDirectory, "tolist.db") + ";Version=3;";

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}