using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Common;
using PLCommon;
using PLWorkspace;

namespace PLMain
{
    internal partial class ExpressionTreeNode
    {
        //*************************************************************************************************
        //*************************************************************************************************

        internal void BuildNodeFrom_List (TokenSet tokens)
        {

            //Console.WriteLine ("BuildNodeFrom_List of tokens:");
            //foreach (IToken it in tokens)
            //    Console.WriteLine (it.ToString ());
            //Console.WriteLine ();

            int lowestPriority = 999;
            int index = -1;

            for (int i = 0; i<tokens.Count; i++) // find lowest priority operator. if a tie, take the right-most one
            {
                bool isEqualSign = tokens [i].Type == TokenType.EqualSign;
                bool isBinOp     = tokens [i].Type == TokenType.BinaryOperator;

                if (isEqualSign || isBinOp)
                {
                    AnnotatedString oper = tokens [i].AnnotatedText;

                    int priority = isEqualSign ? 0 : TokenUtils.GetBinOpPriority (oper.Plain);

                    // two operators, equals and exponent, are evaluated right-to-left. e.g.: 2 ^ 3 ^ 4 evaluated as: 2 ^ (3 ^ 4)
                    // This priority adjustment increases priority as we move to the right so that happens

                    if (oper [0].IsEqualSign)
                        priority += i;

                    if (oper [0].IsExponent)
                        priority += i;

                    if (lowestPriority >= priority)
                    {
                        lowestPriority = priority;
                        index = i;
                    }
                }
            }

            if (index == -1) // no operator found, build and print error message
            {
                string str = "";

                foreach (Token t in tokens)
                    str += t.AnnotatedText.Plain + " ";

                throw new Exception ("Error: No operators found in expression: " + str);
            }

            Operator = tokens [index].AnnotatedText.Plain;
            NodeType = tokens [index].Type;

            //Console.WriteLine ("Operator: " + Operator + " Type: " + NodeType);

            TokenSet left  = new TokenSet ();
            TokenSet right = new TokenSet ();

            for (int i = 0; i<tokens.Count; i++)
            {
                if (i < index) left.Add (tokens [i]);
                if (i > index) right.Add (tokens [i]);
            }


            //Console.WriteLine ("left operand:");
            //foreach (IToken it in left)
            //    Console.WriteLine (it.ToString ());
            //Console.WriteLine ();

            //Console.WriteLine ("right operand:");
            //foreach (IToken it in right)
            //    Console.WriteLine (it.ToString ());
            //Console.WriteLine ();

            //Console.WriteLine ("-------------------------------");


            Operands.Add (new ExpressionTreeNode (left));
            Operands.Add (new ExpressionTreeNode (right));
        
            //Console.WriteLine ("leaving BuildNodeFrom_List, " + tokens.Count + " tokens, " + Operands.Count + " operands");    
        }

        //*************************************************************************************************
        //*************************************************************************************************

        void BuildNodeFrom_GroupingParens (TokenSet tokens)
        {
            //
            // remove leading and trailing parens
            //
            
            //tokens [0].StripOuter ();
            AnnotatedString as1 = tokens [0].AnnotatedText;
            AnnotatedString as2 = AnnotatedString.RemoveWrapper (as1);

            //
            // parse what's left
            //
            TokenParsing parser = new TokenParsing ();
            ConstructorCommon (parser.StringToTokens (as2));
        }

        //*************************************************************************************************
        //*************************************************************************************************

        // passed a single token of the form: [xxxxxx]

        void BuildNodeFrom_Brackets (TokenSet tokens)
        {
            TokenParsing parser = new TokenParsing ();

            NodeType = tokens [0].Type;

            switch (NodeType)
            {
                case TokenType.BracketsColon:
                {
                    Operator = "RowVectorIterator";
                    List<string> args = parser.SplitBracketArgs_Colon (tokens [0].AnnotatedText);

                    foreach (string str in args)
                        Operands.Add (new ExpressionTreeNode (str));
                }
                break;

                case TokenType.BracketsComma:
                {
                    Operator = "RowVectorElements";
                    List<string> args = parser.SplitBracketArgs_Comma (tokens [0].AnnotatedText);

                    foreach (string str in args)
                        Operands.Add (new ExpressionTreeNode (str));
                }
                break;

                case TokenType.BracketsFuncOut: // a type of BracketsComma
                {
                    Operator = "FunctionOut";
                    List<string> args = parser.SplitBracketArgs_Comma (tokens [0].AnnotatedText);

                    foreach (string str in args)
                    { 
                        // create variables that will be over writen.
                        // workaround for bug to be fixed later
                        PLDouble t = new PLDouble (str, 0);
                        Workspace.Add (t);
                        Operands.Add (new ExpressionTreeNode (str));
                    }
                }
                break;

                case TokenType.BracketsSemi:
                {
                    Operator = "ColVectorElements";
                    List<string> args = parser.SplitBracketArgs_Semi (tokens [0].AnnotatedText);

                    foreach (string str in args)
                    {
                        string edited = EnsureRowVector (str);
                        //AnnotatedString edited = args.GetOldest ();
                        
                        string pl = edited;//.Plain;
                        if (pl [pl.Length-1] == ';')
                            pl = pl.Remove (pl.Length-1);
                        edited = pl;// new AnnotatedString (pl);

                        Operands.Add (new ExpressionTreeNode (edited));
                    }
                }
                break;





                case TokenType.Brackets:
                case TokenType.BracketsSpace:
                {
                    Operator = "RowVectorElements";
                    string tmp = tokens [0].AnnotatedText.Plain;
                    List<string> args = parser.SplitBracketArgs_Space (tokens [0].AnnotatedText);

                    foreach (string str in args)
                    {
                       // AnnotatedString str = astr;

                        if (str.Length > 0)        //   <==========================================================
                            Operands.Add (new ExpressionTreeNode (str));
                    }
                }
                break;

                default: throw new Exception ("Unrecognized bracket syntax: " + tokens [0].AnnotatedText.Plain);
            }
        }

