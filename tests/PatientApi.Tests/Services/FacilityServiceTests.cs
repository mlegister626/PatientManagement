using Moq;
using PatientApi.Dtos;
using PatientApi.Entities;
using PatientApi.Exceptions;
using PatientApi.Repositories;
using PatientApi.Services;

namespace PatientApi.Tests.Services;

public class FacilityServiceTests
{
    private readonly Mock<IFacilityRepository> _facilityRepository;
    private readonly FacilityService _sut;

    public FacilityServiceTests()
    {
        _facilityRepository = new Mock<IFacilityRepository>();
        _sut = new FacilityService(_facilityRepository.Object);
    }

    // Test data helpers: each name says exactly what it returns.
    private static Facility createFacility(int id, string name)
    {
        return new Facility
        {
            FacilityId = id,
            Name = name
        };
    }

    private static CreateFacilityDto createCreateFacilityDto(string name)
    {
        return new CreateFacilityDto
        {
            Name = name
        };
    }

    private static UpdateFacilityDto createUpdateFacilityDto(string name)
    {
        return new UpdateFacilityDto
        {
            Name = name
        };
    }

    // ---------- GetByIdAsync ----------

    [Fact]
    public async Task GetFacilityById_WhenExists_ReturnsFacilityDto()
    {
        // Arrange
        var facility = createFacility(1, "North Wing");
        _facilityRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(facility);

        // Act
        var result = await _sut.GetByIdAsync(1);

        // Assert (expected value first, actual second)
        Assert.NotNull(result);
        Assert.Equal(1, result!.FacilityId);
        Assert.Equal("North Wing", result.Name);
    }

