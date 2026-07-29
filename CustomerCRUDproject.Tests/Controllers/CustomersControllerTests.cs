using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using CustomerCRUDproject.Controllers;
using CustomerCRUDproject.DTOs;
using CustomerCRUDproject.Services;

namespace CustomerCRUDproject.Tests.Controllers
{
    public class CustomersControllerTests
    {
        // These are the Mocks (fakes) we will pass into the controller.
        private readonly Mock<ICustomerService> _mockCustomerService;
        private readonly Mock<ILogger<CustomersController>> _mockLogger;
        private readonly CustomersController _controller;

        public CustomersControllerTests()
        {
            // 1. Arrange - Setup the Mocks before each test runs
            _mockCustomerService = new Mock<ICustomerService>();
            _mockLogger = new Mock<ILogger<CustomersController>>();

            // Create the controller using our mocked dependencies
            _controller = new CustomersController(_mockCustomerService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkResult_WithListOfCustomers()
        {
            // Arrange
            var expectedCustomers = new List<CustomerReadDto>
            {
                new CustomerReadDto { Id = 1, Name = "Alice", Email = "alice@test.com" },
                new CustomerReadDto { Id = 2, Name = "Bob", Email = "bob@test.com" }
            };

            // Tell the fake service to return our expected list when GetAllCustomers is called
            _mockCustomerService.Setup(service => service.GetAllCustomers())
                                .ReturnsAsync(expectedCustomers);

            // Act
            var result = await _controller.GetAll();

            // Assert
            // We check that the result is an OkObjectResult (Status Code 200)
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            // We check that the value inside the 200 OK is our list of customers
            var actualCustomers = Assert.IsAssignableFrom<IEnumerable<CustomerReadDto>>(okResult.Value);
            
            Assert.Equal(2, (actualCustomers as List<CustomerReadDto>).Count);
        }

        [Fact]
        public async Task GetById_ReturnsOkResult_WhenCustomerExists()
        {
            // Arrange
            var customerId = 1;
            var expectedCustomer = new CustomerReadDto { Id = customerId, Name = "Alice" };

            _mockCustomerService.Setup(service => service.GetCustomerById(customerId))
                                .ReturnsAsync(expectedCustomer);

            // Act
            var result = await _controller.GetById(customerId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var actualCustomer = Assert.IsType<CustomerReadDto>(okResult.Value);
            Assert.Equal(customerId, actualCustomer.Id);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenCustomerDoesNotExist()
        {
            // Arrange
            var customerId = 99;
            // Tell the mock to return null, simulating a non-existent customer
            _mockCustomerService.Setup(service => service.GetCustomerById(customerId))
                                .ReturnsAsync((CustomerReadDto)null);

            // Act
            var result = await _controller.GetById(customerId);

            // Assert
            // The result should be a NotFoundObjectResult (Status Code 404)
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WhenSuccessful()
        {
            // Arrange
            var createDto = new CustomerCreateUpdateDto { Name = "Charlie", Email = "charlie@test.com" };
            var createdCustomer = new CustomerReadDto { Id = 3, Name = "Charlie", Email = "charlie@test.com" };

            // We mock the CreateCustomer method to return our newly created customer
            _mockCustomerService.Setup(service => service.CreateCustomer(createDto))
                                .ReturnsAsync(createdCustomer);

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            // It should return 201 CreatedAtAction
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            
            // Check that it points to the "GetById" action
            Assert.Equal(nameof(CustomersController.GetById), createdAtActionResult.ActionName);
            
            // Check that the returned value is our created customer
            var actualCustomer = Assert.IsType<CustomerReadDto>(createdAtActionResult.Value);
            Assert.Equal(createdCustomer.Id, actualCustomer.Id);
        }
    }
}
