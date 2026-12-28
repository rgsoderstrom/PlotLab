using System;
using System.Collections.Generic;
using System.Windows.Controls;

using PLCommon;
using PLLibrary;

namespace PLMain
{
    internal partial class ExpressionTreeNode
    {
        public TokenType NodeType;// = TokenType.None;

        public string                   Operator = "";
        public List<ExpressionTreeNode> Operands = new List<ExpressionTreeNode> ();

        private PLVariable nodeValue = null;
        public bool ValueValid {get {return nodeValue != null;}}

        public PLVariable Value 
        { 
            get
            {
                if (ValueValid) return nodeValue;
                else return Evaluate ();
            }

            set
            {
                nodeValue = value;
            }
        }

        //******************************************************************************************
        //******************************************************************************************
        //******************************************************************************************

    //    public static PrintFunction PF = null;
        public int NodeCounter = 0; // too many nodes in one tree will cause an exception

        //
        // public ctor used to construct root node
        //
        public ExpressionTreeNode (AnnotatedString expr)
        {
            //Common.EventLog.WriteLine ("ExpressionTreeNode ctor from astr: " + expr.Plain);

            TokenParsing parsing = new TokenParsing ();
            TokenSet tokens = parsing.StringToTokens (expr);

            ConstructorCommon (tokens);
            Compact ();
        }

        public ExpressionTreeNode (string str) : this (new AnnotatedString (str))
        {

        }

        ExpressionTreeNode (TokenSet tokens)
        {
            //Common.EventLog.WriteLine ("ExpressionTreeNode ctor from TokenSet");

            ConstructorCommon (tokens);
            Compact ();
        }

        //***************************************************************************************
        //***************************************************************************************
        //***************************************************************************************

        //
        // Invoked by both constructors
        //
        void ConstructorCommon (TokenSet tokens)
        {
            //Common.EventLog.WriteLine ("ConstructorCommon tokens:");

            //foreach (IToken tk in tokens)
                //Common.EventLog.WriteLine ("  " + tk.ToString ());

            if (NodeCounter++ > 1000)
            {
                throw new Exception ("Too many nodes in expression tree");
            }

            try
            {
                if (tokens.Count == 0) throw new Exception ("Token count == 0");

                //********************************************************************************

                else if (tokens.Count == 1)
                {
                    switch (tokens [0].Type)
                    {
                       case TokenType.GroupingParens:  // e.g. (a * b + c) 
                            BuildNodeFrom_GroupingParens (tokens);
                            break;

                        case TokenType.Brackets:
                        case TokenType.BracketsColon:
                        case TokenType.BracketsComma:
                        case TokenType.BracketsSemi:
                        case TokenType.BracketsSpace:
                        case TokenType.BracketsFuncOut:
                            BuildNodeFrom_Brackets (tokens);                                
                            break;
                       
                        case TokenType.Numeric:  // scalar 
                            BuildNodeFrom_Numeric (tokens);
                            break;

                        case TokenType.Undefined:
                        case TokenType.VariableName:  // symbolic name for a variable or constant
                            BuildNodeFrom_VariableName (tokens);
                            break;

                        case TokenType.Alphanumeric:
                            throw new Exception ("Not found: " + tokens [0].AnnotatedText.Plain);

                        case TokenType.Operator:
                            BuildNodeFrom_Operator (tokens);
                            break;

                        case TokenType.String:
                            BuildNodeFrom_String (tokens);
                            break;

                        case TokenType.ZeroArgFunction:
                            BuildNodeFrom_ZeroArgFunction (tokens);
                            break;

                        case TokenType.Pair:
                        {
                            switch ((tokens [0] as TokenPair).PairType)
                            {
                                case TokenPairType.FunctionWithArgs:
                                    BuildNodeFrom_FunctionPair (tokens [0] as TokenPair);
                                    break;

                                case TokenPairType.Submatrix:
                                    BuildNodeFrom_SubmatrixPair (tokens [0] as TokenPair);
                                    break;
                            }
                        }
                        break;

                        default:
                            throw new Exception (string.Format ("Token Type {0} not supported", tokens [0].Type));
                    }
                }

                //********************************************************************************

                else if (tokens.Count == 2)
                {
                    if (tokens [0].Type == TokenType.Undefined && tokens [1].Type == TokenType.GroupingParens)
                    {
                        throw new Exception ("Undefined function or matrix: " + tokens [0].AnnotatedText.Plain);
                    }

                    string str = "\nToken count == 2. Tokens:\n";
                    str += "  " + tokens [0].ToString () + "\n";
                    str += "  " + tokens [1].ToString () + "\n";

                    throw new Exception (str);
                }

                //********************************************************************************

                // count >= 3

                else
                {
                    BuildNodeFrom_List (tokens);
                }
            }

            catch (NotImplementedException ex)
            {
                throw new Exception ("Not implemented: " + ex.Message);
                //throw new Exception (string.Format ("ExpressionNode ctor exception: {0}", ex.Message));
            }

            catch (Exception ex)
            {
                throw new Exception (string.Format ("{0}", ex.Message));
                //throw new Exception (string.Format ("ExpressionNode ctor exception: {0}", ex.Message));
            }
        }

        //*******************************************************************************************

        public void BuildTreeView (TreeViewItem tree)
        {
            TreeViewItem node = new TreeViewItem ();

            tree.Items.Add (node);

            string headerString = "?";

            if (Operator.Length > 0)
                headerString = Operator + ", " + NodeType.ToString ();

            else if (ValueValid)
                headerString = Value.ToString () + ", " + NodeType.ToString ();

            node.Header = headerString;

            foreach (ExpressionTreeNode etn in Operands)
                etn.BuildTreeView (node);
        }

        //*******************************************************************************************

    // fails for expressions of the form: 1000 / (10 / 2)
    //  static List<string> CanCompact = new List<string> () { "+", ":", "/", "Comma"};
        static List<string> CanCompact = new List<string> () { "+", ":", "Comma"};

        internal void Compact ()
        {
            // list of nodes to be "compacted"
            List<ExpressionTreeNode> cp = new List<ExpressionTreeNode> ();

            foreach (ExpressionTreeNode node in Operands)
            {
                node.Compact ();

                if (CanCompact.Contains (Operator))
                {
                    if (node.Operator == Operator)
                    {
                        cp.Add (node);
                    }
                }
            }

       //     string exp = expression; // temp for debug

            List<ExpressionTreeNode> newOperands = new List<ExpressionTreeNode> ();

            foreach (ExpressionTreeNode op in Operands)
            {
                // if "op" is in "cp", add its children, else add "op"

                if (cp.Contains (op))
                {
                    newOperands.AddRange (op.Operands);
                }
                else
                {
                    newOperands.Add (op);
                }
            }

            Operands = newOperands;
        }
    }
}
