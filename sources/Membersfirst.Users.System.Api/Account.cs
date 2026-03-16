using System.ComponentModel.DataAnnotations;

namespace Membersfirst.Users.System.Api;

internal class Account
{
    [Key]
    public int Id { get; set; }
    public required string Number { get; set; }
    public string? NickName { get; set; }
    public decimal Balance { get; set; }
    public required string UserSub { get; set; }
}
