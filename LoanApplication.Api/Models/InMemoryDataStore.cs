namespace LoanApplication.Api.Models;

public static class InMemoryDataStore
{
    public static readonly List<User> Users = new List<User>();
    public static readonly List<Loan> Loans = new List<Loan>();
}