namespace GymRegistration
{
    public class YearlyMembership : Membership
    {
        public YearlyMembership() : base("Yearly")
        {
        }

        public override decimal GetPrice()
        {
            return 3000m;
        }
    }
}
