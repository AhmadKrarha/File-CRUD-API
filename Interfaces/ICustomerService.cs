using CustomerCRUDproject.Data;
using CustomerCRUDproject.DTOs;

namespace CustomerCRUDproject.Services
{
    public interface ICustomerService 
    {
        Task<IEnumerable<CustomerReadDto>> GetAllCustomers();
         Task<CustomerReadDto?> GetCustomerById(int id);
        Task<CustomerReadDto> CreateCustomer(CustomerCreateUpdateDto dto);
        Task<CustomerReadDto?> UpdateCustomer(int id, CustomerCreateUpdateDto dto);
        Task<CustomerReadDto?> PatchCustomer(int id, CustomerCreateUpdateDto dto);
        Task<bool> DeleteCustomer(int id);
    }
}
