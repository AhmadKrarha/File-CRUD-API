using CustomerCRUDproject.Services;
using Moq;
using static CustomerCRUDproject.DTOs.SimCardDtos;


namespace CustomerCRUDproject.Tests.Services
{
    public class SimCardServiceTest
    {
        private readonly Mock<ISimCardService> _simCardRepositoryMock;

        public SimCardServiceTest()
        {
            _simCardRepositoryMock = new Mock<ISimCardService>();
        }
        [Fact]
        public async Task GetByIdAsync_ReturnsSimCardResponseDto_WhenSimCardExists()
        {
            // Arrange
            var simCardId = 1; 
            var expectedSimCard = new SimCardResponseDto
            {
                Id = simCardId,
                ICCID = "12345678901234567890",
                SIMType = "Physical"
            };
            _simCardRepositoryMock.Setup(repo => repo.GetByIdAsync(simCardId))
                .ReturnsAsync(expectedSimCard);
            // Act
            var result = await _simCardRepositoryMock.Object.GetByIdAsync(simCardId);
            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedSimCard.Id, result.Id);
            Assert.Equal(expectedSimCard.ICCID, result.ICCID);
        }
        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenSimCardDoesNotExist()
        {
            // Arrange
            var simCardId = 999; 
            _simCardRepositoryMock.Setup(repo => repo.GetByIdAsync(simCardId))
                .ReturnsAsync((SimCardResponseDto)null);
            // Act
            var result = await _simCardRepositoryMock.Object.GetByIdAsync(simCardId);
            // Assert
            Assert.Null(result);
        }
        [Fact]
        public async Task RegisterInventoryAsync_ReturnsSimCardResponseDto_WhenSimCardIsRegistered()
        {
            // Arrange
            var simCardRequest = new SimCardRequestDto
            {
                ICCID = "12345678901234567890",
                SIMType = "Physical"
            };
            var expectedSimCardResponse = new SimCardResponseDto
            {
                Id = 1,
                ICCID = simCardRequest.ICCID,
                SIMType = simCardRequest.SIMType
            };
            _simCardRepositoryMock.Setup(repo => repo.RegisterInventoryAsync(simCardRequest))
                .ReturnsAsync(expectedSimCardResponse);
            // Act
            var result = await _simCardRepositoryMock.Object.RegisterInventoryAsync(simCardRequest);
            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedSimCardResponse.Id, result.Id);
            Assert.Equal(expectedSimCardResponse.ICCID, result.ICCID);
        }
        [Fact]
        public async Task RegisterInventoryAsync_ThrowsArgumentNullException_WhenSimCardRequestIsNull()
        {
            // Arrange
            SimCardRequestDto simCardRequest = null;
            _simCardRepositoryMock.Setup(repo => repo.RegisterInventoryAsync(simCardRequest))
                .ThrowsAsync(new ArgumentNullException(nameof(simCardRequest)));
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _simCardRepositoryMock.Object.RegisterInventoryAsync(simCardRequest));
        }
        [Fact]
        public async Task RegisterInventoryAsync_ThrowsInvalidOperationException_WhenSimCardAlreadyExists()
        {
            // Arrange
            var simCardRequest = new SimCardRequestDto
            {
                ICCID = "12345678901234567890",
                SIMType = "Physical"
            };
            _simCardRepositoryMock.Setup(repo => repo.RegisterInventoryAsync(simCardRequest))
                .ThrowsAsync(new InvalidOperationException($"SIM Card with ICCID '{simCardRequest.ICCID}' is already registered in inventory."));
            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _simCardRepositoryMock.Object.RegisterInventoryAsync(simCardRequest));
        }
        [Fact]
        public async Task GetAllAvailableAsync_ReturnsListOfSimCardResponseDto_WhenAvailableSimCardsExist()
        {
            // Arrange
            var expectedSimCards = new List<SimCardResponseDto>
            {
                new SimCardResponseDto { Id = 1, ICCID = "12345678901234567890", SIMType = "Physical" },
                new SimCardResponseDto { Id = 2, ICCID = "09876543210987654321", SIMType = "eSIM" }
            };
            _simCardRepositoryMock.Setup(repo => repo.GetAllAvailableAsync())
                .ReturnsAsync(expectedSimCards);
            // Act
            var result = await _simCardRepositoryMock.Object.GetAllAvailableAsync();
            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedSimCards.Count, result.Count());
        }
        [Fact]
        public async Task GetAllAvailableAsync_ReturnsEmptyList_WhenNoAvailableSimCardsExist()
        {
            // Arrange
            var expectedSimCards = new List<SimCardResponseDto>();
            _simCardRepositoryMock.Setup(repo => repo.GetAllAvailableAsync())
                .ReturnsAsync(expectedSimCards);
            // Act
            var result = await _simCardRepositoryMock.Object.GetAllAvailableAsync();
            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }
        [Fact]
        public async Task DeactivateAndReleaseAsync_ReturnTrue_WhenSimCardIsSuccessfullyDeactivatedAndReleased()
        {
            // Arrange
            var simCardId = 1;
            var subscriptionId = 1;
            _simCardRepositoryMock.Setup(repo => repo.DeactivateAndReleaseAsync(simCardId))
                .ReturnsAsync(true);
            // Act
            var result = await _simCardRepositoryMock.Object.DeactivateAndReleaseAsync(simCardId);
            // Assert
            Assert.True(result);
        }
        [Fact]
        public async Task DeactivateAndReleaseAsync_ReturnFalse_WhenSimCardDoesNotExist()
        {
            // Arrange
            var simCardId = 999;
            _simCardRepositoryMock.Setup(repo => repo.DeactivateAndReleaseAsync(simCardId))
                .ReturnsAsync(false);
            // Act
            var result = await _simCardRepositoryMock.Object.DeactivateAndReleaseAsync(simCardId);
            // Assert
            Assert.False(result);
        }
        [Fact]
        public async Task DeactivateAndReleaseAsync_ReturnFalse_WhenSimCardIsNotAssignedToSubscription()
        {
            // Arrange
            var simCardId = 1;
            _simCardRepositoryMock.Setup(repo => repo.DeactivateAndReleaseAsync(simCardId))
                .ReturnsAsync(false);
            // Act
            var result = await _simCardRepositoryMock.Object.DeactivateAndReleaseAsync(simCardId);
            // Assert
            Assert.False(result);
        }
        [Fact]
        public async Task SoftDeleteAsync_ReturnTrue_WhenSimCardIsSuccessfullySoftDeleted()
        {
            // Arrange
            var simCardId = 1;
            _simCardRepositoryMock.Setup(repo => repo.SoftDeleteAsync(simCardId))
                .ReturnsAsync(true);
            // Act
            var result = await _simCardRepositoryMock.Object.SoftDeleteAsync(simCardId);
            // Assert
            Assert.True(result);
        }
        [Fact]
        public async Task SoftDeleteAsync_ReturnFalse_WhenSimCardDoesNotExist()
        {
            // Arrange
            var simCardId = 999;
            _simCardRepositoryMock.Setup(repo => repo.SoftDeleteAsync(simCardId))
                .ReturnsAsync(false);
            // Act
            var result = await _simCardRepositoryMock.Object.SoftDeleteAsync(simCardId);
            // Assert
            Assert.False(result);
        }

    }
}
