using System.ComponentModel.DataAnnotations;
namespace Models
{
    public class Compte
    {
        public int Id { get; set; }
        public string NumCompte { get; set; }
        public string Titulaire { get; set; }
        public decimal Solde { get; set; }
        public DateTime DateCreation { get; set; }
        public ICollection<Transaction> Transactions { get; set; }

    }
}