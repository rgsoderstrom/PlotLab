
using System.Collections.Generic;

using PLCommon;
using PLWorkspace;

namespace PLMain
{
    internal class ForBlock : LoopBlock
    {
        // Typical supported syntax:
        //    for a = 12 : 15,
        //      <loop code>
        //    end

        // initialization list, runs before first iteration
        //    cases = 12 : 15;
        //    count = 4;
        //    get = 1;

        // test & code use "while" loop structures

        // test string
        //    get <= count;

        // code list
        //    a = cases (get);    
        //    <loop code>
        //    get = get + 1;

        // followed by Cleanup
        //    clear cases count get

        //******************************************************************************

        private readonly List<AnnotatedString> InitializationCode = new List<AnnotatedString> ();
        private readonly List<AnnotatedString> CleanupCode = new List<AnnotatedString> ();

        //******************************************************************************

        // Unique names for these required for nested "for" blocks to work as expected

        private static readonly string GetVarBase   = "get";
        private static readonly string CountVarBase = "count";
        private static readonly string CasesVarBase = "cases";

        private string GetVar;
        private string CountVar;
        private string CasesVar;

        private string GenerateNames ()
        {
            int N = instanceCounter - 1; // makes the number appended to variables match
                                         // the number appended to the block name
            GetVar   = GetVarBase   + N;
            CountVar = CountVarBase + N;
            CasesVar = CasesVarBase + N;

            //Common.EventLog.WriteLine ("for loop " + name + " names:");
            //Common.EventLog.WriteLine ("GetVar: " + GetVar);
            //Common.EventLog.WriteLine ("CountVar: " + CountVar);
            //Common.EventLog.WriteLine ("CasesVar: " + CasesVar);

            return GetVar + " <= " + CountVar + ";";
          //return "while " + GetVar + " <= " + CountVar + ",";
        }

        internal ForBlock (AnnotatedString astr) : base ()
        {
            // set test in base class loop block
            SetBlockTest (GenerateNames ());

            // initialization code
            string loopArgs     = astr.Arguments; // a = 12 : 15, % in example

            // remove any trailing comma
            if (loopArgs [loopArgs.Length - 1] == ',')
                loopArgs = loopArgs.Substring (0, loopArgs.Length - 1);

            // the equal sign and everything past it
            int    index = loopArgs.IndexOf ('=');
            string cases = loopArgs.Substring (index); 
            InitializationCode.Add (new AnnotatedString (CasesVar + " " + cases + ";")); // Cases = 12 : 15;

            // count = 4; // size (cases, 2) == 4
            AnnotatedString astr2 = new AnnotatedString (CountVar + " = size (" + CasesVar + ", 2);");
            InitializationCode.Add (astr2);

            // get = 1; 
            astr2 = new AnnotatedString (GetVar + " = 1;");
            InitializationCode.Add (astr2);

            //Common.EventLog.WriteLine ("InitializatonCode: ");
            //foreach (AnnotatedString str in InitializationCode) Common.EventLog.WriteLine ("  " + str.Plain);

            // a = cases (get);
            string loopVariable = loopArgs.Substring (0, index).Trim ();
            astr2 = new AnnotatedString (loopVariable + " = " + CasesVar + " (" + GetVar + ");");
            Add (astr2);

            CleanupCode.Add (new AnnotatedString ("clear " + CasesVar + " " + CountVar + " " + GetVar));

            //Common.EventLog.WriteLine ("CleanupCode: ");
            //foreach (AnnotatedString str in CleanupCode) Common.EventLog.WriteLine ("  " + str.Plain);
        }

        //******************************************************************************

        internal override void Close ()
        {
            AnnotatedString astr = new AnnotatedString (GetVar + " = " + GetVar + " + 1;");  // ("get = get + 1;"));
            Add (astr);
        }

        //******************************************************************************

        internal override BlockTerminationReason Run ()
        {
            InputLineProcessor ilp = new InputLineProcessor ();
            PLVariable unused = null;            

            // run initialization
            
            //Common.EventLog.WriteLine ("Run InitializatonCode");
            
            foreach (AnnotatedString astr in InitializationCode)
            { 
                ilp.ProcessString (ref unused, astr.Plain);
                //Common.EventLog.WriteLine (unused.ToString () + " = " + astr.Plain);
            }

            //Workspace.RunCommand ("whos");

            // run loop code
            BlockTerminationReason reason = base.Run ();

            // run cleanup
            foreach (AnnotatedString astr in CleanupCode)
                ilp.ProcessString (ref unused, astr.Plain);

            return reason;
        }

        //************************************************************************

        public override string ToString ()
        {
            string str = "ForBlock " + Name;

            str += "\n  Initialization: ";

            foreach (AnnotatedString astr in InitializationCode)
                str += "\n     " + astr.Plain;

            str += "\n  Test: " + base.BlockStatements.test;

            str += "\n  loop code: ";

            foreach (AnnotatedString astr in BlockStatements.code)
                str += "\n     " + astr.Plain;

            str += "\n  Cleanup: ";

            foreach (AnnotatedString astr in CleanupCode)
                str += "\n     " + astr.Plain;

            return str;
        }
      
    }
}
