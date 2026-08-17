namespace LibraryApp
{
    public class Member
    {
        public Member(int id, string name)
        {
            MemberId = id;
            Name = name;
        }

        public int MemberId { get; }
        public string Name { get; }
    }
}
