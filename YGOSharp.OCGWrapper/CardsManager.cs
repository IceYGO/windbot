using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using Mono.Data.Sqlite;

namespace YGOSharp.OCGWrapper
{
    internal static class CardsManager
    {
        private static IDictionary<int, Card> _cards;

        internal static SqliteConnection OpenConnection(string databaseFullPath)
        {
            string extension = Path.GetExtension(databaseFullPath);
            if (extension.Equals(".ypk", System.StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".zip", System.StringComparison.OrdinalIgnoreCase))
            {
                using (var file = File.OpenRead(databaseFullPath))
                using (var archive = new ZipArchive(file, ZipArchiveMode.Read))
                {
                    ZipArchiveEntry database = null;
                    foreach (var entry in archive.Entries)
                    {
                        if (!entry.FullName.EndsWith(".cdb", System.StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (database != null)
                            throw new InvalidDataException("Expected a single .cdb in " + databaseFullPath);
                        database = entry;
                    }
                    if (database == null)
                        throw new InvalidDataException("No .cdb found in " + databaseFullPath);
                    if (database.Length <= 0 || database.Length > 512L * 1024 * 1024)
                        throw new InvalidDataException("Invalid database size in " + databaseFullPath);
                    using (var stream = database.Open())
                        return SqliteConnection.Deserialize(stream, (int)database.Length);
                }
            }

            // The bundled provider treats unquoted commas, semicolons and equals signs as separators.
            if (databaseFullPath.Contains("\""))
                throw new System.ArgumentException("Double quotes are not supported in database paths.", nameof(databaseFullPath));
            var connection = new SqliteConnection("Data Source=\"" + databaseFullPath + "\";FailIfMissing=True");
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        internal static void Init(string databaseFullPath)
        {
            _cards = new Dictionary<int, Card>();

            using (SqliteConnection connection = OpenConnection(databaseFullPath))
            {
                using (IDbCommand command = new SqliteCommand("SELECT id, ot, alias, setcode, type, level, race, attribute, atk, def FROM datas", connection))
                {
                    using (IDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LoadCard(reader);
                        }
                    }
                }
            }
        }

        internal static Card GetCard(int id)
        {
            if (_cards.ContainsKey(id))
                return _cards[id];
            return null;
        }

        private static void LoadCard(IDataRecord reader)
        {
            Card card = new Card(reader);
            _cards.Add(card.Id, card);
        }
    }
}