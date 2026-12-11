using System;
using System.Collections.Generic;
using System.Text;

namespace EstudoEmCSharp.Entities
{
    internal class Installment
    {
        public DateTime Date { get; set; }
        public double Value { get; set; }

        public Installment()
        {
            
        }

        public Installment(DateTime date, double value)
        {
            Date = date;
            Value = value;
        }

        public override string ToString()
        {
            return $"{Date:dd/MM/yyyy} - R$ {Value:F2}";
        }

    }
}
