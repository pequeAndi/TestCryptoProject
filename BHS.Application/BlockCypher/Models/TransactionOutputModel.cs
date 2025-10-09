namespace BHS.Application.BlockCypher.Models
{
    public class TransactionOutputModel
    {
        public Guid Id { get; set; }
        public Guid TransactionId { get; set; }
        public int Index { get; set; }
        public decimal Value { get; set; }
        public string ScriptPubKey { get; set; } = string.Empty;
        public string ScriptPubKeyAsm { get; set; } = string.Empty;
        public string ScriptPubKeyType { get; set; } = string.Empty;
        public string[] Addresses { get; set; } = [];
        public string SpentBy { get; set; } = string.Empty;
        public bool Spent { get; set; }
        public int SpentHeight { get; set; }
        public DateTime? SpentTime { get; set; }
        public string DataHex { get; set; } = string.Empty;
        public string DataString { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    
        public virtual TransactionModel Transaction { get; set; } = null!;
    }
}