using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace mList;

public static class SectionsRepository
{
    public static List<Section> GetSections()
    {
        var list = new List<Section>();

        using var conn = Database.GetConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, Name, SortOrder
            FROM Sections
            ORDER BY SortOrder ASC, Name ASC;
        ";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Section
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                SortOrder = reader.GetInt32(2)
            });
        }

        return list;
    }

    // ⭐ PATCH: Return a Section object instead of just the ID
    public static Section AddSection(string name)
    {
        using var conn = Database.GetConnection();
        conn.Open();

        int nextOrder = 0;
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT IFNULL(MAX(SortOrder), 0) + 1 FROM Sections;";
            nextOrder = Convert.ToInt32(cmd.ExecuteScalar());
        }

        int newId;
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
                INSERT INTO Sections (Name, SortOrder)
                VALUES ($name, $order);
                SELECT last_insert_rowid();
            ";

            cmd.Parameters.AddWithValue("$name", name);
            cmd.Parameters.AddWithValue("$order", nextOrder);

            newId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        return new Section
        {
            Id = newId,
            Name = name,
            SortOrder = nextOrder
        };
    }

    public static void RenameSection(int id, string newName)
    {
        using var conn = Database.GetConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Sections
            SET Name = $name
            WHERE Id = $id;
        ";

        cmd.Parameters.AddWithValue("$name", newName);
        cmd.Parameters.AddWithValue("$id", id);

        cmd.ExecuteNonQuery();
    }

    public static void DeleteSection(int id)
    {
        using var conn = Database.GetConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            DELETE FROM Sections
            WHERE Id = $id;
        ";

        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public static void UpdateSectionOrder(int id, int sortOrder)
    {
        using var conn = Database.GetConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Sections
            SET SortOrder = $order
            WHERE Id = $id;
        ";

        cmd.Parameters.AddWithValue("$order", sortOrder);
        cmd.Parameters.AddWithValue("$id", id);

        cmd.ExecuteNonQuery();
    }
}

public class Section
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int SortOrder { get; set; }
}