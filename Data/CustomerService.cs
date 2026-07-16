using Microsoft.EntityFrameworkCore;
using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CustomerCRUDproject.Services;

namespace CustomerCRUDproject.Data
{
    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CustomerReadDto>> GetAllCustomers()
        {
            var customers = await _context.Customers.Where(c => !c.IsDeleted).ToListAsync();

            return customers.Select(c => new CustomerReadDto
            {
                Id = c.Id,
                Name = c.FullName,
                Email = c.Email,
                PhoneNumber = c.ContactNumber,
                Status = c.Status
            }).ToList();
        }

        public async Task<CustomerReadDto?> GetCustomerById(int id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (customer == null) return null;

            return new CustomerReadDto
            {
                Id = customer.Id,
                Name = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.ContactNumber,
                Status = customer.Status
            };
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

            await _context.Customers.AddAsync(newCustomer);
            _context.SaveChanges();

            return new CustomerReadDto
            {
                Id = newCustomer.Id,
                Name = newCustomer.FullName,
                Email = newCustomer.Email,
                PhoneNumber = newCustomer.ContactNumber,
                Status = newCustomer.Status
            };
        }

        public async Task<CustomerReadDto?> UpdateCustomer(int id, CustomerCreateUpdateDto dto)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (customer == null) return null;

            customer.FullName = dto.Name;
            customer.Email = dto.Email;
            customer.ContactNumber = dto.PhoneNumber;
            customer.Status = dto.Status;
            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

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

            if (customer == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.Name)) customer.FullName = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Email)) customer.Email = dto.Email;
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber)) customer.ContactNumber = dto.PhoneNumber;

            customer.Status = dto.Status;
            customer.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new CustomerReadDto
            {
                Id = customer.Id,
                Name = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.ContactNumber,
                Status = customer.Status
            };
        }

        public bool DeleteCustomer(int id)
        {
            var customer = _context.Customers
                .FirstOrDefault(c => c.Id == id && !c.IsDeleted);

            if (customer == null) return false;

            customer.IsDeleted = true;
            customer.UpdatedAt = DateTime.UtcNow;

            _context.SaveChanges();
            return true;
        }
    }
}