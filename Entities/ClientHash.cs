namespace EstudoEmCSharp.Entities
{
    internal class ClientHash
    {
        public string Name { get; set; }
        public string Email { get; set; }

        public ClientHash()
        {

        }

        public ClientHash(string name, string email)
        {
            Name = name;
            Email = email;
        }

        public override bool Equals(object? obj)
        {
            if (!(obj is ClientHash))
            {
                return false;
            }
            ClientHash other = obj as ClientHash;
            return Name.Equals(other.Name);
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }
    }
}
