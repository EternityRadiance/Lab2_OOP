using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace Lab2
{
    static class DatabaseHelper
    {
        private static readonly string ConnectionString = "Data Source=equipment.db";

        public static void InitializeDatabase()
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Equipment (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Price INTEGER NOT NULL,
                    ItemType TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Weapons (
                    Id INTEGER PRIMARY KEY,
                    WeaponType TEXT NOT NULL,
                    Damage INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (Id) REFERENCES Equipment(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS Armors (
                    Id INTEGER PRIMARY KEY,
                    ArmorType TEXT NOT NULL,
                    ProtectionPoints INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (Id) REFERENCES Equipment(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS Rifles (
                    Id INTEGER PRIMARY KEY,
                    MaxAmmo INTEGER NOT NULL,
                    Ammo INTEGER NOT NULL DEFAULT 0,
                    Quantity INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (Id) REFERENCES Weapons(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS Magics (
                    Id INTEGER PRIMARY KEY,
                    ManaCost INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (Id) REFERENCES Weapons(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS MagicSpells (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MagicId INTEGER NOT NULL,
                    SpellName TEXT NOT NULL,
                    FOREIGN KEY (MagicId) REFERENCES Magics(Id) ON DELETE CASCADE
                );

                CREATE INDEX IF NOT EXISTS idx_equipment_type ON Equipment(ItemType);
                CREATE INDEX IF NOT EXISTS idx_spells_magic ON MagicSpells(MagicId);
            ";
            cmd.ExecuteNonQuery();
        }

        public static bool WeaponExists(string name, int excludeId = -1)
            => NameExists("Weapons", name, excludeId);

        public static bool ArmorExists(string name, int excludeId = -1)
            => NameExists("Armors", name, excludeId);

        public static bool RifleExists(string name, int excludeId = -1)
            => NameExists("Rifles", name, excludeId);

        public static bool MagicExists(string name, int excludeId = -1)
            => NameExists("Magics", name, excludeId);

        public static bool SpellExistsForMagic(int magicId, string spellName)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM MagicSpells WHERE MagicId=$mid AND LOWER(SpellName)=LOWER($s)";
            cmd.Parameters.AddWithValue("$mid", magicId);
            cmd.Parameters.AddWithValue("$s", spellName);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        private static bool NameExists(string table, string name, int excludeId)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = $@"
                SELECT COUNT(*) FROM Equipment e
                INNER JOIN {table} t ON e.Id = t.Id
                WHERE LOWER(e.Name)=LOWER($n) AND e.Id<>$id";
            cmd.Parameters.AddWithValue("$n", name);
            cmd.Parameters.AddWithValue("$id", excludeId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public static List<(int Id, string Name, string Type, int Damage, int Price, int Quantity)> GetWeapons()
        {
            var result = new List<(int, string, string, int, int, int)>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT e.Id, e.Name, w.WeaponType, w.Damage, e.Price, w.Quantity
                FROM Equipment e
                INNER JOIN Weapons w ON e.Id = w.Id
                WHERE e.ItemType = 'Weapon'";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetInt32(4), reader.GetInt32(5)));
            return result;
        }

        public static void AddWeapon(Weapon w, int quantity = 0)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                var cmd1 = conn.CreateCommand();
                cmd1.CommandText = "INSERT INTO Equipment (Name, Price, ItemType) VALUES ($n, $p, 'Weapon'); SELECT last_insert_rowid();";
                cmd1.Parameters.AddWithValue("$n", w.getName());
                cmd1.Parameters.AddWithValue("$p", w.getPrice());
                long id = (long)cmd1.ExecuteScalar();

                var cmd2 = conn.CreateCommand();
                cmd2.CommandText = "INSERT INTO Weapons (Id, WeaponType, Damage, Quantity) VALUES ($id, $t, $d, $q)";
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.Parameters.AddWithValue("$t", w.getType());
                cmd2.Parameters.AddWithValue("$d", w.getDamage());
                cmd2.Parameters.AddWithValue("$q", quantity);
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void UpdateWeapon(int id, Weapon w, int quantity)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                var cmd1 = conn.CreateCommand();
                cmd1.CommandText = "UPDATE Equipment SET Name=$n, Price=$p WHERE Id=$id";
                cmd1.Parameters.AddWithValue("$n", w.getName());
                cmd1.Parameters.AddWithValue("$p", w.getPrice());
                cmd1.Parameters.AddWithValue("$id", id);
                cmd1.ExecuteNonQuery();

                var cmd2 = conn.CreateCommand();
                cmd2.CommandText = "UPDATE Weapons SET WeaponType=$t, Damage=$d, Quantity=$q WHERE Id=$id";
                cmd2.Parameters.AddWithValue("$t", w.getType());
                cmd2.Parameters.AddWithValue("$d", w.getDamage());
                cmd2.Parameters.AddWithValue("$q", quantity);
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void UpdateQuantity(string table, int id, int delta)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            
            string tableName = table switch
            {
                "Weapons" => "Weapons",
                "Armors" => "Armors",
                "Rifles" => "Rifles",
                "Magics" => "Magics",
                _ => throw new ArgumentException("Unknown table")
            };
            
            cmd.CommandText = $"UPDATE {tableName} SET Quantity = MAX(0, Quantity + $d) WHERE Id=$id";
            cmd.Parameters.AddWithValue("$d", delta);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static int GetQuantity(string table, int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            
            string tableName = table switch
            {
                "Weapons" => "Weapons",
                "Armors" => "Armors",
                "Rifles" => "Rifles",
                "Magics" => "Magics",
                _ => throw new ArgumentException("Unknown table")
            };
            
            cmd.CommandText = $"SELECT Quantity FROM {tableName} WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static void DeleteWeapon(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Equipment WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static List<(int Id, string Name, string Type, int Protection, int Price, int Quantity)> GetArmors()
        {
            var result = new List<(int, string, string, int, int, int)>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT e.Id, e.Name, a.ArmorType, a.ProtectionPoints, e.Price, a.Quantity
                FROM Equipment e
                INNER JOIN Armors a ON e.Id = a.Id
                WHERE e.ItemType = 'Armor'";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetInt32(4), reader.GetInt32(5)));
            return result;
        }

        public static void AddArmor(Armor a, int quantity = 0)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                var cmd1 = conn.CreateCommand();
                cmd1.CommandText = "INSERT INTO Equipment (Name, Price, ItemType) VALUES ($n, $p, 'Armor'); SELECT last_insert_rowid();";
                cmd1.Parameters.AddWithValue("$n", a.getName());
                cmd1.Parameters.AddWithValue("$p", a.getPrice());
                long id = (long)cmd1.ExecuteScalar();

                var cmd2 = conn.CreateCommand();
                cmd2.CommandText = "INSERT INTO Armors (Id, ArmorType, ProtectionPoints, Quantity) VALUES ($id, $t, $pp, $q)";
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.Parameters.AddWithValue("$t", a.getType());
                cmd2.Parameters.AddWithValue("$pp", a.getProtectionPoints());
                cmd2.Parameters.AddWithValue("$q", quantity);
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void UpdateArmor(int id, Armor a, int quantity)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                var cmd1 = conn.CreateCommand();
                cmd1.CommandText = "UPDATE Equipment SET Name=$n, Price=$p WHERE Id=$id";
                cmd1.Parameters.AddWithValue("$n", a.getName());
                cmd1.Parameters.AddWithValue("$p", a.getPrice());
                cmd1.Parameters.AddWithValue("$id", id);
                cmd1.ExecuteNonQuery();

                var cmd2 = conn.CreateCommand();
                cmd2.CommandText = "UPDATE Armors SET ArmorType=$t, ProtectionPoints=$pp, Quantity=$q WHERE Id=$id";
                cmd2.Parameters.AddWithValue("$t", a.getType());
                cmd2.Parameters.AddWithValue("$pp", a.getProtectionPoints());
                cmd2.Parameters.AddWithValue("$q", quantity);
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void DeleteArmor(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Equipment WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static List<(int Id, string Name, string Type, int MaxAmmo, int Ammo, int Price, int Quantity)> GetRifles()
        {
            var result = new List<(int, string, string, int, int, int, int)>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT e.Id, e.Name, w.WeaponType, r.MaxAmmo, r.Ammo, e.Price, r.Quantity
                FROM Equipment e
                INNER JOIN Weapons w ON e.Id = w.Id
                INNER JOIN Rifles r ON e.Id = r.Id
                WHERE e.ItemType = 'Rifles'";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetInt32(4), reader.GetInt32(5), reader.GetInt32(6)));
            return result;
        }

        public static void AddRifle(Rifles r, int quantity = 0)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                var cmd1 = conn.CreateCommand();
                cmd1.CommandText = "INSERT INTO Equipment (Name, Price, ItemType) VALUES ($n, $p, 'Rifles'); SELECT last_insert_rowid();";
                cmd1.Parameters.AddWithValue("$n", r.getName());
                cmd1.Parameters.AddWithValue("$p", r.getPrice());
                long id = (long)cmd1.ExecuteScalar();

                var cmd2 = conn.CreateCommand();
                cmd2.CommandText = "INSERT INTO Weapons (Id, WeaponType, Damage, Quantity) VALUES ($id, $t, 0, 0)";
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.Parameters.AddWithValue("$t", r.getType());
                cmd2.ExecuteNonQuery();

                var cmd3 = conn.CreateCommand();
                cmd3.CommandText = "INSERT INTO Rifles (Id, MaxAmmo, Ammo, Quantity) VALUES ($id, $ma, $a, $q)";
                cmd3.Parameters.AddWithValue("$id", id);
                cmd3.Parameters.AddWithValue("$ma", r.getMaxAmmo());
                cmd3.Parameters.AddWithValue("$a", r.getAmmo());
                cmd3.Parameters.AddWithValue("$q", quantity);
                cmd3.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void UpdateRifle(int id, Rifles r, int quantity)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                var cmd1 = conn.CreateCommand();
                cmd1.CommandText = "UPDATE Equipment SET Name=$n, Price=$p WHERE Id=$id";
                cmd1.Parameters.AddWithValue("$n", r.getName());
                cmd1.Parameters.AddWithValue("$p", r.getPrice());
                cmd1.Parameters.AddWithValue("$id", id);
                cmd1.ExecuteNonQuery();

                var cmd2 = conn.CreateCommand();
                cmd2.CommandText = "UPDATE Weapons SET WeaponType=$t WHERE Id=$id";
                cmd2.Parameters.AddWithValue("$t", r.getType());
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.ExecuteNonQuery();

                var cmd3 = conn.CreateCommand();
                cmd3.CommandText = "UPDATE Rifles SET MaxAmmo=$ma, Quantity=$q WHERE Id=$id";
                cmd3.Parameters.AddWithValue("$ma", r.getMaxAmmo());
                cmd3.Parameters.AddWithValue("$q", quantity);
                cmd3.Parameters.AddWithValue("$id", id);
                cmd3.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void UpdateRifleAmmo(int id, int ammo)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Rifles SET Ammo=$a WHERE Id=$id";
            cmd.Parameters.AddWithValue("$a", ammo);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteRifle(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Equipment WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static List<(int Id, string Name, int ManaCost, int Price, int Quantity)> GetMagics()
        {
            var result = new List<(int, string, int, int, int)>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT e.Id, e.Name, m.ManaCost, e.Price, m.Quantity
                FROM Equipment e
                INNER JOIN Weapons w ON e.Id = w.Id
                INNER JOIN Magics m ON e.Id = m.Id
                WHERE e.ItemType = 'Magic'";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2), reader.GetInt32(3), reader.GetInt32(4)));
            return result;
        }

        public static void AddMagic(Magic m, int quantity = 0)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                var cmd1 = conn.CreateCommand();
                cmd1.CommandText = "INSERT INTO Equipment (Name, Price, ItemType) VALUES ($n, $p, 'Magic'); SELECT last_insert_rowid();";
                cmd1.Parameters.AddWithValue("$n", m.getName());
                cmd1.Parameters.AddWithValue("$p", m.getPrice());
                long id = (long)cmd1.ExecuteScalar();

                var cmd2 = conn.CreateCommand();
                cmd2.CommandText = "INSERT INTO Weapons (Id, WeaponType, Damage, Quantity) VALUES ($id, 'Магическое', 0, 0)";
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.ExecuteNonQuery();

                var cmd3 = conn.CreateCommand();
                cmd3.CommandText = "INSERT INTO Magics (Id, ManaCost, Quantity) VALUES ($id, $mc, $q)";
                cmd3.Parameters.AddWithValue("$id", id);
                cmd3.Parameters.AddWithValue("$mc", m.getManaCost());
                cmd3.Parameters.AddWithValue("$q", quantity);
                cmd3.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void UpdateMagic(int id, Magic m, int quantity)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                var cmd1 = conn.CreateCommand();
                cmd1.CommandText = "UPDATE Equipment SET Name=$n, Price=$p WHERE Id=$id";
                cmd1.Parameters.AddWithValue("$n", m.getName());
                cmd1.Parameters.AddWithValue("$p", m.getPrice());
                cmd1.Parameters.AddWithValue("$id", id);
                cmd1.ExecuteNonQuery();

                var cmd2 = conn.CreateCommand();
                cmd2.CommandText = "UPDATE Magics SET ManaCost=$mc, Quantity=$q WHERE Id=$id";
                cmd2.Parameters.AddWithValue("$mc", m.getManaCost());
                cmd2.Parameters.AddWithValue("$q", quantity);
                cmd2.Parameters.AddWithValue("$id", id);
                cmd2.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static void DeleteMagic(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Equipment WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static List<(int Id, string SpellName)> GetSpells(int magicId)
        {
            var result = new List<(int, string)>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, SpellName FROM MagicSpells WHERE MagicId=$mid";
            cmd.Parameters.AddWithValue("$mid", magicId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1)));
            return result;
        }

        public static void AddSpell(int magicId, string spellName)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO MagicSpells (MagicId, SpellName) VALUES ($mid, $s)";
            cmd.Parameters.AddWithValue("$mid", magicId);
            cmd.Parameters.AddWithValue("$s", spellName);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteSpell(int spellId)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM MagicSpells WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", spellId);
            cmd.ExecuteNonQuery();
        }
    }
}