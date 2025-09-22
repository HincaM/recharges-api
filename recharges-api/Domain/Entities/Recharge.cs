namespace recharges_api.Domain.Entities
{
    public class Recharge
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public int OperatorId { get; set; }
        public DateTime CreateAt { get; set; }
        public Operator? Operator { get; set; }
    }
}
