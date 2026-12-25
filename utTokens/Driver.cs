using System;
using System.Collections.Generic;
using System.IO;

using PLCommon;
using PLFileSystem;
using PLMain;
using PLWorkspace;
//using PLLibrary;

namespace utTokens
{
    internal class Driver
    {
        static readonly string InputMFileName = @"..\..\..\Examples\TokenTests.m";

        static void Print (string str)
        {
            Console.WriteLine (str);
        }

        //***********************************************************************

        enum TestToRun {AnnotatedString, AnnotatedStringAppend, AnnotatedStringSet,
                        TokenParsing, TokenUtils};

        private static readonly TestToRun test = TestToRun.TokenParsing;

        //***********************************************************************

        // specify the section of the input test data .m file to use

        private static readonly Dictionary<TestToRun, string> sectionHeader = new Dictionary<TestToRun, string>
        {
            {TestToRun.AnnotatedString,       "AnnotatedString"},
            {TestToRun.AnnotatedStringAppend, "AnnotatedStringAppend"},
            {TestToRun.AnnotatedStringSet,    "AnnotatedStringSet"},
            {TestToRun.TokenParsing,          "TokenParsing"},
            {TestToRun.TokenUtils,            "TokenUtils"},
        };

        // specify which test method to run

        private delegate bool TestFunction (string str);

        private static readonly Dictionary<TestToRun, TestFunction> testFunction = new Dictionary<TestToRun, TestFunction>
        {
            {TestToRun.AnnotatedString,       AnnotatedStringTest},
            {TestToRun.AnnotatedStringAppend, AnnotatedStringAppendTest},
            {TestToRun.AnnotatedStringSet,    AnnotatedStringSetTest},
            {TestToRun.TokenParsing,          TokenParsingTest},
            {TestToRun.TokenUtils,            TokenUtilsTest},
        };

        //***********************************************************************

        static void Main (string [] _)
        {
            try
            {
                //****************************************************************
                //****************************************************************
                //****************************************************************

                // Write some test data directly into Workspace

                PLDouble a = new PLDouble ("a", 321);
                Workspace.Add (a);

                //CommonMath.Matrix bm = new CommonMath.Matrix (1, 5);
                //bm.FillByRow (new double [] {91, 92, 93, 94, 95});

                //PLMatrix b = new PLRMatrix (bm);
                //b.Name = "b";
                //Workspace.Add (b);

                ////********************

                //CommonMath.Matrix cm = new CommonMath.Matrix (4, 5);
                //cm.FillByRow (new double [] {11, 12, 13, 14, 15, 
                //                             21, 22, 23, 24, 25, 
                //                             31, 32, 33, 34, 35, 
                //                             41, 42, 43, 44, 45});

                //PLMatrix c = new PLRMatrix (cm);
                //c.Name = "c";
                //Workspace.Add (c);

                //********************

                //PLDouble t1 = new PLDouble ("t1", 3.45); // a variable with name same as a script
                //Workspace.Add (t1);

                //****************************************************************
                //****************************************************************
                //****************************************************************

                // valid for LG laptop

                FileSystem.AddPath (@"C:\Users\rgsod\Documents\Visual Studio 2026\Projects\PlotLab\Examples\FuncsAndScripts1");

                //****************************************************************
                //****************************************************************
                //****************************************************************

                ReadTestFileLines (sectionHeader [test]);
                string testCase;

                while ((testCase = GetNextLine ()) != null)
                {
                    Console.WriteLine ("Running test: " + test.ToString ());
                    Console.WriteLine ("On test case: " + testCase + "\n");

                    testFunction [test] (testCase);

                    Print ("===========================================");
                }
            }

            catch (NotImplementedException ex)
            {
                Print ("Not implemented exception: " + ex.Message);
            }

            catch (Exception ex)
            {
                Print ("Exception: " + ex.Message);
                //Print (ex.StackTrace);
            }
        }

        //***********************************************************************
        //***********************************************************************
        //***********************************************************************

        private static readonly List<string> fileLines = new List<string> ();
        static private int get = 0;

