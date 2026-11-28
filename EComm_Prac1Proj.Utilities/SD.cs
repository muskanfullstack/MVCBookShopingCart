using System;
using System.Collections.Generic;
using System.Text;

namespace EComm_Prac1Proj.Utilities
{
    public  static class SD
    {
        //Roles
        public const string Role_Admin = "Admin User";
        public const string Role_Employee = "Employee User";
        public const string Role_Company = "Company User";
        public const string Role_Individual = "Individual User";

        //session cart Count

        public const string SS_CartSessionCount = "cart count session";

        public static double GetPriceBasedOnQuantity(double quantity, double price, double price50, double price100)
        {
            if(quantity<50)
                return price;
            else if(quantity<100)
                return price50;return price100;


        }

    }
}


