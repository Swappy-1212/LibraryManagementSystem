namespace LibraryManagementSystem.Models;

public static class Enums
{
    public enum BookStatus
    {
        Available,
        Returned,
        Loaned,
        Lost
    }

    public enum AccountStatus
    {
        Active,
        Closed,
        Blocked
    }

    public enum TransactionType
    {
        Issue,
        Return, 
        Reserve
    }
}