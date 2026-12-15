using System.Globalization;
using System;
namespace EstudoEmCSharp.Entities
{
    internal class EmployeeCS : IComparable
    {
        public string Name { get; set; }
        public double Salary { get; set; }
        public EmployeeCS()
        {

        }

        public EmployeeCS(string EmployeeCSV)
        {
            string[] vect = EmployeeCSV.Split(',');
            Name = vect[0];
            Salary = double.Parse(vect[1], CultureInfo.InvariantCulture);
        }
        public override string ToString()
        {
            return Name + ", " + Salary.ToString("F2", CultureInfo.InvariantCulture);
        }

        public int CompareTo(object? obj)
        {
            if(!(obj is EmployeeCS))
            {
                throw new ArgumentException("Comparing error");
            }
            EmployeeCS other = obj as EmployeeCS;
            return Name.CompareTo(other.Name);
        }
    }
}
