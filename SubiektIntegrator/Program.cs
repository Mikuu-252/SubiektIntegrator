using System;
using System.Collections.Generic;
using SubiektIntegrator.Configuration;

namespace SubiektIntegrator
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {

            // Ładowanie configuracji z pliku .env
            EnvLoader.Load();
            var config = Config.LoadFromEnv();

            Console.WriteLine("INFO: Łączenie z Subiektem.");

            // Nawiązywanie połączenia z Subiekt
            using (var sfera = new ConnectManager())
            {
                if (sfera.Connect(config))
                {
                    Console.WriteLine("SUCCESS: Połączono z Subiektem.");
                    Console.WriteLine($"INFO: Nazwa podmiotu: {sfera.Subiekt.PodmiotNazwa}");

                    int aktualnyMagazynId = Convert.ToInt32(sfera.Subiekt.MagazynId);

                    Console.WriteLine($"INFO: Aktualny magazyn ID: {aktualnyMagazynId}");


                    var productRepo = new ProductRepository(config);

                    using (Benchmark.Start("Pobieranie towarów z Subiekta GT"))
                    {

                        //List<ProductDto> products = productRepo.GetProductsByIds(new List<int> { 1, 3, 6, 9, 10 }, aktualnyMagazynId);
                        //Console.WriteLine($"\nINFO: Pobrano {products.Count} towarów z Subiekta GT:\n");
                        //products.ToJson();
                        
                        Dictionary<int, string> productHashes = productRepo.GetAllProductHashes(aktualnyMagazynId);
                        Console.WriteLine($"\nINFO: Pobrano {productHashes.Count} haszy towarów z Subiekta GT:\n");

                        foreach(var kvp in productHashes)
                        {
                            Console.WriteLine($"ID: {kvp.Key}, Hash: {kvp.Value}");
                        }

                        //foreach (var product in products)
                        //{
                        //    //Console.WriteLine(product.fullProductInfo());

                        //    string productJson = product.ToJson();
                        //    Console.WriteLine(productJson);
                        //}

                    }

                    using (Benchmark.Start("Pobieranie towarów z Subiekta GT"))
                    {
                        List<ProductDto> products = productRepo.GetProductsByIds(new List<int> { 1, 3, 6, 9, 10 }, aktualnyMagazynId);

                        Console.WriteLine($"\nINFO: Pobrano {products.Count} towarów z Subiekta GT:\n");
                        //foreach (var product in products)
                        //{
                        //    //Console.WriteLine(product.fullProductInfo());

                        //    string productJson = product.ToJson();
                        //    Console.WriteLine(productJson);
                        //}

                        products.ToJson();
                    }
                }
                else
                {
                    Console.WriteLine("FAIL: Brak połączenia.");
                }
            }

            Console.WriteLine("\nPołączenie zamknięte.");
            Console.ReadKey();
        }
    }
}