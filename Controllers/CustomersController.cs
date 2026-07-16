using Microsoft.AspNetCore.Mvc;
using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Services;

namespace CustomerCRUDproject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<CustomerReadDto>> GetAll()
        {
            var customers = _customerService.GetAllCustomers();
            return Ok(customers);
        }
    

        [HttpGet("{id}")]
        public ActionResult<CustomerReadDto> GetById(int id)
        {
            var customer = _customerService.GetCustomerById(id);

            if (customer == null)
            {
                return NotFound(new { message = $"Customer with ID {id} not found." });
            }

            return Ok(customer);
        }

        [HttpPost]
        public ActionResult<CustomerReadDto> Create([FromBody] CustomerCreateUpdateDto newCustomerDto)
        {
            var createdCustomer = _customerService.CreateCustomer(newCustomerDto);

            return CreatedAtAction(nameof(GetById), new { id = createdCustomer.Id }, createdCustomer);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CustomerCreateUpdateDto updatedCustomerDto)
        {
            var result = _customerService.UpdateCustomer(id, updatedCustomerDto);

            if (result == null)
            {
                return NotFound(new { message = $"Customer with ID {id} not found." });
            }

            return NoContent();
        }

        [HttpPatch("{id}")]
        public IActionResult Patch(int id, [FromBody] CustomerCreateUpdateDto patchCustomerDto)
        {
            var result = _customerService.PatchCustomer(id, patchCustomerDto);

            if (result == null)
            {
                return NotFound(new { message = $"Customer with ID {id} not found." });
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _customerService.DeleteCustomer(id);

            if (!deleted)
            {
                return NotFound(new { message = $"Customer with ID {id} not found." });
            }

            return NoContent();
        }
    }
}