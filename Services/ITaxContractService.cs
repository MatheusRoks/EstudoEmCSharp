using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace EstudoEmCSharp.Services
{
    internal interface ITaxContractService
    {
        double Tax(double amount);
    }
}
