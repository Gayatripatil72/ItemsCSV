using ItemCSV.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using System.Data;
using WebAssignment.DataAccess;

namespace ItemCSV.Repository

{
    public class ItemRepository
    {
        private readonly DBHelper _db;

        public ItemRepository(IConfiguration config)
        {
            _db = new DBHelper(config);
        }

        //Fetch All Items
        public List<Item> GetAllItems()
        {
            List<Item> items = new List<Item>();

            try
            {
                using (var conn = _db.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("GetAllCSVItems", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        items.Add(new Item
                        {
                            Id = Convert.ToInt32(row["Id"]),
                            Name = row["Name"].ToString(),
                            Description = row["Description"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // You can log error here
                throw new Exception("Error fetching items: " + ex.Message);
            }

            return items;
        }
        //Insert Item For CSV File 

        public void InsertItems(List<Item> items)
        {
            try
            {
                using (var conn = _db.GetConnection())
                {
                    conn.Open();

                    foreach (var item in items)
                    {
                        using var cmd = new SqlCommand("InserOrUpdatetItemCSV", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("Id",item.Id);
                        cmd.Parameters.AddWithValue("@Name", item.Name);
                        cmd.Parameters.AddWithValue("@description", item.Description);


                        try
                        {
                            cmd.ExecuteNonQuery();
                        }
                        catch (SqlException ex)
                        {
                            if (ex.Message.Contains("Record already exists"))
                            {
                                Console.WriteLine($"Duplicate found: {item.Name} - Skipped");
                            }
                            else
                            {
                                throw; // Rethrow other SQL errors
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting items from CSV: " + ex.Message);
            }
            
           

        }
    }
}