        //*************************************************************************************************
        //*************************************************************************************************

        // Add outer brackets if original string doesn't have tham

        AnnotatedString EnsureRowVector (AnnotatedString orig)
        {
            AnnotatedString edited = orig.TrimmedSubstring (0, orig.CharacterCount);

            if (edited [0].IsOpenBracket == false)
            {
                edited = AnnotatedString.AddOuterBrackets (edited);
            }

            return edited;
        }

        string EnsureRowVector (string orig)
        {
            string edited = orig.Trim ();

            if (edited [0] != '[')
            {
                edited = '[' + edited + ']';
            }

            return edited;
        }

        //*************************************************************************************************
        //*************************************************************************************************

        void BuildNodeFrom_Numeric (TokenSet tokens)
        {
            bool valid = double.TryParse (tokens [0].AnnotatedText.Plain, out double scalar);

            if (valid)
            {
                NodeType = TokenType.Numeric;
                Value = new PLDouble (scalar);
            }
            else
               throw new Exception (string.Format ("Numeric token {0} has invalid value", tokens [0].AnnotatedText.Plain));
        }

        //*************************************************************************************************
        //*************************************************************************************************

        void BuildNodeFrom_VariableName (TokenSet tokens)
        {
            Operator = tokens [0].AnnotatedText.Plain;
            NodeType = tokens [0].Type;

            if (tokens.Count > 1)
                for (int i = 1; i<tokens.Count; i++)
                    Operands.Add (new ExpressionTreeNode (tokens [i].AnnotatedText));
        }

        //*************************************************************************************************
        //*************************************************************************************************

        void BuildNodeFrom_ZeroArgFunction (TokenSet tokens)
        {
            Operator = tokens [0].AnnotatedText.Plain;
            NodeType = tokens [0].Type;

            //if (tokens.Count > 1)
            //    for (int i = 1; i<tokens.Count; i++)
            //        Operands.Add (new ExpressionTreeNode (tokens [i].AnnotatedText));
        }

        //*************************************************************************************************
        //*************************************************************************************************

        void BuildNodeFrom_String (TokenSet tokens)
        {
            NodeType = tokens [0].Type;
            Value = new PLString (tokens [0].AnnotatedText.Plain);
        }

        //*************************************************************************************************
        //*************************************************************************************************

        // an operator with no operands

        void BuildNodeFrom_Operator (TokenSet tokens)
        {
            Operator = tokens [0].AnnotatedText.Plain;
            NodeType = tokens [0].Type;
        }

        //*************************************************************************************************
        //*************************************************************************************************