        static bool ReadTestFileLines (string sectionStartText)
        {
            bool storingFileLines = false;

            using (var reader = new StreamReader (InputMFileName))
            {
                while (!reader.EndOfStream)
                {
                    string raw = reader.ReadLine ();
  
                    if (raw.Length > 0)
                    {
                        string noTabs = raw.Replace ('\t', ' ');
                        string trimmed = noTabs.Trim ();

                        if (trimmed.Length == 0 || trimmed [0] == '%')
                            continue;

                        if (trimmed [0] == '#')
                        {
                            if (storingFileLines)
                                storingFileLines = false;

                            else
                                if (trimmed.Substring (2) == sectionStartText)
                                    storingFileLines = true;
                        }

                        else if (storingFileLines == true)
                            fileLines.Add (trimmed);
                    }
                } 
            }

            return true;
        }

        static string GetNextLine ()
        {
            if (get < fileLines.Count)
                return fileLines [get++];

            return null;
        }

        //***********************************************************************
        //***********************************************************************
        //***********************************************************************

        static private bool AnnotatedStringTest (string inputString)
        {
            if (inputString.Length == 0)
                return false;

            AnnotatedString astr = new AnnotatedString (inputString);   
            //astr.CheckForTrailingSemi ();
            Print (inputString);
            Print (astr.ToString ());

            return true;
        }

        //***********************************************************************
        //***********************************************************************
        //***********************************************************************

        static private bool AnnotatedStringAppendTest (string inputString)
        {
            if (inputString.Length == 0)
                return false;

            AnnotatedString allAtOnce = new AnnotatedString (inputString);    
            Print (inputString);
            Print (allAtOnce.ToString ());

            Print ("------------");

            AnnotatedString charAtATime = new AnnotatedString (inputString.Substring (0, 1));

            for (int i=1; i<allAtOnce.Length; i++)
                charAtATime.Append (inputString [i]);

            
            Print (charAtATime.ToString ());

            return true;
        }

        //***********************************************************************
        //***********************************************************************
        //***********************************************************************

        private static readonly AnnotatedStringSet astrSet = new AnnotatedStringSet ();

        private static bool AnnotatedStringSetTest (string str)
        {
            AnnotatedString astr = new AnnotatedString (str);

            if (astr == null)
                return false;

            if (astr.IsEmpty)
                return false;

            //AnnotatedStringSet astrSet = new AnnotatedStringSet
            //{
            //    astr
            //};

            astrSet.Add (astr);


            Print ("count = " + astrSet.Count + "\n");

            foreach (AnnotatedString next in astrSet)
            {
                Print (next.Plain.ToString ());
                Print (next.ToString ());
                Print ("\n");
            }

            astrSet.Clear ();

            return true;
        }

        //***********************************************************************
        //***********************************************************************
        //***********************************************************************

        static private bool TokenParsingTest (string str)
        {
            Print (str);

            AnnotatedString annotated = new AnnotatedString (str);
          //  annotated.CheckForTrailingSemi ();

            if (annotated == null)
                return false;

            if (annotated.IsEmpty)
                return false;

            Print (annotated.ToString ());

            // pass annotated string to token processor
            TokenParsing parser = new TokenParsing ();

            try
            { 
                TokenSet statementtokens = parser.StringToTokens (annotated);
            }

            catch (Exception ex)
            {
                Print ("\nParsing error: " + ex.Message);
            }

            Print ("");

            // Show all history
            foreach (TokenSet ts in parser.History)
                Print (ts.ToString ());

            // Show just final results
            //Print (parser.Results.ToString ());

            return true;
        }

        //***********************************************************************
        //***********************************************************************
        //***********************************************************************

        static private bool TokenUtilsTest (string str)
        {
            AnnotatedString annot = new AnnotatedString (str);
            TokenParsing parsing = new TokenParsing ();

            Print ("Before split:");
            Print (annot.ToString () + "\n");

            //AnnotatedStringSet args = parsing.SplitBracketArgs_Colon (annot);
            //AnnotatedStringSet args = parsing.SplitBracketArgs_Space (annot);
            //AnnotatedStringSet args = parsing.SplitBracketArgs_Semi (annot);
            List<string> args = parsing.SplitBracketArgs_Comma (annot);

            Print ("\n" + args.Count + " args after split:");

            foreach (string str2 in args)
                Print (str2);

            return true;
        }
    }
}
