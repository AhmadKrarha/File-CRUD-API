using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Models;
using CustomerCRUDproject.Repositories;

namespace CustomerCRUDproject.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly CustomerRepository _repository;

        public CustomerService(CustomerRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<CustomerReadDto> GetAllCustomers()
        {
            var customers = _repository.GetAllCustomers();


            return customers.Select(c => new CustomerReadDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                PhoneNumber = c.PhoneNumber,
                IsActive = c.IsActive
            });
        }

        public CustomerReadDto? GetCustomerById(int id)
        {
            var customer = _repository.GetAllCustomers().FirstOrDefault(c => c.Id == id);
            if (customer == null) return null;

            return new CustomerReadDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                IsActive = customer.IsActive
            };
        }

        public CustomerReadDto CreateCustomer(CustomerCreateUpdateDto dto)
        {
            var customers = _repository.GetAllCustomers();

            var newId = customers.Any() ? customers.Max(c => c.Id) + 1 : 1;

            var newCustomer = new Customer
            {
                Id = newId,
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                IsActive = dto.IsActive
            };

            customers.Add(newCustomer);
            _repository.SaveAllCustomers(customers);

            return new CustomerReadDto
            {
                Id = newCustomer.Id,
                Name = newCustomer.Name,
                Email = newCustomer.Email,
                PhoneNumber = newCustomer.PhoneNumber,
                IsActive = newCustomer.IsActive
            };
        }

        public CustomerReadDto? UpdateCustomer(int id, CustomerCreateUpdateDto dto)
        {
            var customers = _repository.GetAllCustomers();
            var customer = customers.FirstOrDefault(c => c.Id == id);
            if (customer == null) return null;

            customer.Name = dto.Name;
            customer.Email = dto.Email;
            customer.PhoneNumber = dto.PhoneNumber;
            customer.IsActive = dto.IsActive;

            _repository.SaveAllCustomers(customers);

            return new CustomerReadDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                IsActive = customer.IsActive
            };
        }

        public CustomerReadDto? PatchCustomer(int id, CustomerCreateUpdateDto dto)
        {
            var customers = _repository.GetAllCustomers();
            var customer = customers.FirstOrDefault(c => c.Id == id);
            if (customer == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.Name)) customer.Name = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Email)) customer.Email = dto.Email;
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber)) customer.PhoneNumber = dto.PhoneNumber;

            customer.IsActive = dto.IsActive;

            _repository.SaveAllCustomers(customers);

            return new CustomerReadDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                IsActive = customer.IsActive
            };
        }

        public bool DeleteCustomer(int id)
        {
            var customers = _repository.GetAllCustomers();
            var customer = customers.FirstOrDefault(c => c.Id == id);
            if (customer == null) return false;

            customers.Remove(customer);
            _repository.SaveAllCustomers(customers);
            return true;
        }
    }
}