        void BuildNodeFrom_FunctionPair (IToken tokens)
        {
            if (tokens is TokenPair == false)
                throw new Exception ("BuildNodeFrom_FunctionPair must be passed a token pair. Got " + tokens.AnnotatedText.Plain);

            TokenParsing parser = new TokenParsing ();
            TokenPair Pair = tokens as TokenPair;

            Operator = Pair.Get1.AnnotatedText.Plain;
            NodeType = Pair.Get1.Type;

            switch (Pair.Get2.Type)
            {
                case TokenType.GroupingParens:
                case TokenType.FunctionParens:
                {
                    List<string> args = parser.SplitFunctionArgs (Pair.Get2.AnnotatedText);

                    foreach (string str in args)
                        Operands.Add (new ExpressionTreeNode (str));
                }
                break;

                case TokenType.VariableName:
                {
                    Operands.Add (new ExpressionTreeNode (Pair.Get2.AnnotatedText));
                }
                break;

                case TokenType.Pair:
                {
                    throw new Exception ("BuildNodeFrom_FunctionPair, TokenType.Pair not implemented");
                    //List<Token> tok = new List<Token> () { tokens.t1 };
                    //Operands.Add (new ExpressionTreeNode (tok));
                }
                //break;
                
                case TokenType.BracketsComma:
                {
                    List<string> tok = parser.SplitBracketArgs_Comma (Pair.Get2.AnnotatedText);

                    foreach (string str in tok)
                        Operands.Add (new ExpressionTreeNode (str));
                }
                break;

                case TokenType.BracketsColon:
                {
                    List<string> tok = parser.SplitBracketArgs_Colon (Pair.Get2.AnnotatedText);

                    foreach (string str in tok)
                        Operands.Add (new ExpressionTreeNode (str));
                }
                break;

                case TokenType.BracketsSemi:
                {
                    List<string> tok = parser.SplitBracketArgs_Semi (Pair.Get2.AnnotatedText);

                    foreach (string str in tok)
                        Operands.Add (new ExpressionTreeNode (str));
                }
                break;

                case TokenType.BracketsSpace:
                {
                    List<string> tok = parser.SplitBracketArgs_Space (Pair.Get2.AnnotatedText);

                    foreach (string str in tok)
                        Operands.Add (new ExpressionTreeNode (str));
                }
                break;

                //case TokenType.String:
                //{

                //}
                //break;

                default: throw new Exception ("BuildNodeFrom_FunctionPair, Unsupported token type " + Pair.Get2.Type);
            }
        }

        //*************************************************************************************************
        //*************************************************************************************************

        void BuildNodeFrom_SubmatrixPair (TokenPair Pair)
        {
            //Console.WriteLine ("\nBuildNodeFrom_SubmatrixPair: " + Pair.ToString ());

            Operator = Pair.Get1.AnnotatedText.Plain;
            NodeType = Pair.Get1.Type;

            string variableName = Operator;

            TokenParsing parsing = new TokenParsing ();
            List<string> args = parsing.SplitSubmatrixArgs (Pair.Get2.AnnotatedText);

            if (args.Count > 2)
                throw new Exception ("Too many indices for variable: " + variableName);

            //for (int i=0; i<args.Count; i++)
            //    Console.WriteLine (i + ": " + args [i].Plain);

            PLVariable prows = Workspace.EvaluateFunction ("rows", variableName);
            int rows = (prows as PLInteger).Data;

            PLVariable pcols = Workspace.EvaluateFunction ("cols", variableName);
            int cols = (pcols as PLInteger).Data;

         // bool IsMatrix    = rows >  1 && cols >  1;
            bool IsRowVector = rows == 1 && cols > 1;
            bool IsColVector = rows >  1 && cols == 1;
            bool IsVector    = IsRowVector || IsColVector;

            // read vectors as if they are 2D matrices. if user supplies 2 args, subsequent
            // code will verify the extra avaluates to 1
            if (IsVector && args.Count == 1)
            {
                if (IsRowVector)
                    args.Insert (0, "1");

                else // must be col vector
                    args.Add ("1");
            }

            Operands.Add (new ExpressionTreeNode (args [0]));
            Operands.Add (new ExpressionTreeNode (args [1]));
        }
    }
}

        //    if (IsRowVector)
        //    {
        //        int selectIndex = 0;

        //        // if 2 args, first must evaluate to 1
        //        if (args.Count == 2)
        //        {
        //            selectIndex = 1;
        //            string str2 = args [0];
        //            ExpressionTreeNode node = new ExpressionTreeNode (str2);
        //            PLVariable nodeValue = node.Value;

        //            if (nodeValue is PLScalar)
        //            { 
        //                if ((nodeValue as PLScalar).DataAsDouble != 1)
        //                    throw new Exception ("If two args used for row vector, first must be scalar 1: " + variableName);
        //            }
        //            else
        //                throw new Exception ("If two args used for row vector, first must be 1: " + variableName);
        //        }

        //        string str = args [selectIndex];
        //        Operands.Add (new ExpressionTreeNode (str));
        //    }

        //    else if (IsColVector)
        //    {
        //        if (args.Count != 1)
        //            throw new Exception ("Extract from vector requires one arg: " + variableName);

        //        string str = args [0];
        //        Operands.Add (new ExpressionTreeNode (str));
        //    }

        //    else if (IsMatrix)
        //    {
        //        if (args.Count == 2)
        //        {
        //            Operands.Add (new ExpressionTreeNode (args [0]));
        //            Operands.Add (new ExpressionTreeNode (args [1]));
        //        }

        //        else 
        //            throw new Exception ("Extract from matrix requires two args: " + variableName);
        //    }

        //    else
        //        throw new Exception ("DDD Error extracting submatrix from: " + variableName);
        //}
    //}
//}

