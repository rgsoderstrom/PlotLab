

using System;
using System.IO;
using System.Windows;

using Common;
using FunctionLibrary;
using PLCommon;
using PLFileSystem;
using PLMain;
using PLWorkspace;

namespace utExpressionTree
{
    public partial class MainWindow : Window
    {
        static readonly string InputMFileName = @"..\..\..\Examples\ExpressionTreeTests.m";

        static void Print (string str)
        {
            Console.WriteLine (str);
        }

        public MainWindow ()
        {
            InitializeComponent ();
            EventLog.Open (@"..\..\log.txt");
            EventLog.WriteLine ("utExpressionTree log");
            IOFunctions.Print = Print;
        }

        //**********************************************************************

        private void Window_Loaded (object sender, RoutedEventArgs e)
        {
            try
            { 
                WindowState = WindowState.Minimized;

                StreamReader inputFile = new StreamReader (InputMFileName);
                string raw;
                int Counter = 0;

                //****************************************************************
                //****************************************************************
                //****************************************************************

                // Write some test data directly into Workspace

                CommonMath.Matrix am = new CommonMath.Matrix (3, 4);
                am.FillByRow (new double [] {0, 0, 0, 0,
                                             0, 0, 0, 0,
                                             0, 0, 0, 0});

                PLMatrix a = new PLRMatrix (am) {Name = "a"};
                Workspace.Add (a);

                //********************

                CommonMath.Matrix bm = new CommonMath.Matrix (1, 4);
                bm.FillByRow (new double [] {1, 2, 3, 4});

                PLMatrix b = new PLRMatrix (bm) {Name = "b"};
                Workspace.Add (b);

                //********************

                //CommonMath.Matrix cm = new CommonMath.Matrix (4, 5);
                //cm.FillByRow (new double [] {11, 12, 13, 14, 15, 
                //                             21, 22, 23, 24, 25, 
                //                             31, 32, 33, 34, 35, 
                //                             41, 42, 43, 44, 45});

                //PLMatrix c = new PLRMatrix (cm) {Name = "c"};
                //Workspace.Add (c);

                // Set working directory to location of test m-files
                FileSystem.CurrentDirectory = @"..\..\..\Examples\FuncsAndScripts1";                

                //****************************************************************
                //****************************************************************
                //****************************************************************

                while ((raw = inputFile.ReadLine ()) != null)
                {
                    if (raw.Length > 0)
                    {
                        string trimmed = raw.Trim ();

                        if (trimmed.Length == 0)
                            continue;

                        if (trimmed [0] == '%')
                            continue;

                        Console.WriteLine (trimmed);
                        AnnotatedString astr = new AnnotatedString (trimmed);
                        AnnotatedStringSet annotatedSet = new AnnotatedStringSet (astr);

                        foreach (AnnotatedString annotated in annotatedSet)
                        {
                            Console.WriteLine (annotated.ToString ());
                            Counter++;

                            //**********************************************************************

                            ExpressionTree.ShowParsingTokens = false;
                            ExpressionTree.ShowExprTree = false;

                            Common.EventLog.WriteLine ("Test case: " + annotated.Plain);

                            ExpressionTree tree = new ExpressionTree (annotated);

                            PLVariable answer = tree.Evaluate ();

                            if (answer is PLNull == false)  Console.WriteLine ("answer: " + answer.ToString ());
                            else                            Console.WriteLine ("null answer");

                         // Workspace.RunCommand ("clear");

                            Console.WriteLine ("========================================");
                        }
                    }
                }

                inputFile.Close ();
                Print ("\n");
                Workspace.Print = Print;
                Workspace.RunCommand ("dump");
            }
            
            catch (NotImplementedException ex)
            {
                Console.WriteLine ("Not implemented: " + ex.Message);
                //Console.WriteLine ("Not implemented: " + ex.StackTrace);
                EventLog.WriteLine (ex.Message);
            }

            catch (Exception ex)
            {
                Console.WriteLine ("Exception: " + ex.Message);
                EventLog.WriteLine (ex.StackTrace);
            }
        }
    }
}
