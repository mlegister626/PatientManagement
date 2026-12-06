namespace PatientApi.Tests.Integration;

// Any test class marked [Collection("Database")] shares one ApiFactory, and so one container
[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<ApiFactory> { }