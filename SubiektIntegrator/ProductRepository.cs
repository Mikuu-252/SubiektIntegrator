using SubiektIntegrator.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace SubiektIntegrator
{
    internal class ProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(Config config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));

            var builder = new SqlConnectionStringBuilder
            {
                DataSource = config.Server,
                InitialCatalog = config.Database,
                UserID = config.SqlUser,
                Password = config.SqlPassword
            };

            _connectionString = builder.ConnectionString;
        }

        /// <summary>
        /// Pobiera listę towarów.
        /// </summary>
        /// <param name="magazynId">ID magazynu (domyślnie 1) do odczytania stanów magazynowych.</param>
        /// <param name="pozycjaCennika">Pozycja w cenniku (domyślnie 1)</param>
        public List<ProductDto> GetAllProducts(int magazynId = 1, int pozycjaCennika = 1)
        {
            var products = new List<ProductDto>();

            if (pozycjaCennika < 1 || pozycjaCennika > 10)
            {
                pozycjaCennika = 1;
            }

            string colNetto = $"tc_CenaNetto{pozycjaCennika}";
            string colBrutto = $"tc_CenaBrutto{pozycjaCennika}";

            string colWalutaNetto = $"tc_IdWaluta{pozycjaCennika}";

            // SQL
            string sqlQuery = $@"
                SELECT 
                    t.tw_Id                         AS Id,
                    t.tw_Symbol                     AS Symbol,
                    t.tw_Nazwa                      AS Nazwa,
                    ISNULL(t.tw_Opis, '')           AS Opis,
                    ISNULL(t.tw_Charakter, '')      AS Charakterystyka,
                    ISNULL(g.grt_Nazwa, '')         AS Grupa,
                    (
                        SELECT STRING_AGG(ctw.ctw_Nazwa, ', ')
                        FROM tw_CechaTw cht
                        INNER JOIN sl_CechaTw ctw ON cht.cht_IdCecha = ctw.ctw_Id
                        WHERE cht.cht_IdTowar = t.tw_Id
                    )                               AS Cechy,
                    z.zd_Zdjecie                    AS ZdjecieBytes,
                    ISNULL(c.{colNetto}, 0)         AS CenaNetto,
                    ISNULL(c.{colBrutto}, 0)        AS CenaBrutto,
                    ISNULL(v.vat_Stawka, 0)         AS StawkaVat,
                    ISNULL(c.{colWalutaNetto}, 0)   AS Waluta,
                    ISNULL(s.st_Stan, 0)            AS StanMagazynowy,
                    ISNULL(t.tw_Masa, 0)            AS Masa,
                    ISNULL(t.tw_Objetosc, 0)        AS Objetosc,
                    ISNULL(t.tw_JednMiary, '')      AS JednostkaMiary
                FROM tw__Towar t
                LEFT JOIN sl_GrupaTw g ON t.tw_IdGrupa = g.grt_Id
                LEFT JOIN sl_StawkaVAT v ON t.tw_IdVatSp = v.vat_Id
                LEFT JOIN tw_Cena c ON t.tw_Id = c.tc_IdTowar
                LEFT JOIN tw_Stan s ON t.tw_Id = s.st_TowId AND s.st_MagId = @MagazynId
                LEFT JOIN tw_ZdjecieTw z ON t.tw_Id = z.zd_IdTowar AND z.zd_Glowne = 1
                WHERE t.tw_Zablokowany = 0 AND t.tw_Usuniety = 0 AND t.tw_SklepInternet = 1;";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@MagazynId", magazynId);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var product = new ProductDto
                        {
                            // Mapowanie na Dto
                            Id = Convert.ToInt32(reader["Id"]),
                            Symbol = reader["Symbol"]?.ToString() ?? string.Empty,
                            Nazwa = reader["Nazwa"]?.ToString() ?? string.Empty,
                            Opis = reader["Opis"]?.ToString() ?? string.Empty,
                            Charakterystyka = reader["Charakterystyka"]?.ToString() ?? string.Empty,
                            Grupa = reader["Grupa"]?.ToString() ?? string.Empty,
                            CenaNetto = Convert.ToDecimal(reader["CenaNetto"]),
                            CenaBrutto = Convert.ToDecimal(reader["CenaBrutto"]),
                            StawkaVat = Convert.ToDecimal(reader["StawkaVat"]),
                            Waluta = reader["Waluta"]?.ToString() ?? string.Empty,
                            StanMagazynowy = Convert.ToDecimal(reader["StanMagazynowy"]),
                            Masa = Convert.ToDecimal(reader["Masa"]),
                            Objetosc = Convert.ToDecimal(reader["Objetosc"]),
                            JednostkaMiary = reader["JednostkaMiary"]?.ToString() ?? string.Empty,

                        };

                        if (reader["Cechy"] != DBNull.Value)
                        {
                            string rawCechy = reader["Cechy"].ToString() ?? string.Empty;
                            product.Cechy = rawCechy.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries).ToList();
                        }

                        if (reader["ZdjecieBytes"] != DBNull.Value)
                        {
                            byte[] photoBytes = (byte[])reader["ZdjecieBytes"];
                            product.Zdjecie = Convert.ToBase64String(photoBytes);
                        }

                        products.Add(product);
                    }
                }
            }

            return products;
        }
    }
}
