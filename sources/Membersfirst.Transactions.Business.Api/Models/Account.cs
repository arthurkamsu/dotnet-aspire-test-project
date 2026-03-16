namespace Membersfirst.Transactions.Business.Api.Models;

internal class Account
{
    public int Id { get; set; }
    public required string Number { get; set; }
    public string? NickName { get; set; }
    public decimal Balance { get; set; }
    public required string UserSub { get; set; }
}
