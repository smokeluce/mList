using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace mList;

public static class Database
{
    private static readonly string DbPath;

    static Database()
    {
        // Determine platform-specific storage directory
        string baseDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string appDir = Path.Combine(baseDir, "mList");

        if (!Directory.Exists(appDir))
            Directory.CreateDirectory(appDir);

        DbPath = Path.Combine(appDir, "mList.sqlite");

        Initialize();
    }

    public static SqliteConnection GetConnection()
    {
        return new SqliteConnection($"Data Source={DbPath}");
    }

    private static void Initialize()
    {
        bool createTables = !File.Exists(DbPath);

        using var conn = GetConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();

        // Create tables if missing
        cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS Sections (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            SortOrder INTEGER NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Items (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            SectionId INTEGER NOT NULL,
            Title TEXT NOT NULL,
            Notes TEXT,
            SortOrder INTEGER NOT NULL,
            FOREIGN KEY (SectionId) REFERENCES Sections(Id) ON DELETE CASCADE
        );

        CREATE TABLE IF NOT EXISTS Preferences (
            Key TEXT PRIMARY KEY,
            Value TEXT
        );
        ";

        cmd.ExecuteNonQuery();
    }
}