    [Fact]
    public async Task GetFacilityById_WhenMissing_ThrowsNotFoundException()
    {
        // Arrange
        _facilityRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Facility?)null);

        // Act + Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(99));
    }

    // ---------- ListFacilitiesAsync ----------

    [Fact]
    public async Task ListFacilities_WhenFacilitiesExist_ReturnsAllFacilities()
    {
        // Arrange
        var facilities = new List<Facility>
        {
            createFacility(1, "North Wing"),
            createFacility(2, "South Wing")
        };
        _facilityRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(facilities);

        // Act
        var result = await _sut.ListFacilitiesAsync();

        // Assert
        Assert.Equal(new[] { 1, 2 }, result.Select(f => f.FacilityId));
        Assert.Equal(new[] { "North Wing", "South Wing" }, result.Select(f => f.Name));
    }

    [Fact]
    public async Task ListFacilities_WhenNoneExist_ReturnsEmptyList()
    {
        // Arrange: EF returns an empty list, never null
        _facilityRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Facility>());

        // Act
        var result = await _sut.ListFacilitiesAsync();

        // Assert
        Assert.Empty(result);
    }

    // ---------- CreateFacilityAsync ----------

    [Fact]
    public async Task CreateFacility_WhenValid_PassesDtoToRepositoryAndReturnsSavedFacility()
    {
        // Arrange: the repository "saves" it and the database assigns id 7
        var dto = createCreateFacilityDto("North Wing");
        var saved = createFacility(7, "North Wing");
        _facilityRepository.Setup(r => r.AddAsync(It.IsAny<Facility>())).ReturnsAsync(saved);

        // Act
        var result = await _sut.CreateFacilityAsync(dto);

        // Assert: the service sent the DTO's name and left the id for the database
        _facilityRepository.Verify(
            r => r.AddAsync(It.Is<Facility>(f =>
                f.FacilityId == 0 &&
                f.Name == "North Wing")),
            Times.Once);

        // ...and returned what the repository gave back
        Assert.NotNull(result);
        Assert.Equal(7, result.FacilityId);
        Assert.Equal("North Wing", result.Name);
    }

    // ---------- UpdateFacilityAsync ----------

    [Fact]
    public async Task UpdateFacility_WhenMissing_ThrowsNotFoundAndDoesNotUpdate()
    {
        // Arrange
        _facilityRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Facility?)null);
        var dto = createUpdateFacilityDto("New Name");

        // Act + Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdateFacilityAsync(99, dto));

        _facilityRepository.Verify(r => r.UpdateAsync(It.IsAny<Facility>()), Times.Never());
    }

    [Fact]
    public async Task UpdateFacility_WhenValid_SavesNewNameAndReturnsUpdatedFacility()
    {
        // Arrange: two DIFFERENT names, so the test can tell whether an update happened
        var existing = createFacility(1, "Old Name");
        var afterUpdate = createFacility(1, "New Name");
        var dto = createUpdateFacilityDto("New Name");

        // The service calls GetByIdAsync twice: once to check it exists, once to re-read it.
        _facilityRepository.SetupSequence(r => r.GetByIdAsync(1))
            .ReturnsAsync(existing)
            .ReturnsAsync(afterUpdate);
        _facilityRepository.Setup(r => r.UpdateAsync(It.IsAny<Facility>())).ReturnsAsync(true);

        // Act
        var result = await _sut.UpdateFacilityAsync(1, dto);

        // Assert: the repository received the route id and the NEW name
        _facilityRepository.Verify(
            r => r.UpdateAsync(It.Is<Facility>(f =>
                f.FacilityId == 1 &&
                f.Name == "New Name")),
            Times.Once);

        Assert.NotNull(result);
        Assert.Equal(1, result.FacilityId);
        Assert.Equal("New Name", result.Name);
    }

    // ---------- DeleteFacilityAsync ----------

    [Fact]
    public async Task DeleteFacility_WhenMissing_ThrowsNotFoundAndDoesNotDelete()
    {
        // Arrange
        _facilityRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Facility?)null);

        // Act + Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteFacilityAsync(99));

        _facilityRepository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public async Task DeleteFacility_WhenExists_DeletesAndReturnsTrue()
    {
        // Arrange
        _facilityRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(createFacility(1, "North Wing"));
        _facilityRepository.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

        // Act
        var result = await _sut.DeleteFacilityAsync(1);

        // Assert
        Assert.True(result);
        _facilityRepository.Verify(r => r.DeleteAsync(1), Times.Once());
    }

    // ---------- GetPatientsByFacilityIdAsync ----------

    [Fact]
    public async Task GetPatientsByFacilityId_WhenFacilityMissing_ThrowsNotFoundAndDoesNotQueryPatients()
    {
        // Arrange
        _facilityRepository.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);

        // Act + Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetPatientsByFacilityIdAsync(99));

        _facilityRepository.Verify(r => r.GetPatientsByFacilityIdAsync(It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public async Task GetPatientsByFacilityId_WhenFacilityHasPatients_ReturnsPatientDtos()
    {
        // Arrange
        var patients = new List<Patient>
        {
            new Patient { PatientId = 1, FirstName = "John", LastName = "Doe", DOB = new DateTime(1990, 1, 1), FacilityId = 1 },
            new Patient { PatientId = 2, FirstName = "Jane", LastName = "Smith", DOB = new DateTime(1995, 5, 5), FacilityId = 1 }
        };
        _facilityRepository.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _facilityRepository.Setup(r => r.GetPatientsByFacilityIdAsync(1)).ReturnsAsync(patients);

        // Act
        var result = await _sut.GetPatientsByFacilityIdAsync(1);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, p => p.PatientId == 1 && p.FirstName == "John" && p.LastName == "Doe");
        Assert.Contains(result, p => p.PatientId == 2 && p.FirstName == "Jane" && p.LastName == "Smith");
    }

    [Fact]
    public async Task GetPatientsByFacilityId_WhenFacilityHasNoPatients_ReturnsEmptyList()
    {
        // Arrange
        _facilityRepository.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _facilityRepository.Setup(r => r.GetPatientsByFacilityIdAsync(1)).ReturnsAsync(new List<Patient>());

        // Act
        var result = await _sut.GetPatientsByFacilityIdAsync(1);

        // Assert
        Assert.Empty(result);
    }
}
