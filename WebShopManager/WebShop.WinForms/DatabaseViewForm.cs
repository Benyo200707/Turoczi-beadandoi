
using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace WebShop.WinForms
{
    public class DatabaseViewForm
    {
        private readonly string connectionString =
            "Server=localhost;Port=3306;Database=webshopdb;Uid=root;Pwd=;";

        private readonly Dictionary<string, List<Dictionary<string, object>>> cache =
            new Dictionary<string, List<Dictionary<string, object>>>();

        private readonly Dictionary<string, List<(string Nev, Type Tipus)>> oszlopCache =
            new Dictionary<string, List<(string Nev, Type Tipus)>>();

        private readonly HashSet<string> betoltottTablak =
            new HashSet<string>();

        public DataTable TablaLekerese(string tablaNev)
        {
            string[] engedelyezettTablak =
            {
                "Categories",
                "Products",
                "Customers",
                "Orders",
                "OrderItems"
            };

            if (!Array.Exists(engedelyezettTablak, t => t == tablaNev))
            {
                throw new Exception("Ismeretlen tabla: " + tablaNev);
            }

            if (!betoltottTablak.Contains(tablaNev))
            {
                AdatokBetoltese(tablaNev);
            }

            DataTable tabla = new DataTable();

            foreach (var oszlop in oszlopCache[tablaNev])
            {
                tabla.Columns.Add(oszlop.Nev, oszlop.Tipus);
            }

            foreach (Dictionary<string, object> rekord in cache[tablaNev])
            {
                DataRow sor = tabla.NewRow();

                foreach (var adat in rekord)
                {
                    sor[adat.Key] = adat.Value;
                }

                tabla.Rows.Add(sor);
            }

            return tabla;
        }

        private void AdatokBetoltese(string tablaNev)
        {
            using (MySqlConnection connection =
                new MySqlConnection(connectionString))
            {
                connection.Open();

                string sql = $"SELECT * FROM `{tablaNev}`";

                using (MySqlCommand command =
                    new MySqlCommand(sql, connection))
                using (MySqlDataReader reader =
                    command.ExecuteReader())
                {
                    List<Dictionary<string, object>> rekordok =
                        new List<Dictionary<string, object>>();

                    List<(string Nev, Type Tipus)> oszlopok =
                        new List<(string Nev, Type Tipus)>();

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        oszlopok.Add((
                            reader.GetName(i),
                            reader.GetFieldType(i)
                        ));
                    }

                    while (reader.Read())
                    {
                        Dictionary<string, object> rekord =
                            new Dictionary<string, object>();

                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            rekord.Add(
                                reader.GetName(i),
                                reader.GetValue(i)
                            );
                        }

                        rekordok.Add(rekord);
                    }

                    cache[tablaNev] = rekordok;
                    oszlopCache[tablaNev] = oszlopok;
                    betoltottTablak.Add(tablaNev);
                }
            }
        }
    }
}
