
/*
    Block_loop.cs - abstract base class for "for" and "while" blocks    
*/

using System;

using Common;
using PLCommon;
using PLWorkspace;

namespace PLMain
{
    internal abstract class LoopBlock : Block
    {
        // a single test-code pair run repeatedly
        protected TestCodePair BlockStatements; // = new TestCodePair ();

        protected void SetBlockTest (string arguments)
        {
            BlockStatements = new TestCodePair (arguments);
        }

        internal override void Add (AnnotatedString astr)
        {
            BlockStatements.Add (astr);
        }

        //************************************************************************

        internal override BlockTerminationReason Run ()
        {
            // extract and format while block "test"
            string testString = BlockStatements.test.Trim ();

            if (testString.EndsWith (","))
                testString = testString.Remove (testString.Length - 1, 1);

            if (testString [0] == '(' && testString [testString.Length-1] == ')')
            {
                testString = testString.Remove (0, 1);
                testString = testString.Remove (testString.Length-1, 1);
            }

            bool done = false;

            //Common.EventLog.WriteLine ("Running. Test string: " + testString);

            while (done == false)
            { 
                // run the test before each loop
                ExpressionTree tree = new ExpressionTree (new AnnotatedString (testString));
                PLVariable answer = tree.Evaluate ();

                if ((answer as PLBool) == null)
                    throw new Exception ("loop block " + Name + " test not a boolean: " + testString);

                if ((answer as PLBool).Data == false)
                    return BlockTerminationReason.Completed;

                // if we get here, test has passed so run all satements in "code" section
                InputLineProcessor ilp = new InputLineProcessor ();

                foreach (AnnotatedString astr2 in BlockStatements.code)
                { 
                    string str = astr2.Plain;

                    //Common.EventLog.WriteLine ("  Loop statement: " + str);

                    if (str == "return")
                        return BlockTerminationReason.Completed;

                    // if "break" executed, this block terminates but any containg block does
                    // not need to take any special action
                    if (str == "break")
                        return BlockTerminationReason.Completed;

                    // on "continue" just skip to end and iterate again
                    if (str == "continue")
                        break;

                    BlockTerminationReason reason = ilp.ProcessString (ref answer, str);

                    //Workspace.RunCommand ("dump");

                    bool t1 = astr2.SupressPrinting == false;
                    bool t2 = answer != null;
                    bool t3 = answer is PLNull == false;
                    bool t4 = answer is PLCanvasObject == false;

                    if (t1 && t2 && t3 && t4)
                        Print?.Invoke (answer.ToString () + "\n");

                    // if BreakEncountered passed up from the block just completed, his block terminates but
                    // any containing block does not need to take any special action
                    //    - typically an "if" block 
                    if (reason == BlockTerminationReason.BreakEncountered) 
                        return BlockTerminationReason.Completed;

                    // if ContinueEncountered passed up from the block just completed, this remaining statements
                    // in the code block of are skipped
                    if (reason == BlockTerminationReason.ContinueEncountered)
                        break;
                }
            }

            return BlockTerminationReason.Completed;
        }


    }
}
