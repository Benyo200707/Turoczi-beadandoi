
using System;
using System.IO;
using WebShop.Logic;

namespace WebShop.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool fut = true;

            while (fut)
            {
                Console.Clear();

                Console.WriteLine("=========================================");
                Console.WriteLine("           WEBSHOP MANAGER");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. CSV fajlok importalasa");
                Console.WriteLine("2. Kimutatasok");
                Console.WriteLine("0. Kilepes");
                Console.WriteLine("=========================================");
                Console.Write("Valasztas: ");

                string valasztas = Console.ReadLine() ?? "";

                switch (valasztas)
                {
                    case "1":
                        Importalas();
                        Szünet();
                        break;

                    case "2":
                        Kimutatasok();
                        break;

                    case "0":
                        fut = false;
                        break;

                    default:
                        Console.WriteLine("Ervenytelen valasztas!");
                        Szünet();
                        break;
                }
            }
        }

        static void Kimutatasok()
        {
            bool fut = true;
            DatabaseService database = new DatabaseService();

            while (fut)
            {
                Console.Clear();

                Console.WriteLine("=========================================");
                Console.WriteLine("              KIMUTATASOK");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. Legdragabb es legolcsobb termek");
                Console.WriteLine("2. Legnagyobb es legkisebb rendeles");
                Console.WriteLine("3. Vasarlok osszesitett vasarlasa");
                Console.WriteLine("4. Termekek rendezese es szurese");
                Console.WriteLine("5. Rendelesek keresese vasarlo alapjan");
                Console.WriteLine("6. Rendelesi statisztika");
                Console.WriteLine("0. Vissza a fomenube");
                Console.WriteLine("=========================================");
                Console.Write("Valasztas: ");

                string valasztas = Console.ReadLine() ?? "";

                switch (valasztas)
                {
                    case "1":
                        database.LegdragabbEsLegolcsobbTermek();
                        Szünet();
                        break;

                    case "2":
                        database.LegnagyobbEsLegkisebbRendeles();
                        Szünet();
                        break;

                    case "3":
                        database.VasarlokOsszesitettVasarlasa();
                        Szünet();
                        break;

                    case "4":
                        Console.WriteLine();
                        Console.WriteLine("Rendezes:");
                        Console.WriteLine("1. Ar szerint novekvo");
                        Console.WriteLine("2. Ar szerint csokkeno");
                        Console.WriteLine("3. Nev szerint");
                        Console.Write("Valasztas: ");

                        string rendezesValasztas = Console.ReadLine() ?? "";

                        string rendezes = rendezesValasztas switch
                        {
                            "1" => "asc",
                            "2" => "desc",
                            "3" => "name",
                            _ => "asc"
                        };

                        Console.Write("Kategoria (ures = mindegyik): ");
                        string kategoria = Console.ReadLine() ?? "";

                        database.TermekekRendezeseEsSzurese(
                            rendezes,
                            kategoria
                        );

                        Szünet();
                        break;

                    case "5":
                        Console.WriteLine();
                        Console.Write("Add meg a vasarlo e-mail-cimet: ");

                        string email = Console.ReadLine() ?? "";

                        database.RendelesekKereseseVasarloAlapjan(email);

                        Szünet();
                        break;

                    case "6":
                        database.RendelesiStatisztika();
                        Szünet();
                        break;

                    case "0":
                        fut = false;
                        break;

                    default:
                        Console.WriteLine("Ervenytelen valasztas!");
                        Szünet();
                        break;
                }
            }
        }

        static void Importalas()
        {
            Console.Clear();

            Console.WriteLine("=========================================");
            Console.WriteLine("             CSV IMPORT");
            Console.WriteLine("=========================================");

            try
            {
                ImportService importService = new ImportService();

                string productsPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "products.csv"
                );

                string ordersPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "orders.csv"
                );

                Console.WriteLine("CSV fajlok beolvasasa...");

                CsvReader csvReader = new CsvReader();

                csvReader.ReadProducts(
                    productsPath, importService);
                csvReader.ReadOrders(ordersPath, importService);

                Console.WriteLine("CSV beolvasas sikeres!");

                DatabaseService database = new DatabaseService();

                Console.WriteLine("Adatbazis kapcsolat ellenorzese...");

                if (database.TestConnection())
                {
                    Console.WriteLine("Adatbazis kapcsolat sikeres!");

                    database.SaveData(importService);

                    Console.WriteLine("Adatok sikeresen feltoltve!");
                }
                else
                {
                    Console.WriteLine("Sikertelen adatbazis kapcsolat!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba tortent:");
                Console.WriteLine(ex.Message);
            }
        }

        static void Szünet()
        {
            Console.WriteLine();
            Console.WriteLine("Nyomj ENTER-t a folytatashoz...");
            Console.ReadLine();
        }
    }
}
