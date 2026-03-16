using System.ComponentModel.DataAnnotations;

namespace Membersfirst.Transactions.System.Api.Entities;

/// <summary>
/// Represents a transaction. This can be put in a folder called "Models" or "Entities" for better code organization.
/// </summary>
class Transaction
{
    public required string AccountNumber { get; set; }
    [Key]
    public required string Id { get; set; }
    public int IdType { get; set; }
    public int CommentCode { get; set; }
    public int TransferCode { get; set; }
    public int AdjustmentCode { get; set; }
    public int RegECode { get; set; }
    public int RegDCheckCode { get; set; }
    public int RegDTransferCode { get; set; }
    public int VoidCode { get; set; }
    public required string SubActionCode { get; set; }
    public int SequenceNumber { get; set; }
    public DateTimeOffset EffectiveDate { get; set; }
    public DateTimeOffset PostDate { get; set; }
    public int PostTime { get; set; }
    public decimal PreviousAvailableBalance { get; set; }
    public int UserNumber { get; set; }
    public int UserOverride { get; set; }
    public int SecurityLevels { get; set; }
    public string? Description { get; set; }
    public required string ActionCode { get; set; }
    public required string SourceCode { get; set; }
    public decimal BalanceChange { get; set; }
    public decimal InterestPenalty { get; set; }
    public decimal NewBalance { get; set; }
    public decimal FeeAmount { get; set; }
    public decimal EscrowAmount { get; set; }
    public DateTimeOffset LastTranDate { get; set; }
    public DateTimeOffset MaturityLoanDueDate { get; set; }
    public string? Comment { get; set; }
    public int Branch { get; set; }
    public int ConsoleNumber { get; set; }
    public int BatchSequence { get; set; }
    public decimal SalesTaxAmount { get; set; }
    public DateTimeOffset ActivityDate { get; set; }
    public decimal BilledFeeAmount { get; set; }
    public int ProcessorUser { get; set; }
    public string? MemberBranch { get; set; }
    public int SubSourceCode { get; set; }
    public int ConfirmationSequence { get; set; }
    public required string MicrAccountNumber { get; set; }
    public string? MicrRtNumber { get; set; }
    public int Recurring { get; set; }
    public decimal FeeExemptCourtesyAmount { get; set; }
    public string? BalSeg001SegmentId { get; set; }
    public DateTimeOffset BalSeg001PmtChangeDate { get; set; }
    public DateTimeOffset InterestEffectiveDate { get; set; }
    public DateTimeOffset BalSeg001PrevFirstPmtDate { get; set; }
    public string? DraftNumber { get; set; }
    public required string TracerNumber { get; set; }
    public string? SubSourceDescription { get; set; }
    public decimal TransactionAmount { get; set; }
    public required string ConfirmationNumber { get; set; }
}
