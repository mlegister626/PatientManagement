using Docker.DotNet.Models;
using Moq;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Tls;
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
    //helper method
    private CreateFacilityDto createCreateFacilityDto(String name)
    {
        var facilityDto = new CreateFacilityDto
        {
            Name = name
        };

        return facilityDto;
    }
    //helper method
    private Facility createFacility(int id, String name)
    {
        var facility = new Facility
        {
            FacilityId = id,
            Name = name
        };

        return facility;
    }

    private Facility createFacilityDto(int id, String name)
    {
        var facility = new Facility
        {
            FacilityId = id,
            Name = name
        };

        return facility;
    }
    private UpdateFacilityDto createUpdateFacilityDto(String name)
    {
        var facilityDto = new UpdateFacilityDto
        {
            Name = name
        };

        return facilityDto;
    }
    [Fact]

    public async Task GetFaciltyById_WhenExists_ReturnsAFacilityDto()
    {
        //Arrange
        var facility = createFacility(1, "test");
        _facilityRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(facility);

        var result = await _sut.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(result.FacilityId, facility.FacilityId);
        Assert.Equal(result.Name, facility.Name);
    }
    [Fact]
    public async Task GetFacilityById_WhenInvalid_ThrowsFacilityNotFoundError()
    {
        _facilityRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Facility?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(99));
    }
    [Fact]
    public async Task GetAllFacilities_WhenExists_ReturnsAListOfFacilities()
    {
        var fac1 = createFacility(1, "Test1");
        var fac2 = createFacility(2, "Test2");

        var facList = new List<Facility>() { fac1, fac2 };
        _facilityRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(facList);

        var result = await _sut.ListFacilitiesAsync();

        Assert.Equal(new[] { 1, 2 }, result.Select(f => f.FacilityId));
    }
    [Fact]
    public async Task CreateFacility_WhenSuccessful_ReturnsFacilityDto()
    {
        var fac = createFacility(1, "test");
        var createCreateFacDto = createCreateFacilityDto("test");
        var facDto = createFacilityDto(1, "test");
        _facilityRepository.Setup(r => r.AddAsync(It.IsAny<Facility>())).ReturnsAsync(facDto);

        var result = await _sut.CreateFacilityAsync(createCreateFacDto);

        Assert.NotNull(result);
        Assert.Equal(fac.Name, result.Name);
        Assert.Equal(fac.FacilityId, result.FacilityId);
    }

    [Fact]
    public async Task UpdateFacility_WhenFacilityIdInvalid_ThrowNotFoundException()
    {

        _facilityRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Facility?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(99));
    }

    [Fact]
    public async Task UpdateFacility_WhenSuccessful_ReturnsFaciliityDto()
    {
        //get valid facility
        var updateFacDto = createUpdateFacilityDto("Test1");
        var facility = createFacility(1, "Test1");
        var facDto = createFacilityDto(1, "Test1");
        //create facility
        _facilityRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(facility);
        //updateRepository
        _facilityRepository.Setup(r => r.UpdateAsync(facility)).ReturnsAsync(true);
        //await
        var result = await _sut.UpdateFacilityAsync(1, updateFacDto);
        //verify
        _facilityRepository.Verify(
            r => r.UpdateAsync(It.Is<Facility>(f =>
             f.FacilityId == 1 && f.Name == "Test1")), Times.Once);
        //assert

        Assert.NotNull(result);
        Assert.Equal(facility.Name, result.Name);
        Assert.Equal("Test1", result.Name);
        Assert.Equal(1, result.FacilityId);
    }

    [Fact]
    public async Task DeleteFacility_WhenFacilityIdInvalid_ThrowNotFoundException()
    {
        _facilityRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Facility?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteFacilityAsync(99));
    }
    [Fact]
    public async Task DeleteFacility_WhenSuccessful_ReturnsTrue()
    {
        var facility = createFacility(1, "Test1");
        _facilityRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(facility);
        _facilityRepository.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _sut.DeleteFacilityAsync(1);

        Assert.True(result);
    }

    [Fact]
    public async Task GetPatientsByFacilityId_WhenFacilityIdInvalid_ThrowNotFoundException()
    {
        _facilityRepository.Setup(r => r.GetPatientsByFacilityIdAsync(99)).ReturnsAsync((ICollection<Patient>?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetPatientsByFacilityIdAsync(99));
    }

    [Fact]
    public async Task GetPatientsByFacilityId_WhenSuccessful_ReturnsListOfPatientDtos()
    {
        var patients = new List<Patient>
        {
            new Patient { PatientId = 1, FirstName = "John", LastName = "Doe", DOB = new DateTime(1990, 1, 1), FacilityId = 1 },
            new Patient { PatientId = 2, FirstName = "Jane", LastName = "Smith", DOB = new DateTime(1995, 5, 5), FacilityId = 1 }
        };

        _facilityRepository.Setup(r => r.GetPatientsByFacilityIdAsync(1)).ReturnsAsync(patients);

        var result = await _sut.GetPatientsByFacilityIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Contains(result, p => p.PatientId == 1 && p.FirstName == "John" && p.LastName == "Doe");
        Assert.Contains(result, p => p.PatientId == 2 && p.FirstName == "Jane" && p.LastName == "Smith");
    }
}