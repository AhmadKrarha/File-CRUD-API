using Microsoft.EntityFrameworkCore;
using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Models;
using CustomerCRUDproject.Services;
using CustomerCRUDproject.Messaging;

namespace CustomerCRUDproject.Data
{
    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CustomerService> _logger;
        private readonly IRabbitMqPublisher _publisher;

        public CustomerService(ApplicationDbContext context, ILogger<CustomerService> logger, IRabbitMqPublisher publisher)
        {
            _context = context;
            _logger = logger;
            _publisher = publisher;
        }

        public async Task<IEnumerable<CustomerReadDto>> GetAllCustomers()
        {
            var customers = await _context.Customers.Where(c => !c.IsDeleted).ToListAsync();
            _logger.LogInformation("Retrieved {Count} customers from the database.", customers.Count);

            var customerDtos = customers.Select(c => new CustomerReadDto
            {
                Id = c.Id,
                Name = c.FullName,
                Email = c.Email,
                PhoneNumber = c.ContactNumber,
                Status = c.Status
            }).ToList();

            _logger.LogInformation("Mapped {Count} customers to CustomerReadDto.", customers.Count);

            return customerDtos;
        }

        public async Task<CustomerReadDto?> GetCustomerById(int id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            _logger.LogInformation("Retrieved customer with ID {CustomerId} from the database.", id);

            if (customer == null)
            {
                _logger.LogWarning("Customer with ID {CustomerId} not found.", id);
                return null;
            }
          

            var CustmoerDto = new CustomerReadDto
            {
                Id = customer.Id,
                Name = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.ContactNumber,
                Status = customer.Status

            };
            _logger.LogInformation("Mapped customer with ID {CustomerId} to CustomerReadDto.", id);
            return CustmoerDto;
        }

        public async Task<CustomerReadDto> CreateCustomer(CustomerCreateUpdateDto dto)
        {
            var newCustomer = new Customer
            {
                FullName = dto.Name,
                Email = dto.Email,
                ContactNumber = dto.PhoneNumber,
                Status = dto.Status,
                CustomerSegment = "Consumer",
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };
            _logger.LogInformation("Creating a new customer with name: {CustomerName}", dto.Name);

            await _context.Customers.AddAsync(newCustomer);
            await _context.SaveChangesAsync();
            _logger.LogInformation("New customer created with ID: {CustomerId}", newCustomer.Id);

            try
            {
                _publisher.Publish(new CrmEventMessage
                {
                    Event = "CustomerCreated",
                    EntityType = "Customer",
                    EntityId = newCustomer.Id,
                    Data = new Dictionary<string, object>
                    {
                        { "Name", newCustomer.FullName },
                        { "Email", newCustomer.Email }
                    }
                }, "customer.created");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to publish CustomerCreated event for customer {CustomerId}", newCustomer.Id);
            }

            var CustomerDto = new CustomerReadDto
            {
                Id = newCustomer.Id,
                Name = newCustomer.FullName,
                Email = newCustomer.Email,
                PhoneNumber = newCustomer.ContactNumber,
                Status = newCustomer.Status
            };
            _logger.LogInformation("Mapped new customer with ID {CustomerId} to CustomerReadDto.", newCustomer.Id);
            return CustomerDto;
        }

        public async Task<CustomerReadDto?> UpdateCustomer(int id, CustomerCreateUpdateDto dto)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            _logger.LogInformation("Attempting to update customer with ID {CustomerId}.", id);

            if (customer == null)
            { _logger.LogWarning("Customer with ID {CustomerId} not found for update.", id);    
                return null;
            }
            customer.FullName = dto.Name;
            customer.Email = dto.Email;
            customer.ContactNumber = dto.PhoneNumber;
            customer.Status = dto.Status;
            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Customer with ID {CustomerId} updated successfully.", id);

            try
            {
                _publisher.Publish(new CrmEventMessage
                {
                    Event = "CustomerUpdated",
                    EntityType = "Customer",
                    EntityId = customer.Id
                }, "customer.updated");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to publish CustomerUpdated event for customer {CustomerId}", id);
            }
            return new CustomerReadDto
            {
                Id = customer.Id,
                Name = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.ContactNumber,
                Status = customer.Status
            };
        }

        public async Task<CustomerReadDto?> PatchCustomer(int id, CustomerCreateUpdateDto dto)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            _logger.LogInformation("Attempting to patch customer with ID {CustomerId}.", id);

            if (customer == null) {
                _logger.LogWarning("Customer with ID {CustomerId} not found for patching.", id);
                return null; }

            if (!string.IsNullOrWhiteSpace(dto.Name)) customer.FullName = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Email)) customer.Email = dto.Email;
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber)) customer.ContactNumber = dto.PhoneNumber;

            customer.Status = dto.Status;
            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Customer with ID {CustomerId} patched successfully.", id);

            try
            {
                _publisher.Publish(new CrmEventMessage
                {
                    Event = "CustomerUpdated",
                    EntityType = "Customer",
                    EntityId = customer.Id
                }, "customer.updated");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to publish CustomerUpdated event for customer {CustomerId}", id);
            }

            var CustomerDto = new CustomerReadDto
            {
                Id = customer.Id,
                Name = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.ContactNumber,
                Status = customer.Status
            };
            _logger.LogInformation("Mapped patched customer with ID {CustomerId} to CustomerReadDto.", id);
            return CustomerDto;
        }

        public async Task<bool> DeleteCustomer(int id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted); 
            _logger.LogInformation("Attempting to delete customer with ID {CustomerId}.", id);

            if (customer == null)
            {
                _logger.LogWarning("Customer with ID {CustomerId} not found for deletion.", id);
                return false;
            }

            customer.IsDeleted = true;
            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(); 
            _logger.LogInformation("Customer with ID {CustomerId} deleted successfully.", id);

            try
            {
                _publisher.Publish(new CrmEventMessage
                {
                    Event = "CustomerDeleted",
                    EntityType = "Customer",
                    EntityId = id
                }, "customer.deleted");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to publish CustomerDeleted event for customer {CustomerId}", id);
            }
            return true;
        }
    }
}