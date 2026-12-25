using Moq;
using PatientApi.Dtos;
using PatientApi.Entities;
using PatientApi.Exceptions;
using PatientApi.Repositories;
using PatientApi.Services;

namespace PatientApi.Tests.Services;

public class MealDeliveryServiceTests
{
    private readonly Mock<IMealDeliveryRepository> _mealDeliveryRepository;
    private readonly MealDeliveryService _sut;

    public MealDeliveryServiceTests()
    {
        _mealDeliveryRepository = new Mock<IMealDeliveryRepository>();
        _sut = new MealDeliveryService(_mealDeliveryRepository.Object);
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

    // A delivery as the repository returns it: the Food navigation property is
    // loaded (the repository Include()s it), because MapToDto reads Food.Name and
    // Food.Calories. Pass food: null to simulate the navigation NOT being loaded.
    private static MealDelivery createMealDelivery(
        int id,
        int patientId,
        Food? food,
        double portionGiven,
        MealType mealType,
        DateTime dateDelivered)
    {
        return new MealDelivery
        {
            MealDeliveryId = id,
            PatientId = patientId,
            FoodId = food?.FoodId ?? 0,
            Food = food!,
            PortionGiven = portionGiven,
            MealType = mealType,
            DateDelivered = dateDelivered
        };
    }

    private static CreateMealDeliveryDto createCreateMealDeliveryDto(
        int patientId,
        int foodId,
        double portionGiven,
        MealType mealType,
        DateTime dateDelivered)
    {
        return new CreateMealDeliveryDto
        {
            PatientId = patientId,
            FoodId = foodId,
            PortionGiven = portionGiven,
            MealType = mealType,
            DateDelivered = dateDelivered
        };
    }

    private static UpdateMealDeliveryDto createUpdateMealDeliveryDto(
        int foodId,
        double portionGiven,
        MealType mealType,
        DateTime dateDelivered)
    {
        return new UpdateMealDeliveryDto
        {
            FoodId = foodId,
            PortionGiven = portionGiven,
            MealType = mealType,
            DateDelivered = dateDelivered
        };
    }

    // ---------- GetMealDeliveryByIdAsync ----------
    // TODO GetMealDeliveryById_WhenExists_ReturnsMappedDto
    //      Check every field, including FoodName from the Food navigation.
    // TODO GetMealDeliveryById_WhenMissing_ThrowsNotFoundException
    // TODO GetMealDeliveryById_CalculatesTotalCaloriesFromPortionAndFood
    //      This is the first real business logic in this service: TotalCalories is
    //      PortionGiven x Food.Calories. Pick numbers where a wrong formula would show
    //      (e.g. 0.5 x 400). Consider a [Theory] with a few portion sizes.
    // TODO GetMealDeliveryById_WhenFoodNotLoaded_ReturnsZeroCaloriesAndEmptyName
    //      MapToDto falls back to 0 / "" when Food is null. Is that what you WANT,
    //      or would you rather it fail loudly? Decide, then test that decision.

    // ---------- ListMealDeliveriesAsync ----------
    // TODO ListMealDeliveries_WhenDeliveriesExist_ReturnsAll
    // TODO ListMealDeliveries_WhenNoneExist_ReturnsEmptyList

    // ---------- CreateMealDeliveryAsync ----------
    // TODO CreateMealDelivery_WhenValid_PassesDtoToRepository
    //      Verify AddAsync received every DTO field, and id 0.
    // TODO CreateMealDelivery_WhenValid_ReturnsReFetchedDeliveryWithFood
    //      The service calls AddAsync, then GetByIdAsync(created.MealDeliveryId) to
    //      load Food. So AddAsync's result needs a real id, and GetByIdAsync must be
    //      set up for THAT id. Assert the DTO has the food name and calories that only
    //      the re-fetch could have provided.
    // NOTE Patient/food existence checks live in the CONTROLLER today, not here.
    //      Moving them into this service is PM-220, which would add
    //      IPatientRepository and IFoodRepository to the constructor. Don't test
    //      them here until that happens.

    // ---------- UpdateMealDeliveryAsync ----------
    // TODO UpdateMealDelivery_WhenMissing_ThrowsNotFoundAndDoesNotUpdate
    // TODO UpdateMealDelivery_WhenValid_KeepsPatientIdFromExistingDelivery
    //      UpdateMealDeliveryDto has no PatientId, so the service copies it from the
    //      existing delivery. Verify UpdateAsync received the ORIGINAL patient id.
    // TODO UpdateMealDelivery_WhenValid_SavesNewValuesAndReturnsReFetchedDto
    //      Use different old/new values for every field, and SetupSequence for the
    //      two GetByIdAsync calls (before and after the update).

    // ---------- DeleteMealDeliveryAsync ----------
    // TODO DeleteMealDelivery_WhenMissing_ThrowsNotFoundAndDoesNotDelete
    // TODO DeleteMealDelivery_WhenExists_DeletesAndReturnsRepositoryResult

    // ---------- GetMealDeliveriesByPatientIdAsync ----------
    // TODO GetMealDeliveriesByPatientId_WhenPatientHasDeliveries_ReturnsThem
    // TODO GetMealDeliveriesByPatientId_WhenPatientHasNone_ReturnsEmptyList
    //      Unknown patients are checked by the controller today (PM-220 again).
}
