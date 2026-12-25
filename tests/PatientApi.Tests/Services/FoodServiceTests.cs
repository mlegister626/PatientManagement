using Moq;
using PatientApi.Entities;
using PatientApi.Exceptions;
using PatientApi.Repositories;

namespace PatientApi.Tests.Services;

public class FoodServiceTests
{
    private readonly Mock<IFoodRepository> _foodRepository;
    private readonly FoodService _sut;

    public FoodServiceTests()
    {
        _foodRepository = new Mock<IFoodRepository>();
        _sut = new FoodService(_foodRepository.Object);
    }

    // Test data helpers: each name says exactly what it returns.
    private static Food createFood(int id, string name, int calories)
    {
        return new Food
        {
            FoodId = id,
            Name = name,
            Calories = calories
        };
    }

    private static CreateFoodDto createCreateFoodDto(string name, int calories)
    {
        return new CreateFoodDto
        {
            Name = name,
            Calories = calories
        };
    }

    private static UpdateFoodDto createUpdateFoodDto(string name, int calories)
    {
        return new UpdateFoodDto
        {
            Name = name,
            Calories = calories
        };
    }
    [Fact]
    public async Task GetFoodByID_WhenExists_ReturnsFoodDto()
    {
        // Arrange
        var foodId = 1;
        var food = createFood(foodId, "Apple", 95);
        _foodRepository.Setup(repo => repo.GetFoodByIdAsync(foodId)).ReturnsAsync(food);

        // Act
        var result = await _sut.GetFoodAsync(foodId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(food.FoodId, result.Id);
        Assert.Equal(food.Name, result.Name);
        Assert.Equal(food.Calories, result.Calories);
    }

    [Fact]
    public async Task GetFoodByID_WhenMissing_ThrowsNotFoundException()
    {
        // Arrange
        var foodId = 1;
        _foodRepository.Setup(repo => repo.GetFoodByIdAsync(foodId)).ReturnsAsync((Food?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetFoodAsync(foodId));
    }
    [Fact]
    public async Task ListFoods_WhenFoodsExist_ReturnsAllFoods()
    {
        // Arrange
        var foods = new List<Food>
        {
            createFood(1, "Apple", 95),
            createFood(2, "Banana", 105)
        };
        _foodRepository.Setup(repo => repo.ListFoodsAsync()).ReturnsAsync(foods);

        // Act
        var result = await _sut.ListFoodsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(foods.Count, result.Count());
        foreach (var food in foods)
        {
            var dto = result.FirstOrDefault(f => f.Id == food.FoodId);
            Assert.NotNull(dto);
            Assert.Equal(food.Name, dto.Name);
            Assert.Equal(food.Calories, dto.Calories);
        }
    }

    [Fact]
    public async Task CreateFood_WhenValid_ReturnsFoodDtoWithId()
    {
        // Arrange
        var createFoodDto = createCreateFoodDto("Banana", 105);
        var foodEntity = new Food
        {
            FoodId = 1,
            Name = createFoodDto.Name,
            Calories = createFoodDto.Calories
        };
        _foodRepository.Setup(repo => repo.AddFoodAsync(It.IsAny<Food>()))
            .Callback<Food>(f => f.FoodId = foodEntity.FoodId) // Simulate setting the ID after saving
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.CreateFoodAsync(createFoodDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(foodEntity.FoodId, result.Id);
        Assert.Equal(foodEntity.Name, result.Name);
        Assert.Equal(foodEntity.Calories, result.Calories);
    }

    [Fact]
    public async Task UpdateFood_WhenMissing_ThrowsNotFoundException()
    {
        // Arrange
        var foodId = 1;
        var updateFoodDto = createUpdateFoodDto("UpdatedName", 200);
        _foodRepository.Setup(repo => repo.GetFoodByIdAsync(foodId)).ReturnsAsync((Food?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdateFoodAsync(foodId, updateFoodDto));
    }
    [Fact]
    public async Task UpdateFood_WhenValid_SavesNewValuesAndReturnsThem()
    {
        // Arrange
        var foodId = 1;
        var existingFood = createFood(foodId, "OldName", 100);
        var updateFoodDto = createUpdateFoodDto("NewName", 200);

        _foodRepository.Setup(repo => repo.GetFoodByIdAsync(foodId)).ReturnsAsync(existingFood);
        _foodRepository.Setup(repo => repo.UpdateFoodAsync(existingFood)).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.UpdateFoodAsync(foodId, updateFoodDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(foodId, result.Id);
        Assert.Equal(updateFoodDto.Name, result.Name);
        Assert.Equal(updateFoodDto.Calories, result.Calories);

        // Verify that the repository's Update method was called with the updated entity
        _foodRepository.Verify(repo => repo.UpdateFoodAsync(It.Is<Food>(f =>
            f.FoodId == foodId &&
            f.Name == updateFoodDto.Name &&
            f.Calories == updateFoodDto.Calories)), Times.Once);
    }

    [Fact]
    public async Task DeleteFood_WhenMissing_ThrowsNotFoundException()
    {
        // Arrange
        var foodId = 1;
        _foodRepository.Setup(repo => repo.GetFoodByIdAsync(foodId)).ReturnsAsync((Food?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteFoodAsync(foodId));
    }
    [Fact]
    public async Task DeleteFood_WhenExists_DeletesThatFood()
    {
        // Arrange
        var foodId = 1;
        var existingFood = createFood(foodId, "Apple", 95);
        _foodRepository.Setup(repo => repo.GetFoodByIdAsync(foodId)).ReturnsAsync(existingFood);
        _foodRepository.Setup(repo => repo.DeleteFoodAsync(existingFood)).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.DeleteFoodAsync(foodId);

        // Assert
        Assert.True(result);
        _foodRepository.Verify(repo => repo.DeleteFoodAsync(existingFood), Times.Once);
    }
}
