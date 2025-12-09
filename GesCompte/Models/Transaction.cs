
namespace Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public DateTime DateTransaction { get; set; }
        public string Type { get; set; } 
        public decimal Montant { get; set; }
        public decimal Solde { get; set; }
        public string Description { get; set; }
        public int CompteId { get; set; }
    }
}