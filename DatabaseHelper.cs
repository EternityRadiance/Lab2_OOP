using Microsoft.Data.Sqlite;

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
                CREATE TABLE IF NOT EXISTS Weapons (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Type TEXT NOT NULL,
                    Damage INTEGER NOT NULL,
                    Price INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL DEFAULT 0
                );
                CREATE TABLE IF NOT EXISTS Armors (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Type TEXT NOT NULL,
                    ProtectionPoints INTEGER NOT NULL,
                    Price INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL DEFAULT 0
                );
                CREATE TABLE IF NOT EXISTS Rifles (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Type TEXT NOT NULL,
                    MaxAmmo INTEGER NOT NULL,
                    Ammo INTEGER NOT NULL DEFAULT 0,
                    Price INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL DEFAULT 0
                );
                CREATE TABLE IF NOT EXISTS Magics (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    ManaCost INTEGER NOT NULL,
                    Price INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL DEFAULT 0
                );
                CREATE TABLE IF NOT EXISTS MagicSpells (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MagicId INTEGER NOT NULL,
                    SpellName TEXT NOT NULL,
                    FOREIGN KEY (MagicId) REFERENCES Magics(Id) ON DELETE CASCADE
                );";
            cmd.ExecuteNonQuery();

            var alter = conn.CreateCommand();
            alter.CommandText = "ALTER TABLE Rifles ADD COLUMN Ammo INTEGER NOT NULL DEFAULT 0";
            try { alter.ExecuteNonQuery(); } catch { }

            foreach (var table in new[] { "Weapons", "Armors", "Rifles", "Magics" })
            {
                var q = conn.CreateCommand();
                q.CommandText = $"ALTER TABLE {table} ADD COLUMN Quantity INTEGER NOT NULL DEFAULT 0";
                try { q.ExecuteNonQuery(); } catch { }
            }
        }

        // ─── Проверки существования ──────────────────────────────────────────────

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
            cmd.CommandText = $"SELECT COUNT(*) FROM {table} WHERE LOWER(Name)=LOWER($n) AND Id<>$id";
            cmd.Parameters.AddWithValue("$n", name);
            cmd.Parameters.AddWithValue("$id", excludeId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        // ─── Weapons ────────────────────────────────────────────────────────────

        public static List<(int Id, string Name, string Type, int Damage, int Price, int Quantity)> GetWeapons()
        {
            var result = new List<(int, string, string, int, int, int)>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, Type, Damage, Price, Quantity FROM Weapons";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetInt32(4), reader.GetInt32(5)));
            return result;
        }

        public static void AddWeapon(Weapon w, int quantity = 0)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Weapons (Name, Type, Damage, Price, Quantity) VALUES ($n, $t, $d, $p, $q)";
            cmd.Parameters.AddWithValue("$n", w.getName());
            cmd.Parameters.AddWithValue("$t", w.getType());
            cmd.Parameters.AddWithValue("$d", w.getDamage());
            cmd.Parameters.AddWithValue("$p", w.getPrice());
            cmd.Parameters.AddWithValue("$q", quantity);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateWeapon(int id, Weapon w, int quantity)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Weapons SET Name=$n, Type=$t, Damage=$d, Price=$p, Quantity=$q WHERE Id=$id";
            cmd.Parameters.AddWithValue("$n", w.getName());
            cmd.Parameters.AddWithValue("$t", w.getType());
            cmd.Parameters.AddWithValue("$d", w.getDamage());
            cmd.Parameters.AddWithValue("$p", w.getPrice());
            cmd.Parameters.AddWithValue("$q", quantity);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateQuantity(string table, int id, int delta)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = $"UPDATE {table} SET Quantity = MAX(0, Quantity + $d) WHERE Id=$id";
            cmd.Parameters.AddWithValue("$d", delta);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static int GetQuantity(string table, int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT Quantity FROM {table} WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static void DeleteWeapon(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Weapons WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // ─── Armors ─────────────────────────────────────────────────────────────

        public static List<(int Id, string Name, string Type, int Protection, int Price, int Quantity)> GetArmors()
        {
            var result = new List<(int, string, string, int, int, int)>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, Type, ProtectionPoints, Price, Quantity FROM Armors";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetInt32(4), reader.GetInt32(5)));
            return result;
        }

        public static void AddArmor(Armor a, int quantity = 0)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Armors (Name, Type, ProtectionPoints, Price, Quantity) VALUES ($n, $t, $pp, $p, $q)";
            cmd.Parameters.AddWithValue("$n", a.getName());
            cmd.Parameters.AddWithValue("$t", a.getType());
            cmd.Parameters.AddWithValue("$pp", a.getProtectionPoints());
            cmd.Parameters.AddWithValue("$p", a.getPrice());
            cmd.Parameters.AddWithValue("$q", quantity);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateArmor(int id, Armor a, int quantity)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Armors SET Name=$n, Type=$t, ProtectionPoints=$pp, Price=$p, Quantity=$q WHERE Id=$id";
            cmd.Parameters.AddWithValue("$n", a.getName());
            cmd.Parameters.AddWithValue("$t", a.getType());
            cmd.Parameters.AddWithValue("$pp", a.getProtectionPoints());
            cmd.Parameters.AddWithValue("$p", a.getPrice());
            cmd.Parameters.AddWithValue("$q", quantity);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteArmor(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Armors WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // ─── Rifles ─────────────────────────────────────────────────────────────

        public static List<(int Id, string Name, string Type, int MaxAmmo, int Ammo, int Price, int Quantity)> GetRifles()
        {
            var result = new List<(int, string, string, int, int, int, int)>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, Type, MaxAmmo, Ammo, Price, Quantity FROM Rifles";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetInt32(4), reader.GetInt32(5), reader.GetInt32(6)));
            return result;
        }

        public static void AddRifle(Rifles r, int quantity = 0)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Rifles (Name, Type, MaxAmmo, Ammo, Price, Quantity) VALUES ($n, $t, $ma, $a, $p, $q)";
            cmd.Parameters.AddWithValue("$n", r.getName());
            cmd.Parameters.AddWithValue("$t", r.getType());
            cmd.Parameters.AddWithValue("$ma", r.getMaxAmmo());
            cmd.Parameters.AddWithValue("$a", r.getAmmo());
            cmd.Parameters.AddWithValue("$p", r.getPrice());
            cmd.Parameters.AddWithValue("$q", quantity);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateRifle(int id, Rifles r, int quantity)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Rifles SET Name=$n, Type=$t, MaxAmmo=$ma, Ammo=$a, Price=$p, Quantity=$q WHERE Id=$id";
            cmd.Parameters.AddWithValue("$n", r.getName());
            cmd.Parameters.AddWithValue("$t", r.getType());
            cmd.Parameters.AddWithValue("$ma", r.getMaxAmmo());
            cmd.Parameters.AddWithValue("$a", r.getAmmo());
            cmd.Parameters.AddWithValue("$p", r.getPrice());
            cmd.Parameters.AddWithValue("$q", quantity);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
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
            cmd.CommandText = "DELETE FROM Rifles WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // ─── Magics ─────────────────────────────────────────────────────────────

        public static List<(int Id, string Name, int ManaCost, int Price, int Quantity)> GetMagics()
        {
            var result = new List<(int, string, int, int, int)>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, ManaCost, Price, Quantity FROM Magics";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result.Add((reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2), reader.GetInt32(3), reader.GetInt32(4)));
            return result;
        }

        public static void AddMagic(Magic m, int quantity = 0)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Magics (Name, ManaCost, Price, Quantity) VALUES ($n, $mc, $p, $q)";
            cmd.Parameters.AddWithValue("$n", m.getName());
            cmd.Parameters.AddWithValue("$mc", m.getManaCost());
            cmd.Parameters.AddWithValue("$p", m.getPrice());
            cmd.Parameters.AddWithValue("$q", quantity);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateMagic(int id, Magic m, int quantity)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Magics SET Name=$n, ManaCost=$mc, Price=$p, Quantity=$q WHERE Id=$id";
            cmd.Parameters.AddWithValue("$n", m.getName());
            cmd.Parameters.AddWithValue("$mc", m.getManaCost());
            cmd.Parameters.AddWithValue("$p", m.getPrice());
            cmd.Parameters.AddWithValue("$q", quantity);
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteMagic(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Magics WHERE Id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }

        // ─── MagicSpells ─────────────────────────────────────────────────────────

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
