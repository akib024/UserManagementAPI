using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Get all users with pagination support
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Number of users per page (default: 20, max: 100)</param>
    [HttpGet]
    public IActionResult GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest(new { error = "Page must be ≥ 1 and pageSize must be between 1 and 100." });

            var users = _userService.GetAll(page, pageSize);
            return Ok(users);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to retrieve users.", detail = ex.Message });
        }
    }

    /// <summary>
    /// Get a user by ID
    /// </summary>
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        try
        {
            var user = _userService.GetById(id);
            return user is null
                ? NotFound(new { error = $"User with ID {id} not found." })
                : Ok(user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Unexpected error.", detail = ex.Message });
        }
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    [HttpPost]
    public IActionResult Create([FromBody] User user)
    {
        try
        {
            var createdUser = _userService.Create(user);
            if (createdUser is null)
                return Conflict(new { error = "A user with this email already exists." });

            return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to create user.", detail = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] User user)
    {
        try
        {
            var updatedUser = _userService.Update(id, user);
            return updatedUser is null
                ? NotFound(new { error = $"User with ID {id} not found." })
                : Ok(updatedUser);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to update user.", detail = ex.Message });
        }
    }

    /// <summary>
    /// Delete a user
    /// </summary>
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        try
        {
            var result = _userService.Delete(id);
            return result
                ? NoContent()
                : NotFound(new { error = $"User with ID {id} not found." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to delete user.", detail = ex.Message });
        }
    }
}
