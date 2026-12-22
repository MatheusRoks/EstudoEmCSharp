namespace EstudoEmCSharp.Entities
{
    internal class StudentRec
    {
        public int IdCourse { get; set; }
        public string StudentName { get; set; }
        public int IdStudent { get; set; }
        public StudentRec()
        {

        }

        public StudentRec(int idCourse, string studentName, int idStudent)
        {
            IdCourse = idCourse;
            StudentName = studentName;
            IdStudent = idStudent;
        }

        public override bool Equals(object? obj)
        {
            return obj is StudentRec rec &&
                   IdStudent == rec.IdStudent;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(IdStudent);
        }
    }
}
