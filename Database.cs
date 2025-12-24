using System.Data.SQLite;
using System.IO;

namespace lina_ans_najiya_app
{
    internal static class Database
    {
        private const string DbFile = "tickets.db";
        private static readonly string ConnectionString =
            $"Data Source={DbFile};Version=3;";

        public static SQLiteConnection GetConnection()
        {
            if (!File.Exists(DbFile))
            {
                SQLiteConnection.CreateFile(DbFile);
            }

            return new SQLiteConnection(ConnectionString);
        }

        public static void Initialize()
        {
            using var con = GetConnection();
            con.Open();

            string usersTable = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT UNIQUE NOT NULL,
                    Password TEXT NOT NULL,
                    Email TEXT
                );";

            string ticketsTable = @"
                CREATE TABLE IF NOT EXISTS Tickets (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT,
                    Age INTEGER,
                    Email TEXT,
                    Event TEXT,
                    TicketType TEXT
                );";

            using var cmd1 = new SQLiteCommand(usersTable, con);
            cmd1.ExecuteNonQuery();

            using var cmd2 = new SQLiteCommand(ticketsTable, con);
            cmd2.ExecuteNonQuery();
        }
    }
}
