using CsvHelper;
using CsvHelper.Configuration;
using ItemCSV.Models;
using System.Globalization;

namespace ItemCSV.Services
    {
        public class CsvService

        {
            public List<Item> ReadItemsFromCsv(string filePath)
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    HeaderValidated = null,
                    BadDataFound = null
                };


                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, config);
                var records = csv.GetRecords<Item>().ToList();
                return records;
            }
        }
    }


