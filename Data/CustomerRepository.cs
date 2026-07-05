using System.Text.Json;
using CustomerCRUDproject.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CustomerCRUDproject.Repositories
{
    public class CustomerRepository   
    {
        private readonly string _filePath = Path.Combine(Directory.GetCurrentDirectory(), "customers.json");

        public List<Customer> GetAllCustomers()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Customer>();
            }
            var jsonData = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(jsonData))
            {
                return new List<Customer>();
            }
            return JsonSerializer.Deserialize<List<Customer>>(jsonData) ?? new List<Customer>();
        }

        public void SaveAllCustomers(List<Customer> customers)
        {
            if (File.Exists(_filePath))
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var jsonData = JsonSerializer.Serialize(customers, options);
                File.WriteAllText(_filePath, jsonData);
            }
            else
                return;
        }
    }
}