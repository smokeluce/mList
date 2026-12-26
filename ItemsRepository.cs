using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace mList;

public static class ItemsRepository
{
    public static List<Item> GetItemsForSection(int sectionId)
    {
        var list = new List<Item>();

        using var conn = Database.GetConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, SectionId, Title, Notes, SortOrder
            FROM Items
            WHERE SectionId = $sid
            ORDER BY SortOrder ASC, Title ASC;
        ";

        cmd.Parameters.AddWithValue("$sid", sectionId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Item
            {
                Id = reader.GetInt32(0),
                SectionId = reader.GetInt32(1),
                Title = reader.GetString(2),
                Notes = reader.IsDBNull(3) ? "" : reader.GetString(3),
                SortOrder = reader.GetInt32(4)
            });
        }

        return list;
    }

    public static int AddItem(int sectionId, string title)
    {
        using var conn = Database.GetConnection();
        conn.Open();

        // Determine next SortOrder
        int nextOrder = 0;
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
                SELECT IFNULL(MAX(SortOrder), 0) + 1
                FROM Items
                WHERE SectionId = $sid;
            ";
            cmd.Parameters.AddWithValue("$sid", sectionId);
            nextOrder = Convert.ToInt32(cmd.ExecuteScalar());
        }

        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
                INSERT INTO Items (SectionId, Title, Notes, SortOrder)
                VALUES ($sid, $title, '', $order);
                SELECT last_insert_rowid();
            ";

            cmd.Parameters.AddWithValue("$sid", sectionId);
            cmd.Parameters.AddWithValue("$title", title);
            cmd.Parameters.AddWithValue("$order", nextOrder);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    public static void UpdateItem(int id, string newTitle, string newNotes)
    {
        using var conn = Database.GetConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Items
            SET Title = $title,
                Notes = $notes
            WHERE Id = $id;
        ";

        cmd.Parameters.AddWithValue("$title", newTitle);
        cmd.Parameters.AddWithValue("$notes", newNotes);
        cmd.Parameters.AddWithValue("$id", id);

        cmd.ExecuteNonQuery();
    }

    public static void DeleteItem(int id)
    {
        using var conn = Database.GetConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            DELETE FROM Items
            WHERE Id = $id;
        ";

        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    // ⭐ NEW: Update item sort order
    public static void UpdateItemOrder(int id, int sortOrder)
    {
        using var conn = Database.GetConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Items
            SET SortOrder = $order
            WHERE Id = $id;
        ";

        cmd.Parameters.AddWithValue("$order", sortOrder);
        cmd.Parameters.AddWithValue("$id", id);

        cmd.ExecuteNonQuery();
    }
}

public class Item
{
    public int Id { get; set; }
    public int SectionId { get; set; }
    public string Title { get; set; } = "";
    public string Notes { get; set; } = "";
    public int SortOrder { get; set; }
}