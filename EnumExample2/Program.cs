using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EnumExample2.States;

namespace EnumExample2
{
    internal class Program
    {
        public enum enum_State
        {//Inside enum we must write string  messages
            AndhraPradesh,
            Bihar,
            Goa,
            Kerala,
            Maharashtra,
            utterpradesh,
            orissa
        }
        static void Main(string[] args)
        {
            //===================here we can read the input 2 places===
            //===through command prompt we are reding the data like below=======
           // Console.WriteLine("Please Enter a state");
           // string input = Console.ReadLine();//ReadLine() will read the message in string format
                                              //State state = State.AndhraPradesh;

            //===================================================================
            //========read the data from enum and pass the value to method====
            string statename = Convert.ToString(enum_State.Goa);
            States obj=new States(); 
           // string returnData = obj.SelectState(input);//here read the data from commandprompt 
            string returnData = obj.SelectState(statename);//here read the data from enumname.
            Console.WriteLine(returnData);
            Console.ReadLine();
        }
    }
}
