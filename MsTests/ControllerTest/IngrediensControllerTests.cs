using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Microsoft.AspNetCore.Mvc;
using VaegtTracker_Backend.Controllers;

namespace VaegtApi.Tests;

[TestClass]
public class IngrediensControllerTests
{
    // Falsk service, så vi ikke kalder Open Food Facts
    private class FakeService : IOpenFoodFactsService
    {
        public Ingredient? Vare;
        public Task<Ingredient?> GetByBarcodeAsync(string barcode) => Task.FromResult(Vare);
    }

    [TestMethod]
    public async Task UkendtVare_GiverNotFound()
    {
        var controller = new IngrediensController(new FakeService());

        var svar = await controller.GetByBarcode("000");

        Assert.IsNotNull(svar.Result as NotFoundResult);
    }

    [TestMethod]
    public async Task KendtVare_GiverOk()
    {
        var vare = new Ingredient("Ris", "", 350, "123", 7, 78, 1);
        var controller = new IngrediensController(new FakeService { Vare = vare });

        var svar = await controller.GetByBarcode("123");

        Assert.IsNotNull(svar.Result as OkObjectResult);
    }
}