using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnumExample2
{
    internal class States
    {
    
        public  string SelectState(string statename)
        {
            switch (statename)
            {//switch case is used to check one condition among multiple conditions.
                case "Goa":
                    return "You have slected Goa";
                 
                case "Bihar":
                    return "You have slected Bihar";
                case "AndhraPradesh":
                    return "You have slected Andhra Pradesh";
                case "Maharashtra":
                    return "You have slected Maharashtra";
                case "Kerala":
                    return "You have slected Kerala";
                default:
                    return "your selecetd state is not in the list";
            }
        }
    }
}
