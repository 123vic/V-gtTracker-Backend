using Backend_Classes.Models;
using Backend_Classes.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace VægtTracker___Backend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MealController : Controller
    {
        private readonly MealRepository _repo;

        private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public IEnumerable<Meal> Get() => _repo.GetByUser(CurrentUserId);

        [HttpPost]
        public ActionResult<Meal> Post(Meal meal)
        {
            meal.UserId = CurrentUserId;     
            return Created("", _repo.Create(meal));
        }

        [HttpPut("{id}")]
        public ActionResult<Meal> Put(int id, Meal meal)
        {
            meal.Id = id;
            meal.UserId = CurrentUserId;
            try { return Ok(_repo.Update(meal)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
            => _repo.Delete(id, CurrentUserId) ? Ok() : NotFound();
    }

}
