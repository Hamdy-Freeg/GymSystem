namespace GymRegistration
{
    public class Member
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public Membership Membership { get; private set; }

        public Member(int id, string name, Membership membership)
        {
            Id = id;
            Name = name;
            Membership = membership;
        }

        public string GetDetails()
        {
            return string.Format("ID: {0}   |   {1}   |   {2}   |   {3} EGP",
                Id, Name, Membership.Name, Membership.GetPrice());
        }
    }
}
