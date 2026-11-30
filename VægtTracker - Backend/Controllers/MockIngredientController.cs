using Backend_Classes.Mock;
using Backend_Classes.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VægtTracker___Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MockIngredientController : ControllerBase
{
    private MockIngredientRepository _repo;

    public MockIngredientController(MockIngredientRepository repo)
    {
        _repo = repo;
    }

    // GET: api/<MockIngredientController>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("barcode/{barcodeId}")]
    public ActionResult<Ingredient> GetByBarcode([FromQuery] string barcode)
    {
        Ingredient? ingredient = _repo.GetIngredient(barcode);
        if (ingredient == null) 
        {
            return NotFound(ingredient);
        }
        return Ok(ingredient);
    }
}   
