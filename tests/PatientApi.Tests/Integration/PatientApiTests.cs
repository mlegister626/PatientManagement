using System.Net;

namespace PatientApi.Tests.Integration;

[Collection("Database")]
public class PatientsApiTests
{
    private readonly HttpClient _client;

    public PatientsApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetPatients_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/patients");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}