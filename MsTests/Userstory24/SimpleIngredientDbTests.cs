using Backend_Classes.Repositories;

namespace VaegtApi.Tests;

[TestClass]
[TestCategory("Integration")]
public class SimpleIngredientDbTests
{
    private static SimpleIngredientRepository repository = null!;

    [ClassInitialize]
    public static void Setup(TestContext context)
    {
        repository = new SimpleIngredientRepository();   // hentes kun én gang, så DB ikke hentes op til hver test
    }

    [TestMethod]
    public void GetAll_ReturnsIngredientsFromDatabase()
    {
        Assert.IsTrue(repository.GetAll().Any());
    }

    [TestMethod]
    public void GetItemByName_Jasminris_ReturnsIngredient()
    {
        var result = repository.GetItemByName("Jasminris");

        Assert.IsNotNull(result);
        Assert.AreEqual("7340011352198", result.Barcode);
    }


    [TestMethod]
    public void GetItemByName_UnknownName_ReturnsNull()
    {
        Assert.IsNull(repository.GetItemByName("Findes ikke"));
    }

    [TestMethod]
    public void Search_PartOfName_FindsJasminris()
    {
        var result = repository.Search("ris");

        Assert.IsTrue(result.Any(x => x.Name == "Jasminris"));
    }

    [TestMethod]
    public void Search_ReturnsAtMostThree()
    {
        Assert.IsTrue(repository.Search("r").Count() <= 3);
    }
}