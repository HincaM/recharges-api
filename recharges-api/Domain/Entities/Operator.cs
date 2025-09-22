namespace recharges_api.Domain.Entities
{
    public class Operator
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public ICollection<Recharge>? Recharges { get; set; }
    }
}
