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
    //helper method
    private FacilityDto createFacilityDto(int id, String name)
    {
        var facilityDto = new FacilityDto
        {
            FacilityId = id,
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
}