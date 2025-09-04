using LoanApplication.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace LoanApplication.Api.Controllers;
[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    // A simple in-memory "database" to store users.

    /// <summary>
    /// Creates a new user.
    /// </summary>
    /// <param name="userName">The name of the user to create.</param>
    /// <returns>The newly created user.</returns>
    [AllowAnonymous]
    [HttpPost("/apply")]
    public ActionResult<User> CreateUser([FromBody] string userName)
    {
        // Simple validation to ensure the username is not null or empty.
        if (string.IsNullOrWhiteSpace(userName))
        {
            return BadRequest("User name cannot be empty.");
        }
        int MaxId = 0;
        // Check if a user with the same name already exists.
        if (InMemoryDataStore.Users.Any(u => u.Name.Equals(userName, System.StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict($"A user with the name '{userName}' already exists.");
        }
        else
        {
            MaxId = InMemoryDataStore.Users.Any()?InMemoryDataStore.Users.Max(x => x.Id):0;
        }

        // Create a new User object with a unique ID.
        var newUser = new User
        {
            Id = ++MaxId,
            Name = userName,
        };

        // Add the new user to our in-memory list.
        InMemoryDataStore.Users.Add(newUser);

        // Return a 201 Created status code with the newly created user.
        return CreatedAtAction(nameof(CreateUser), new { id = newUser.Id }, newUser);
    }
}
