using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

using PLFileSystem;

namespace utFileSystem
{
    internal class Program
    {
        static void Main (string [] args)
        {
            try
            { 
                FileSystem.Print = PrintFunction;
                FileSystem.Open ();

                Console.WriteLine ("Base: " + FileSystem.BaseDirectory);
                Console.WriteLine ("Scripts: " + FileSystem.ScriptDirectory);
                Console.WriteLine ("Current: " + FileSystem.CurrentDirectory);

                // must be absolute path here. relative path logic in SystemFunctions.Cd ()
                FileSystem.CurrentDirectory = @"C:\Users\rgsod\Documents\PlotLabV2\Scripts\thomas\Chap10";

                Console.WriteLine ("Current: " + FileSystem.CurrentDirectory);
            }

            catch (Exception ex)
            {
                Console.WriteLine ("Exception: " + ex.Message);
            }
        }

        static void PrintFunction (string str)
        {
            Console.WriteLine ("PrintFunction: " + str);
        }
    }
}
