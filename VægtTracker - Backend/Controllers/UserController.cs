using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace VægtTracker___Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private IUserRepository _repo;

    public UserController(IUserRepository repo)
    {
        _repo = repo;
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
