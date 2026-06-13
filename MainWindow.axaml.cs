using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;

namespace PlsWork2;

public partial class MainWindow : Window
{
   
    private const string ConnStr = "Data Source=records.db;Cache=Shared;";

    public MainWindow()
    {
        InitializeComponent();

        EnsureDatabase();
        RefreshRecordList();

        using var conn = new SqliteConnection(ConnStr);
        conn.Open();

        using var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM records;", conn);

        var count = Convert.ToInt32(checkCmd.ExecuteScalar());

        NumberOfRecords.Text = count.ToString();
    }
    
    private void DeleteRecord(object sender, RoutedEventArgs e)
    {
        if (RecordSelector.SelectedItem == null)
            return;

        string selected = RecordSelector.SelectedItem.ToString()!;

        int separatorIndex = selected.IndexOf('-');

        if (separatorIndex == -1)
            return;

        string idText = selected.Substring(0, separatorIndex).Trim();

        if (!int.TryParse(idText, out int id))
            return;

        using var conn = new SqliteConnection(ConnStr);
        conn.Open();

        using var cmd = new SqliteCommand(
            "DELETE FROM records WHERE id = @id;",
            conn);

        cmd.Parameters.AddWithValue("@id", id);

        cmd.ExecuteNonQuery();

        RefreshRecordList();

        using var countCmd = new SqliteCommand(
            "SELECT COUNT(*) FROM records;",
            conn);

        var count = Convert.ToInt32(countCmd.ExecuteScalar());

        NumberOfRecords.Text = count.ToString();
    }
    private void RefreshRecordList()
    {
        RecordSelector.Items.Clear();

        using var conn = new SqliteConnection(ConnStr);
        conn.Open();

        const string sql = """
                           SELECT id, field2
                           FROM records
                           ORDER BY id;
                           """;

        using var cmd = new SqliteCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            var id = reader["id"].ToString();
            var name = reader["field2"].ToString();

            RecordSelector.Items.Add($"{id} - {name}");
        }
    }
    private void SendQuery(object sender, RoutedEventArgs e)
    {
        using var conn = new SqliteConnection(ConnStr);
        conn.Open();

        const string insertSql = """

                                 INSERT INTO records
                                 (field1, field2, field3, field4, field5, field6, field7, field8, field9, field10, field11, field12, field13, field14, field15)
                                 VALUES
                                 (@field1, @field2, @field3, @field4, @field5, @field6, @field7, @field8, @field9, @field10, @field11, @field12, @field13, @field14, @field15);
                                 """;

        using (var insertCmd = new SqliteCommand(insertSql, conn))
        {
            insertCmd.Parameters.AddWithValue("@field1", Field1.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field2", Field2.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field3", Field3.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field4", Field4.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field5", Field5.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field6", Field6.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field7", Field7.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field8", Field8.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field9", Field9.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field10", Field10.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field11", Field11.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field12", Field12.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field13", Field13.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field14", Field14.Text ?? "");
            insertCmd.Parameters.AddWithValue("@field15", Field15.Text ?? "");
            insertCmd.ExecuteNonQuery();
        }

        RefreshRecordList();

        using var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM records;", conn);

        var count = Convert.ToInt32(checkCmd.ExecuteScalar());

        NumberOfRecords.Text = count.ToString();
    }

    private void LoadQuery(object sender, RoutedEventArgs e)
    {
        if (RecordSelector.SelectedItem == null)
            return;

        string selected = RecordSelector.SelectedItem.ToString()!;

        int separatorIndex = selected.IndexOf('-');

        if (separatorIndex == -1)
            return;

        string idText = selected.Substring(0, separatorIndex).Trim();

        if (!int.TryParse(idText, out int id))
            return;

        using var conn = new SqliteConnection(ConnStr);
        conn.Open();

        const string sql = """
                           SELECT *
                           FROM records
                           WHERE id = @id;
                           """;

        using var cmd = new SqliteCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            return;

        Field1.Text = reader["field1"]?.ToString() ?? "";
        Field2.Text = reader["field2"]?.ToString() ?? "";
        Field3.Text = reader["field3"]?.ToString() ?? "";
        Field4.Text = reader["field4"]?.ToString() ?? "";
        Field5.Text = reader["field5"]?.ToString() ?? "";
        Field6.Text = reader["field6"]?.ToString() ?? "";
        Field7.Text = reader["field7"]?.ToString() ?? "";
        Field8.Text = reader["field8"]?.ToString() ?? "";
        Field9.Text = reader["field9"]?.ToString() ?? "";
        Field10.Text = reader["field10"]?.ToString() ?? "";
        Field11.Text = reader["field11"]?.ToString() ?? "";
        Field12.Text = reader["field12"]?.ToString() ?? "";
        Field13.Text = reader["field13"]?.ToString() ?? "";
        Field14.Text = reader["field14"]?.ToString() ?? "";
        Field15.Text = reader["field15"]?.ToString() ?? "";
    }

    private static void EnsureDatabase()
    {
        using var conn = new SqliteConnection(ConnStr);
        conn.Open();

      
        using (var walCmd = new SqliteCommand("PRAGMA journal_mode=WAL;", conn))
            walCmd.ExecuteNonQuery();

        const string createTable = """

                                   CREATE TABLE IF NOT EXISTS records (
                                       id INTEGER PRIMARY KEY AUTOINCREMENT,
                                       field1  TEXT, field2  TEXT, field3  TEXT, field4  TEXT, field5  TEXT,
                                       field6  TEXT, field7  TEXT, field8  TEXT, field9  TEXT, field10 TEXT,
                                       field11 TEXT, field12 TEXT, field13 TEXT, field14 TEXT, field15 TEXT
                                   );
                                   """;

        using var cmd = new SqliteCommand(createTable, conn);
        cmd.ExecuteNonQuery();
    }
}
