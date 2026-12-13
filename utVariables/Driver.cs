using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PLCommon;

namespace utVariables
{
    internal class Driver
    {
        static void Main (string [] args)
        {
            try
            { 
                //MathTest test1 = new MathTest ();
                //test1.Run ();

                PLVMatrixTest test2 = new PLVMatrixTest ();
                test2.Run ();
            }

            catch (Exception ex)
            {
                Console.WriteLine ("Exception: " + ex.Message);
                Console.WriteLine (ex.StackTrace);
            }
        }

    //**************************************************

    }
}
