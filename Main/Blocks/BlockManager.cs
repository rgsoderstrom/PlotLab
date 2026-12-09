
/*
    BlockManager.cs
*/

// define UnitTest to print blocks rather than run them
//#define UnitTest

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

using Common;
using PLCommon;

namespace PLMain
{
    public static class BlockManager
    {
        // PartialBlocks - incomplete blocks, as they are being read from input
        private static readonly Stack<Block> PartialBlocks = new Stack<Block> ();

        // CompleteBlocks - ready for execution
        private static readonly Dictionary<string, Block> CompleteBlocks = new Dictionary<string, Block> ();

        // number of partial blocks. checked at start and end of scripts to catch some block formatting errors
        public static int NumberPartialBlocks {get {return PartialBlocks.Count;}}

        public static int NumberBlocks {get {return CompleteBlocks.Count + PartialBlocks.Count;}}

        // clear all after an error
        public static void Clear () {PartialBlocks.Clear (); CompleteBlocks.Clear ();}

        //*************************************************************************************

        // debug printing
        static PrintFunction Print = null;

        static public void SetPrintFunction (PrintFunction pr)
        {
            Print = pr;
        }

        //*************************************************************************************

        internal static readonly List<string> BlockStartKeywords = new List<string> () {"for", "while", "if", "switch"};
        internal static readonly List<string> BlockEndKeywords = new List<string> () { "end", };

        public static SymbolicNameTypes WhatIs (string str)
        {
            if (BlockStartKeywords.Contains (str))
                return SymbolicNameTypes.BlockStart;

            if (BlockEndKeywords.Contains (str))
                return SymbolicNameTypes.BlockEnd;

            return SymbolicNameTypes.Unknown;
        }

        public static bool IsBlockName (string str)
        {
            return CompleteBlocks.ContainsKey (str);
        }

        //*************************************************************************************

        // PartialBlock - a block being built
        private static Block PartialBlock
        {
            get
            {
                return PartialBlocks.Count > 0 ? PartialBlocks.Peek () : null;
            }
        }

        // BlockCollectionInProgress - a Block has been started but not ended
        public static bool BlockCollectionInProgress
        {
            get
            {
                return PartialBlock != null;
            }
        }

        //*************************************************************************************

        public static BlockTerminationReason Add (AnnotatedString astr)
        {
            StringClassifier classifier = new StringClassifier ();
            InputLineType lineType = classifier.Classify (astr);

            if (lineType == InputLineType.BlockStart)
            {
                StartNewBlock (astr);
            }

            else if (lineType == InputLineType.BlockEnd)
            {
                Block justCompleted = PartialBlocks.Pop ();
                justCompleted.Close (); // needed by "for" block

                CompleteBlocks.Add (justCompleted.Name, justCompleted);
                 
                if (PartialBlock != null)
                    PartialBlock.Add (new AnnotatedString (justCompleted.Name));

                else
                {
                    #if UnitTest
                    {
                        string str = "";

                        foreach (KeyValuePair<string, Block> entry in CompleteBlocks)
                        {
                            str += entry.Value.ToString ();
                            str += "\n\n";
                        }

                        Print?.Invoke (str);
                        //EventLog.WriteLine (str);
                    }

                    #else
                        BlockTerminationReason tr = justCompleted.Run ();

                        if (tr == BlockTerminationReason.ReturnEncountered)
                        {
                            PartialBlocks.Clear ();
                            CompleteBlocks.Clear ();
                            return BlockTerminationReason.ReturnEncountered;
                        }
                    #endif

                //    Print?.Invoke (CompleteBlocks.Count + " complete blocks\n");
               //     CompleteBlocks.Clear (); //????????????????????????????
                }
            }

            else
                PartialBlock.Add (astr);

            return BlockTerminationReason.Completed;
        }

        //*************************************************************************************

        public static void StartNewBlock (AnnotatedString astr)
        {
            string keyword = astr.FirstWord;

            switch (keyword)
            {
                case "for":
                    PartialBlocks.Push (new ForBlock (astr));
                    break;

                case "while":
                    PartialBlocks.Push (new WhileBlock (astr));
                    break;

                case "if":
                    PartialBlocks.Push (new IfBlock (astr));
                    break;

                case "switch":
                    PartialBlocks.Push (new SwitchBlock (astr));
                    break;

                default: throw new Exception ("Unrecognized block type: " + astr.Plain);
            }
        }

        //*************************************************************************************

        public static BlockTerminationReason RunBlock (AnnotatedString astr)
        {
            Block block = CompleteBlocks [astr.Plain];
            return block.Run ();
        }
    }
}
