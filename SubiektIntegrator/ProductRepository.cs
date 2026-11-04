using SubiektIntegrator.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace SubiektIntegrator
{
    internal class ProductRepository
    {
        private readonly string ConnectionString;
        public int PozycjaCennika { get; set; } = 2;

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

            ConnectionString = builder.ConnectionString;
        }

        /// <summary>
        /// Pobiera listę wszystkich towarów.
        /// </summary>
        /// <param name="magazynId">ID magazynu (domyślnie 1) do odczytania stanów magazynowych.</param>
        public List<ProductDto> GetAllProducts(int magazynId = 1)
        {
            var products = new List<ProductDto>();

            if (PozycjaCennika < 1 || PozycjaCennika > 10)
            {
                PozycjaCennika = 1;
            }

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
                    ISNULL(c.tc_CenaNetto{PozycjaCennika}, 0)         AS CenaNetto,
                    ISNULL(c.tc_CenaBrutto{PozycjaCennika}, 0)        AS CenaBrutto,
                    ISNULL(v.vat_Stawka, 0)         AS StawkaVat,
                    ISNULL(c.tc_IdWaluta{PozycjaCennika}, 0)   AS Waluta,
                    ISNULL(s.st_Stan, 0)            AS StanMagazynowy,
                    ISNULL(t.tw_Masa, 0)            AS Masa,
                    ISNULL(t.tw_Objetosc, 0)        AS Objetosc,
                    ISNULL(t.tw_JednMiary, '')      AS JednostkaMiary,
                    LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 
                        ISNULL(t.tw_Symbol, '') + '|' +
                        ISNULL(t.tw_Nazwa, '') + '|' +
                        ISNULL(t.tw_Opis, '') + '|' +
                        ISNULL(CAST(t.tw_Charakter AS VARCHAR(MAX)), '') + '|' +
                        ISNULL(g.grt_Nazwa, '') + '|' +
                        ISNULL((
                            SELECT STRING_AGG(CAST(cht.cht_IdCecha AS VARCHAR(10)), ',')
                            FROM tw_CechaTw cht
                            WHERE cht.cht_IdTowar = t.tw_Id
                        ), '') + '|' +
                        ISNULL(CAST(z.zd_Id AS VARCHAR(20)), '0') + '|' +
                        ISNULL(CAST(c.tc_CenaNetto{PozycjaCennika} AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(c.tc_CenaBrutto{PozycjaCennika} AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(v.vat_Stawka AS VARCHAR(20)), '0') + '|' +
                        ISNULL(CAST(c.tc_IdWaluta{PozycjaCennika} AS VARCHAR(10)), '0') + '|' +
                        ISNULL(CAST(s.st_Stan AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(t.tw_Masa AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(t.tw_Objetosc AS VARCHAR(30)), '0') + '|' +
                        ISNULL(t.tw_JednMiary, '')
                    ), 2)) AS RowHash
                FROM tw__Towar t
                LEFT JOIN sl_GrupaTw g ON t.tw_IdGrupa = g.grt_Id
                LEFT JOIN sl_StawkaVAT v ON t.tw_IdVatSp = v.vat_Id
                LEFT JOIN tw_Cena c ON t.tw_Id = c.tc_IdTowar
                LEFT JOIN tw_Stan s ON t.tw_Id = s.st_TowId AND s.st_MagId = @MagazynId
                LEFT JOIN tw_ZdjecieTw z ON t.tw_Id = z.zd_IdTowar AND z.zd_Glowne = 1
                WHERE t.tw_Zablokowany = 0 AND t.tw_Usuniety = 0 AND t.tw_SklepInternet = 1;";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@MagazynId", magazynId);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(MapProductFromReader(reader));
                    }
                }
            }

            return products;
        }

        /// <summary>
        /// Pobiera listę towarów o podanych ID.
        /// </summary>
        /// <param name="productsIds">Lista ID towarów do pobrania.</param>
        /// <param name="magazynId">ID magazynu (domyślnie 1) do odczytania stanów magazynowych.</param>
        public List<ProductDto> GetProductsByIds(List<int> productsIds, int magazynId = 1)
        {
            if (productsIds == null || productsIds.Count == 0)
            {
                return new List<ProductDto>();
            }

            var products = new List<ProductDto>();

            if (PozycjaCennika < 1 || PozycjaCennika > 10)
            {
                PozycjaCennika = 1;
            }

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
                    ISNULL(c.tc_CenaNetto{PozycjaCennika}, 0)         AS CenaNetto,
                    ISNULL(c.tc_CenaBrutto{PozycjaCennika}, 0)        AS CenaBrutto,
                    ISNULL(v.vat_Stawka, 0)         AS StawkaVat,
                    ISNULL(c.tc_IdWaluta{PozycjaCennika}, 0)   AS Waluta,
                    ISNULL(s.st_Stan, 0)            AS StanMagazynowy,
                    ISNULL(t.tw_Masa, 0)            AS Masa,
                    ISNULL(t.tw_Objetosc, 0)        AS Objetosc,
                    ISNULL(t.tw_JednMiary, '')      AS JednostkaMiary,
                    LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 
                        ISNULL(t.tw_Symbol, '') + '|' +
                        ISNULL(t.tw_Nazwa, '') + '|' +
                        ISNULL(t.tw_Opis, '') + '|' +
                        ISNULL(CAST(t.tw_Charakter AS VARCHAR(MAX)), '') + '|' +
                        ISNULL(g.grt_Nazwa, '') + '|' +
                        ISNULL((
                            SELECT STRING_AGG(CAST(cht.cht_IdCecha AS VARCHAR(10)), ',')
                            FROM tw_CechaTw cht
                            WHERE cht.cht_IdTowar = t.tw_Id
                        ), '') + '|' +
                        ISNULL(CAST(z.zd_Id AS VARCHAR(20)), '0') + '|' +
                        ISNULL(CAST(c.tc_CenaNetto{PozycjaCennika} AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(c.tc_CenaBrutto{PozycjaCennika} AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(v.vat_Stawka AS VARCHAR(20)), '0') + '|' +
                        ISNULL(CAST(c.tc_IdWaluta{PozycjaCennika} AS VARCHAR(10)), '0') + '|' +
                        ISNULL(CAST(s.st_Stan AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(t.tw_Masa AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(t.tw_Objetosc AS VARCHAR(30)), '0') + '|' +
                        ISNULL(t.tw_JednMiary, '')
                    ), 2)) AS RowHash
                FROM tw__Towar t
                LEFT JOIN sl_GrupaTw g ON t.tw_IdGrupa = g.grt_Id
                LEFT JOIN sl_StawkaVAT v ON t.tw_IdVatSp = v.vat_Id
                LEFT JOIN tw_Cena c ON t.tw_Id = c.tc_IdTowar
                LEFT JOIN tw_Stan s ON t.tw_Id = s.st_TowId AND s.st_MagId = @MagazynId
                LEFT JOIN tw_ZdjecieTw z ON t.tw_Id = z.zd_IdTowar AND z.zd_Glowne = 1
                WHERE t.tw_Zablokowany = 0 AND t.tw_Usuniety = 0 AND t.tw_SklepInternet = 1 AND t.tw_Id IN ({string.Join(",", productsIds)});";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@MagazynId", magazynId);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(MapProductFromReader(reader));
                    }
                }
            }

            return products;
        }

        /// <summary>
        /// Pobiera listę hashy dla wszystkich towarów.
        /// </summary>
        /// <param name="magazynId">ID magazynu (domyślnie 1) do odczytania stanów magazynowych.</param>
        public Dictionary<int, string> GetAllProductHashes(int magazynId = 1)
        {
            if (PozycjaCennika < 1 || PozycjaCennika > 10)
            {
                PozycjaCennika = 1;
            }

            var hashes = new Dictionary<int, string>();

            // SQL
            string sqlQuery = $@"
                SELECT 
                    t.tw_Id AS Id,
                    LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 
                        ISNULL(t.tw_Symbol, '') + '|' +
                        ISNULL(t.tw_Nazwa, '') + '|' +
                        ISNULL(t.tw_Opis, '') + '|' +
                        ISNULL(CAST(t.tw_Charakter AS VARCHAR(MAX)), '') + '|' +
                        ISNULL(g.grt_Nazwa, '') + '|' +
                        ISNULL((
                            SELECT STRING_AGG(CAST(cht.cht_IdCecha AS VARCHAR(10)), ',')
                            FROM tw_CechaTw cht
                            WHERE cht.cht_IdTowar = t.tw_Id
                        ), '') + '|' +
                        ISNULL(CAST(z.zd_Id AS VARCHAR(20)), '0') + '|' +
                        ISNULL(CAST(c.tc_CenaNetto{PozycjaCennika} AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(c.tc_CenaBrutto{PozycjaCennika} AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(v.vat_Stawka AS VARCHAR(20)), '0') + '|' +
                        ISNULL(CAST(c.tc_IdWaluta{PozycjaCennika} AS VARCHAR(10)), '0') + '|' +
                        ISNULL(CAST(s.st_Stan AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(t.tw_Masa AS VARCHAR(30)), '0') + '|' +
                        ISNULL(CAST(t.tw_Objetosc AS VARCHAR(30)), '0') + '|' +
                        ISNULL(t.tw_JednMiary, '')
                    ), 2)) AS RowHash
                FROM tw__Towar t
                LEFT JOIN sl_GrupaTw g ON t.tw_IdGrupa = g.grt_Id
                LEFT JOIN sl_StawkaVAT v ON t.tw_IdVatSp = v.vat_Id
                LEFT JOIN tw_Cena c ON t.tw_Id = c.tc_IdTowar
                LEFT JOIN tw_Stan s ON t.tw_Id = s.st_TowId AND s.st_MagId = @MagazynId
                LEFT JOIN tw_ZdjecieTw z ON t.tw_Id = z.zd_IdTowar AND z.zd_Glowne = 1
                WHERE t.tw_Zablokowany = 0 
                  AND t.tw_Usuniety = 0 
                  AND t.tw_SklepInternet = 1;";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sqlQuery, connection))
            {
                command.Parameters.AddWithValue("@MagazynId", magazynId);
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string hash = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                        hashes[id] = hash;
                    }
                }
            }

            return hashes;
        }

        // Prywatne metody pomocnicze
        private ProductDto MapProductFromReader(SqlDataReader reader)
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
                Cechy = ParseCechy(reader["Cechy"]),
                Zdjecie = GetBase64Image(reader["ZdjecieBytes"]),
                Checksum = reader["RowHash"]?.ToString() ?? string.Empty,
            };

            return product;
        }

        private List<string> ParseCechy(object cechyObj)
        {
            if (cechyObj == DBNull.Value || cechyObj == null)
            {
                return new List<string>();
            }

            string rawCechy = cechyObj.ToString() ?? string.Empty;
            return rawCechy.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        private string GetBase64Image(object zdjecieObj)
        {
            if (zdjecieObj == DBNull.Value || zdjecieObj == null)
            {
                return null;
            }

            byte[] photoBytes = (byte[])zdjecieObj;
            return Convert.ToBase64String(photoBytes);
        }
    }
}
