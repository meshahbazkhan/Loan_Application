using LoanApplication.Api.Models;
using LoanApplication.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanApplication.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class LoansController : ControllerBase
{
    // Use a service to handle logic
    private readonly LoanCalculationService _loanService;

    public LoansController()
    {
        _loanService = new LoanCalculationService();
    }
    
    // // POST /loans/users
    // [HttpPost("users")]
    // public IActionResult CreateUser([FromBody] User user)
    // {
    //     // Simple validation and creation
    //     user.Id = InMemoryDataStore.Users.Count + 1;
    //     InMemoryDataStore.Users.Add(user);
    //     return CreatedAtAction(nameof(GetUserLoans), new { userId = user.Id }, user);
    // }

    // POST /loans/{userId}/apply
    [AllowAnonymous]
    [HttpPost("{userId}/apply")]
    public IActionResult CreateLoan(int userId, [FromBody] Loan loan)
    {
        
        var user = InMemoryDataStore.Users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
        {
            return NotFound($"User with ID {userId} not found.");
        }
        // Simple validation and creation
        int MaxLoansId = InMemoryDataStore.Users.Any()?InMemoryDataStore.Users.Max(x => x.Id):0;
        
        loan.Id = ++MaxLoansId;
        loan.UserId = userId;
        InMemoryDataStore.Loans.Add(loan);
        //user.Loans.Add(loan);

        return CreatedAtAction(nameof(GetLoanSchedule), new { loanId = loan.Id }, loan);
    }
    [AllowAnonymous]
    [HttpGet("/GetUsers")]
    public IActionResult GetUsers()
    {
        var users = InMemoryDataStore.Users.ToList();
        if (users.Count == 0)
        {
            return NotFound($"User not found.");
        }
        return Ok(users);
    }
    [HttpGet("{userId}/GetLoans")]
    public IActionResult GetLoans(int userId)
    {
        if (userId <= 0)
        {
            return BadRequest("Invalid user ID.");
        }
        
        var userLoans = InMemoryDataStore.Loans.Where(x=>x.UserId == userId).ToList();

        // Return a 200 OK response with the list of loans.
        // If no loans are found, an empty list will be returned, which is a valid response.
        return Ok(userLoans);
    }    
    [HttpGet("{LoanId}/GetLoanSchedule")]
    public IActionResult GetLoanSchedule(int LoanId)
    {
        if (LoanId <= 0)
        {
            return BadRequest("Invalid user ID.");
        }
        
        var loan = InMemoryDataStore.Loans.FirstOrDefault(l => l.Id == LoanId);
        if (loan == null)
        {
            return NotFound($"Loan with ID {LoanId} not found.");
        }
        var schedule = _loanService.GenerateLoanSchedule(loan);
        return Ok(schedule);
        // Return a 200 OK response with the list of loans.
        // If no loans are found, an empty list will be returned, which is a valid response.
    }
    // GET /loans/{userId}
    [HttpGet("{userId}")]
    public IActionResult GetUserLoans(int userId)
    {
        var user = InMemoryDataStore.Users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
        {
            return NotFound($"User with ID {userId} not found.");
        }
        //return Ok(user.Loans);
        return Ok(user);
    }
}