using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Backend_Classes.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace VægtTracker___Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private UserRepository _repo;

    public UserController(UserRepository repo)
    {
        _repo = repo;
    }


    [HttpGet]
    public IEnumerable<User> Get()
    {
        return _repo.GetAllUsers();
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost("CreateUser")]
    public ActionResult<User> Post(User newUser)
    {
        try
        {
            _repo.Create(newUser);

            return Created("",newUser);

        }
        catch (ArgumentException ex) { 
            return BadRequest(ex.Message);
        }
    }
}
