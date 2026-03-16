namespace Membersfirst.Transactions.Business.Api.Dtos;

internal class TransactionsResponse
{
    public required string AccountNumber { get; set; }
    public int TransferCode { get; set; }
    public int SequenceNumber { get; set; }
    public DateTimeOffset EffectiveDate { get; set; }
    public DateTimeOffset PostDate { get; set; }
    public int PostTime { get; set; }
    public decimal PreviousAvailableBalance { get; set; }
    public int UserNumber { get; set; }
    public string? Description { get; set; }
    public decimal BalanceChange { get; set; }
    public decimal InterestPenalty { get; set; }
    public decimal NewBalance { get; set; }
    public decimal FeeAmount { get; set; }
    public decimal EscrowAmount { get; set; }
    public DateTimeOffset LastTranDate { get; set; }
    public DateTimeOffset MaturityLoanDueDate { get; set; }
    public string? Comment { get; set; }
    public int Branch { get; set; }
    public decimal SalesTaxAmount { get; set; }
    public DateTimeOffset ActivityDate { get; set; }
    public decimal BilledFeeAmount { get; set; }
    public string? MemberBranch { get; set; }
    public int Recurring { get; set; }
    public decimal FeeExemptCourtesyAmount { get; set; }
    public string? DraftNumber { get; set; }
    public required string TracerNumber { get; set; }
    public decimal TransactionAmount { get; set; }
    public required string ConfirmationNumber { get; set; }
}
