using MySqlConnector;

namespace QuickNote.DAL;

public static class DataProvider
{
    private const string ConnectionString =
    "Server=localhost;" +
    "Database=quicknote_db;" +
    "Uid=root;" +
    "Pwd=;" +
    "SslMode=None;";

    public static MySqlConnection GetConnection()
    {
        return new MySqlConnection(ConnectionString);
    }
}