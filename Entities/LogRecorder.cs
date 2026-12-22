namespace EstudoEmCSharp.Entities
{
    internal class LogRecorder
    {
        public string UserName { get; set; }
        public DateTime Instant { get; set; }

        public LogRecorder()
        {

        }

        public LogRecorder(string userName, DateTime instant)
        {
            UserName = userName;
            Instant = instant;
        }

        public override bool Equals(object? obj)
        {
            if (!(obj is LogRecorder))
            {
                return false;
            }
            LogRecorder other = obj as LogRecorder;

            return UserName.Equals(other.UserName);
        }

        public override int GetHashCode()
        {
            return UserName.GetHashCode();
        }
    }
}
