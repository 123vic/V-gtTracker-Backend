using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Backend_Classes.Repositories;
using Microsoft.AspNetCore.Authorization;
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

    [Authorize]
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
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("DeleteUser")]
    public ActionResult<bool> Delete(int id)
    {
        bool result = _repo.Delete(id);
        if (!result)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("UpdateUser")]
    public ActionResult<User> Update(User updatedUser)
    {
        try
        {
            User result = _repo.Update(updatedUser);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
