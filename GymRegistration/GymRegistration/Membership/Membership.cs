namespace GymRegistration
{
    public abstract class Membership
    {
        public string Name { get; private set; }

        protected Membership(string name)
        {
            Name = name;
        }

        public abstract decimal GetPrice();
    }
}
