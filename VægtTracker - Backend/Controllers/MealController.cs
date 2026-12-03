using Microsoft.AspNetCore.Mvc;
using Backend_Classes.Models;
using Backend_Classes.Repositories;

namespace VægtTracker___Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MealController : Controller
    {
        private readonly MealRepository _repo;
        public MealController(MealRepository repo)
        {
            _repo = repo;
        }
        [HttpGet("user/{userId}")]
        public IEnumerable<Meal> GetByUser(int userId)
        {
            return _repo.GetByUser(userId);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Meal meal)
        {
            _repo.Create(meal);
            return Ok(meal);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Meal meal)
        {
            meal.Id = id;
            _repo.Update(meal);
            return Ok(meal);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            return Ok();
        }
    }
}
