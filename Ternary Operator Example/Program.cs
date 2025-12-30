using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ternary_Operator_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
Ternary opertor:   Condition ?  True value:Falsevalue
===============
syntax:            condition ? first expression : second expression;
  (or)
syntax:            condition ? True expression: False expression; 
           */
            //----------------------------------------------------
            int x = 5, y = 10, result;
            // To find which value is greater
            // Using Conditional Operator
            //result=condition ? True expression: False expression; 
            result = x > y ? x : y;
            // To display the result
            Console.WriteLine("Result: " + result);
            //----------------------another example------------------
            // To find which value is greater
            // Using Conditional Operator
            result = x < y ? x : y;
            // To display the result
            Console.WriteLine("Result: " + result);
            Console.ReadLine();
        }
    }
}
