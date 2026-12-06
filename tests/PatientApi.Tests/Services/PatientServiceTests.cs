using Moq;
using PatientApi.Dtos;
using PatientApi.Entities;
using PatientApi.Exceptions;
using PatientApi.Repositories;
using PatientApi.Services;

namespace PatientApi.Tests.Services;

public class PatientServiceTests
{
    private readonly Mock<IPatientRepository> _patientRepository;
    private readonly Mock<IFacilityRepository> _facilityRepository;
    private readonly PatientService _sut;

    public PatientServiceTests()
    {
        _patientRepository = new Mock<IPatientRepository>();
        _facilityRepository = new Mock<IFacilityRepository>();
        _sut = new PatientService(_patientRepository.Object, _facilityRepository.Object);
    }

    [Fact]
    public async Task GetPatientByIdAsync_WhenPatientExists_ReturnsMatchingDto()
    {
        // Arrange
        var patient = new Patient
        {
            PatientId = 1,
            FirstName = "Jane",
            LastName = "Doe",
            DOB = new DateTime(1950, 5, 14),
            FacilityId = 3
        };
        _patientRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(patient);

        // Act
        var result = await _sut.GetPatientByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result!.PatientId);
        Assert.Equal("Jane", result.FirstName);
        Assert.Equal("Doe", result.LastName);
        Assert.Equal(new DateTime(1950, 5, 14), result.DOB);
        Assert.Equal(3, result.FacilityId);

    }
    [Fact]
    public async Task GetPatientByIdAsync_WhenPatientMissing_ThrowsNotFoundException()
    {
        _patientRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Patient?)null);
        // Act + Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetPatientByIdAsync(99));
    }

    [Fact]
    public async Task GetAllPatientsAsync_WhenPatientsExists_ReturnsAllPatients()
    {
        //Arrange
        var patient = new Patient
        {
            PatientId = 1,
            FirstName = "Jane",
            LastName = "Doe",
            DOB = new DateTime(1950, 5, 14),
            FacilityId = 3
        };
        var patient2 = new Patient
        {
            PatientId = 2,
            FirstName = "John",
            LastName = "Doe",
            DOB = new DateTime(2000, 5, 14),
            FacilityId = 2
        };
        var patientList = new List<Patient>() { patient, patient2 };
        // Act
        _patientRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(patientList);

        var result = await _sut.GetAllPatientsAsync();
        //Assert
        Assert.Equal(new[] { 1, 2 }, result.Select(p => p.PatientId));

    }

    [Fact]
    public async Task GetAllPatientsAsync_WhenListEmpty_ReturnsEmptyList()
    {
        //arrange
        var patientList = new List<Patient>();
        _patientRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(patientList);
        //act
        var result = await _sut.GetAllPatientsAsync();
        //assert
        Assert.Empty(result);

    }

    [Fact]
    public async Task GetAllPatientsAsync_WhenRepositoryReturnsNull_ThrowsNotFoundException()
    {
        //Arrange
        _patientRepository.Setup(r => r.GetAllAsync()).ReturnsAsync((IEnumerable<Patient>?)null);
        // Act + Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetAllPatientsAsync());
    }

    [Fact]
    public async Task DeletePatientAsync_WhenPatientMissing_ThrowsNotFoundAndDoesNotDelete()
    {
        _patientRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Patient?)null);
        //arrange
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeletePatientAsync(99));
        //act + assert

        _patientRepository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public async Task DeletePatientAsync_WhenPatientExists_DeletesPatient()
    {
        //Arrange
        var patient = new Patient
        {
            PatientId = 1,
            FirstName = "Jane",
            LastName = "Doe",
            DOB = new DateTime(1950, 5, 14),
            FacilityId = 3
        };
        _patientRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(patient);
        _patientRepository.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
        //act
        var result = await _sut.DeletePatientAsync(1);
        //assert
        Assert.True(result);
        _patientRepository.Verify(r => r.DeleteAsync(1), Times.Once());

    }

    [Fact]
    public async Task CreatePatientAsync_WhenPatientCreated_AddsPatient()
    {
        //arrange
        var patientDto = new CreatePatientDto
        {
            FirstName = "John",
            LastName = "Doe",
            DOB = new DateTime(1950, 5, 14),
            FacilityId = 2
        };

        var patient = new Patient
        {
            PatientId = 1,
            FirstName = "John",
            LastName = "Doe",
            DOB = new DateTime(1950, 5, 14),
            FacilityId = 2
        };
        _facilityRepository.Setup(r => r.ExistsAsync(2)).ReturnsAsync(true);
        _patientRepository.Setup(r => r.AddAsync(It.IsAny<Patient>())).ReturnsAsync(patient);

        //act
        var result = await _sut.CreatePatientAsync(patientDto);

        _patientRepository.Verify(
        r => r.AddAsync(It.Is<Patient>(p =>
        p.PatientId == 0 &&
        p.FirstName == "John" &&
        p.LastName == "Doe" &&
        p.DOB == new DateTime(1950, 5, 14) &&
        p.FacilityId == 2)),
        Times.Once);

        //assert
        Assert.NotNull(result);
        Assert.Equal(1, result!.PatientId);
        Assert.Equal("John", result.FirstName);
        Assert.Equal("Doe", result.LastName);
        Assert.Equal(new DateTime(1950, 5, 14), result.DOB);
        Assert.Equal(2, result.FacilityId);
    }

    [Fact]
    public async Task CreatePatientAsync_WhenFacilityInvalid_ThrowsNotFoundException()
    {
        //arrange
        var patientDto = new CreatePatientDto
        {
            FirstName = "Jane",
            LastName = "Doe",
            DOB = new DateTime(1950, 5, 14),
            FacilityId = 3
        };

        _facilityRepository.Setup(fr => fr.ExistsAsync(3)).ReturnsAsync(false);
        //act + assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreatePatientAsync(patientDto));

        _patientRepository.Verify(r => r.AddAsync(It.IsAny<Patient>()), Times.Never());
    }

    [Fact]
    public async Task UpdatePatientAsync_WhenPatientMissing_ThrowsNotFoundAndDoesNotUpdate()
    {
        //arrange
        var patient = new UpdatePatientDto
        {
            FirstName = "firstname",
            LastName = "Lastname",
            DOB = new DateTime(1941, 10, 5),
            FacilityId = 3
        };
        _patientRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Patient?)null);
        //act+assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdatePatientAsync(99, patient));

        _patientRepository.Verify(r => r.UpdateAsync(It.IsAny<Patient>()), Times.Never());
        _facilityRepository.Verify(r => r.ExistsAsync(It.IsAny<int>()), Times.Never());

    }

    [Fact]
    public async Task UpdatePatientAsync_WhenFacilityMissing_ThrowsNotFoundAndDoesNotUpdate()
    {

        var patient = new Patient
        {
            PatientId = 1,
            FirstName = "Jane",
            LastName = "Doe",
            DOB = new DateTime(1950, 5, 14),
            FacilityId = 3
        };
        var updatePatientDto = new UpdatePatientDto
        {
            FirstName = "Jane",
            LastName = "Doe",
            DOB = new DateTime(1950, 5, 14),
            FacilityId = 2
        };
        _patientRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(patient);
        _facilityRepository.Setup(r => r.ExistsAsync(2)).ReturnsAsync(false);
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdatePatientAsync(1, updatePatientDto));

        _facilityRepository.Verify(r => r.ExistsAsync(2), Times.Once());
        _facilityRepository.Verify(r => r.ExistsAsync(3), Times.Never());
        _patientRepository.Verify(r => r.UpdateAsync(It.IsAny<Patient>()), Times.Never());

    }

    [Fact]
    public async Task UpdatePatientAsync_WhenValid_PassesRouteIdandDtoValuesToRepository()
    {
        var patient = new Patient
        {
            PatientId = 1,
            FirstName = "Jane",
            LastName = "Doe",
            DOB = new DateTime(1950, 5, 14),
            FacilityId = 3
        };
        var updatePatientDto = new UpdatePatientDto
        {
            FirstName = "John",
            LastName = "Doeh",
            DOB = new DateTime(1951, 5, 14),
            FacilityId = 4
        };
        _patientRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(patient);
        _facilityRepository.Setup(r => r.ExistsAsync(4)).ReturnsAsync(true);
        _patientRepository.Setup(r => r.UpdateAsync(It.IsAny<Patient>())).ReturnsAsync(true);

        var result = await _sut.UpdatePatientAsync(1, updatePatientDto);

        _patientRepository.Verify(
                r => r.UpdateAsync(It.Is<Patient>(p =>
                p.PatientId == 1 &&
                p.FirstName == "John" &&
                p.LastName == "Doeh" &&
                p.DOB == new DateTime(1951, 5, 14) &&
                p.FacilityId == 4)),
                Times.Once);
        //assert
        Assert.True(result);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UpdatePatientAsync_WhenValid_ReturnsRepositoryResult(bool repositoryResult)
    {
        var patient = new Patient
        {
            PatientId = 1,
            FirstName = "Jane",
            LastName = "Doe",
            DOB = new DateTime(1950, 5, 14),
            FacilityId = 3
        };
        var updatePatientDto = new UpdatePatientDto
        {
            FirstName = "John",
            LastName = "Doe",
            DOB = new DateTime(1950, 5, 14),
            FacilityId = 3
        };
        _patientRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(patient);
        _facilityRepository.Setup(r => r.ExistsAsync(3)).ReturnsAsync(true);
        _patientRepository.Setup(r => r.UpdateAsync(It.IsAny<Patient>())).ReturnsAsync(repositoryResult);

        var result = await _sut.UpdatePatientAsync(1, updatePatientDto);

        Assert.Equal(repositoryResult, result);
    }
}