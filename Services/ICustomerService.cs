using CustomerCRUDproject.DTOs;

namespace CustomerCRUDproject.Services
{
    public interface ICustomerService
    {
        IEnumerable<CustomerReadDto> GetAllCustomers();
        CustomerReadDto? GetCustomerById(int id);
        CustomerReadDto CreateCustomer(CustomerCreateUpdateDto dto);
        CustomerReadDto? UpdateCustomer(int id, CustomerCreateUpdateDto dto);
        CustomerReadDto? PatchCustomer(int id, CustomerCreateUpdateDto dto);
        bool DeleteCustomer(int id);
    }
}
