namespace LibrarySystem
{
    public class User
    {
        public string Name { get; set; }
        public int UserID { get; set; }

        public User(string name, int id)
        {
            Name = name;
            UserID = id;
        }
    }
}
