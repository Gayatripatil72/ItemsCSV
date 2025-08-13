namespace ItemCSV.Models
{
    public class CsvInsertResult
    {
        public int InsertedCount { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
