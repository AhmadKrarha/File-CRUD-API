using Microsoft.AspNetCore.Mvc;
using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Services;
using System.Security.AccessControl;
using Microsoft.Extensions.Logging;
using Serilog.Core;

namespace CustomerCRUDproject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly ILogger<CustomersController> _logger;

        public CustomersController(ICustomerService customerService, ILogger<CustomersController> logger)
        {
            _customerService = customerService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerReadDto>>> GetAll()
        {
            _logger.LogInformation("Retrieving all customers.");
            var customers = await _customerService.GetAllCustomers();

            _logger.LogInformation("Retrieved all customers successfully.");
            return Ok(customers);
        }
    

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerReadDto>> GetById(int id)
        {
            var customer = await _customerService.GetCustomerById(id);

            if (customer == null)
            {
                return NotFound(new { message = $"Customer with ID {id} not found." });
            }

            return Ok(customer);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerReadDto>> Create([FromBody] CustomerCreateUpdateDto newCustomerDto)
        {
            _logger.BeginScope("Creating a new customer with name: {CustomerName}", newCustomerDto.Name);
            var createdCustomer = await _customerService.CreateCustomer(newCustomerDto);
            _logger.LogInformation("Customer created successfully with ID: {CustomerId}", createdCustomer.Id);
            return CreatedAtAction(nameof(GetById), new { id = createdCustomer.Id }, createdCustomer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerCreateUpdateDto updatedCustomerDto)
        {
            var result = await _customerService.UpdateCustomer(id, updatedCustomerDto);

            if (result == null)
            {
                _logger.LogWarning("Attempted to update customer with ID {CustomerId}, but it was not found.", id);
                return NotFound(new { message = $"Customer with ID {id} not found." });
            }

            _logger.LogInformation("Customer with ID {CustomerId} updated successfully.", id);
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, [FromBody] CustomerCreateUpdateDto patchCustomerDto)
        {
            var result = await _customerService.PatchCustomer(id, patchCustomerDto);

            if (result == null)
            {
                _logger.LogWarning("Attempted to patch customer with ID {CustomerId}, but it was not found.", id);
                return NotFound(new { message = $"Customer with ID {id} not found." });
            }
            _logger.LogInformation("Customer with ID {CustomerId} patched successfully.", id);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _customerService.DeleteCustomer(id);

            if (!deleted)
            {
                _logger.LogWarning("Attempted to delete customer with ID {CustomerId}, but it was not found.", id);
                return NotFound(new { message = $"Customer with ID {id} not found." });
            }
            _logger.LogInformation("Customer with ID {CustomerId} deleted successfully.", id);
            return NoContent();
        }
    }
}