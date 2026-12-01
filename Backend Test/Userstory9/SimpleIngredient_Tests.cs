

using Backend_Classes.Models;
using Backend_Classes.Repositories;

namespace Backend_Test;

public class SimpleRepository_Test
{
    [Fact]
    public void GetFoodItemByFullName_Succes()
    {
        //Arrange 
        SimpleIngredientRepository repo = CreateRepository();

        //Act
        SimpleIngredient? ingrediens = repo.GetItemByName("Jasminris");

        //Assert
        Assert.NotNull(ingrediens);
        Assert.Equal("Jasminris", ingrediens.Name);
        Assert.Equal("rice-001", ingrediens.Barcode);
    }


    [Fact]
    public void GetAllFoodItems_Succes()
    {
        //Arrange 
        SimpleIngredientRepository repo = CreateRepository();


        //Act
        IEnumerable<SimpleIngredient> ingrediens = repo.GetAll();

        //Assert
        Assert.Collection(ingrediens,
            item => Assert.Equal("Jasminris", item.Name),
            item => Assert.Equal("Havregryn", item.Name));
    }

    [Fact]
    public void GetItemByName_CaseInsensitive_ReturnsMatchingIngredient()
    {
        SimpleIngredientRepository repo = CreateRepository();

        SimpleIngredient? ingredient = repo.GetItemByName("jAsMiNrIs");

        Assert.NotNull(ingredient);
        Assert.Equal("Jasminris", ingredient.Name);
        Assert.Equal("rice-001", ingredient.Barcode);
    }

    [Fact]
    public void GetItemByName_UnknownName_ReturnsNull()
    {
        SimpleIngredientRepository repo = CreateRepository();

        SimpleIngredient? ingredient = repo.GetItemByName("Unknown ingredient");

        Assert.Null(ingredient);
    }

    private static SimpleIngredientRepository CreateRepository()
    {
        return new SimpleIngredientRepository(new[]
        {
            new SimpleIngredient("Jasminris", "rice-001"),
            new SimpleIngredient("Havregryn", "oats-002")
        });
    }

}
