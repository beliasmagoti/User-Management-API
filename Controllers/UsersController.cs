using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // In-memory storage for demonstration (replace with database)
    private static List<User> users = new()
    {
        new User { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com", PhoneNumber = "555-1234", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
        new User { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane@example.com", PhoneNumber = "555-5678", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
    };

    private static int nextId = 3;

    /// <summary>
    /// GET: api/users
    /// Retrieve a list of all users
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAllUsers()
    {
        return Ok(users);
    }

    /// <summary>
    /// GET: api/users/{id}
    /// Retrieve a specific user by ID
    /// </summary>
    [HttpGet("{id}")]
    public ActionResult<User> GetUserById(int id)
    {
        var user = users.FirstOrDefault(u => u.Id == id);
        
        if (user is null)
        {
            return NotFound(new { message = $"User with ID {id} not found" });
        }

        return Ok(user);
    }

    /// <summary>
    /// POST: api/users
    /// Add a new user
    /// </summary>
    [HttpPost]
    public ActionResult<User> CreateUser([FromBody] CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName) || string.IsNullOrWhiteSpace(request.Email))
        {
            return BadRequest(new { message = "FirstName, LastName, and Email are required" });
        }

        var newUser = new User
        {
            Id = nextId++,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber ?? string.Empty,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        users.Add(newUser);

        return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
    }

    /// <summary>
    /// PUT: api/users/{id}
    /// Update an existing user's details
    /// </summary>
    [HttpPut("{id}")]
    public ActionResult<User> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        var user = users.FirstOrDefault(u => u.Id == id);

        if (user is null)
        {
            return NotFound(new { message = $"User with ID {id} not found" });
        }

        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName) || string.IsNullOrWhiteSpace(request.Email))
        {
            return BadRequest(new { message = "FirstName, LastName, and Email are required" });
        }

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Email = request.Email;
        user.PhoneNumber = request.PhoneNumber ?? user.PhoneNumber;
        user.UpdatedAt = DateTime.UtcNow;

        return Ok(user);
    }

    /// <summary>
    /// DELETE: api/users/{id}
    /// Remove a user by ID
    /// </summary>
    [HttpDelete("{id}")]
    public ActionResult DeleteUser(int id)
    {
        var user = users.FirstOrDefault(u => u.Id == id);

        if (user is null)
        {
            return NotFound(new { message = $"User with ID {id} not found" });
        }

        users.Remove(user);

        return Ok(new { message = $"User with ID {id} has been deleted successfully" });
    }
}

/// <summary>
/// Request model for creating a new user
/// </summary>
public class CreateUserRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}

/// <summary>
/// Request model for updating a user
/// </summary>
public class UpdateUserRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}
