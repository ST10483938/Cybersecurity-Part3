using MySql.Data.MySqlClient;

namespace CybersecurityChatbot
{
    public class DatabaseHelper
    {
        private const string ConnStr =
            "Server=localhost;Database=CyberbotDB;Uid=root;Pwd=;";

        //  Tasks 

        public void AddTask(string title, string description, string reminder)
        {
            using var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand(
                "INSERT INTO Tasks (Title, Description, Reminder) " +
                "VALUES (@t, @d, @r)", conn);
            cmd.Parameters.AddWithValue("@t", title);
            cmd.Parameters.AddWithValue("@d", description);
            cmd.Parameters.AddWithValue("@r", reminder);
            cmd.ExecuteNonQuery();
        }

        public List<(int Id, string Title, string Description,
                     string Reminder, bool Done)> GetTasks()
        {
            var list = new List<(int, string, string, string, bool)>();
            using var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand(
                "SELECT Id, Title, Description, Reminder, IsCompleted " +
                "FROM Tasks ORDER BY Id DESC", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add((reader.GetInt32(0), reader.GetString(1),
                          reader.GetString(2), reader.GetString(3),
                          reader.GetBoolean(4)));
            return list;
        }

        public void MarkComplete(int id)
        {
            using var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand(
                "UPDATE Tasks SET IsCompleted=TRUE WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteTask(int id)
        {
            using var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand(
                "DELETE FROM Tasks WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        //Activity Log 

        public void LogAction(string action)
        {
            using var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand(
                "INSERT INTO ActivityLog (Action) VALUES (@a)", conn);
            cmd.Parameters.AddWithValue("@a", action);
            cmd.ExecuteNonQuery();
        }

        public List<string> GetRecentLog(int count = 10)
        {
            var list = new List<string>();
            using var conn = new MySqlConnection(ConnStr);
            conn.Open();
            var cmd = new MySqlCommand(
                "SELECT Action, LoggedAt FROM ActivityLog " +
                "ORDER BY Id DESC LIMIT {count}", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add("[{reader.GetDateTime(1):HH:mm}] {reader.GetString(0)}");
            return list;
        }
    }
}
