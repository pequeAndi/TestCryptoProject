using BHS.Domain.Entities;

namespace BHS.Application.BlockCypher.Models;

public class TransactionInputModel
{
    public Guid Id { get; set; }
    public Guid TransactionId { get; set; }
    public string PreviousOutputTxHash { get; set; } = string.Empty;
    public int PreviousOutputIndex { get; set; }
    public string ScriptSig { get; set; } = string.Empty;
    public string ScriptSigAsm { get; set; } = string.Empty;
    public string[] Witness { get; set; } = [];
    public long Sequence { get; set; }
    public string Addresses { get; set; } = string.Empty;
    public string ScriptType { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public int Age { get; set; }
    public string WalletName { get; set; } = string.Empty;
    public string WalletToken { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    
    public virtual TransactionModel Transaction { get; set; } = null!;
}