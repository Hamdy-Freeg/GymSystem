namespace GymRegistration
{
    public class MonthlyMembership : Membership
    {
        public MonthlyMembership() : base("Monthly")
        {
        }

        public override decimal GetPrice()
        {
            return 300m;
        }
    }
}
