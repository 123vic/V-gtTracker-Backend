using System.Reflection;
using Backend_Classes.Models;
using Backend_Classes.Repositories;

namespace VaegtApi.Tests;

[TestClass]
public sealed class SimpleIngredientRepositoryTests
{
    [TestMethod]
    public void GetItemByName_ExactName_ReturnsMatchingIngredient()
    {
        var ingredient = new SimpleIngredient("Jasminris", "rice-001");
        var repository = CreateRepository(ingredient);

        var result = repository.GetItemByName("Jasminris");

        Assert.AreSame(ingredient, result);
        Assert.AreEqual("rice-001", result.Barcode);
    }

    [TestMethod]
    public void GetItemByName_DifferentCasing_ReturnsMatchingIngredient()
    {
        var ingredient = new SimpleIngredient("Jasminris", "rice-001");
        var repository = CreateRepository(ingredient);

        var result = repository.GetItemByName("jAsMiNrIs");

        Assert.AreSame(ingredient, result);
        Assert.AreEqual("Jasminris", result.Name);
    }

    [TestMethod]
    public void GetItemByName_UnknownName_ReturnsNull()
    {
        var repository = CreateRepository(new SimpleIngredient("Jasminris", "rice-001"));

        var result = repository.GetItemByName("Unknown ingredient");

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetAll_ReturnsEveryIngredient()
    {
        var rice = new SimpleIngredient("Jasminris", "rice-001");
        var oats = new SimpleIngredient("Havregryn", "oats-002");
        var repository = CreateRepository(rice, oats);

        var result = repository.GetAll().ToArray();

        Assert.HasCount(2, result);
        Assert.Contains(rice, result);
        Assert.Contains(oats, result);
    }

    [TestMethod]
    public void GetAll_EmptyRepository_ReturnsEmptyCollection()
    {
        var repository = CreateRepository();

        var result = repository.GetAll();

        Assert.IsEmpty(result);
    }

    private static SimpleIngredientRepository CreateRepository(params SimpleIngredient[] ingredients)
    {
        var constructor = typeof(SimpleIngredientRepository).GetConstructor(
            BindingFlags.Instance | BindingFlags.NonPublic,
            binder: null,
            types: new[] { typeof(IEnumerable<SimpleIngredient>) },
            modifiers: null)
            ?? throw new InvalidOperationException("The ingredient-based repository constructor was not found.");

        return (SimpleIngredientRepository)constructor.Invoke(new object[] { ingredients });
    }
}