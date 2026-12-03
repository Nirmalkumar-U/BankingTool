namespace FinPilot.Library.Model
{
    public class Card : BaseSchema
    {
        public int CardId { get; set; }
        public int AccountId { get; set; }
        public string CardNumber { get; set; }
        public string CardType { get; set; }
        public decimal CardLimit { get; set; }
        public DateTime ExpireDate { get; set; }
        public int CVV { get; set; }

        // Optional Navigation Property
        public virtual Account Account { get; set; }
    }
}
