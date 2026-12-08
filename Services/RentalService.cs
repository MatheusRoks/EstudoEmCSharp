using EstudoEmCSharp.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EstudoEmCSharp.Services
{
    internal class RentalService
    {

        public double PricePerHour { get; private set; }
        public double PricePerday { get; private set; }

        public RentalService(double pricePerHour, double pricePerday)
        {
            PricePerHour = pricePerHour;
            PricePerday = pricePerday;
        }

        public void ProcessInvoice(CarRental carRental) { }

    }
}
