using System;
using System.Windows;
using System.Windows.Controls;

using PLCommon;

namespace PLMain
{
    public class ExpressionTree
    {
        readonly ExpressionTreeNode tree;
        readonly string originalExpression;

        private bool supressPrinting = false;
        public  bool SupressPrinting {get {return supressPrinting;} private set {supressPrinting = value;}}

        static public bool ShowParsingTokens = false;
        static public bool ShowExprTree = false;
        static private int Counter = 0;

        public ExpressionTree (AnnotatedString expression)
        {
            originalExpression = expression.Plain;

            try
            { 
                //Common.EventLog.WriteLine ("ExpressionTree ctor: " + expression.Plain);

                SupressPrinting = expression.SupressPrinting;

                tree = new ExpressionTreeNode (expression);
                Compact ();

                if (ShowParsingTokens == false && ShowExprTree == false)
                    return;

                Counter++;

                if (ShowParsingTokens)
                {
                    // this runs a copy of the actual parsing code
                    TokenParsing parsing = new TokenParsing ();
                    parsing.StringToTokens (expression);

                    TextBox tb = new TextBox ();

                    // first pass
                    TokenSet tokens = parsing.InitialParsing;
                    tb.Text += "Initial:\n";
                    foreach (IToken tok in tokens) tb.Text += tok.ToString () + "\n";

                    // second pass
                    tokens = parsing.FinalParsing;
                    tb.Text += "\nFinal:\n";
                    foreach (IToken tok in tokens) tb.Text += tok.ToString () + "\n";

                    Window win = new Window
                    {
                        Content = tb,
                        Title   = "Token Parsing " + Counter,
                        SizeToContent = SizeToContent.WidthAndHeight,
                    };

                    win.Show ();
                }

                if (ShowExprTree)
                {
                    TreeView tv = new TreeView ();
                    tv.Items.Add (BuildTreeView ());
                    Window win = new Window
                    {
                        Content = tv,
                        Title   = "Expression Tree " + Counter,
                        Width   = 400,
                        Height  = 300
                    };

                    win.Show ();
                }
            }

            catch (Exception ex)
            {
                throw new Exception (ex.Message);
                //throw new Exception ("ExpressionTree build failed for " + originalExpression + " , " + ex.Message + "\n");
            }
        }

        //******************************************************************************

        // this is public so unit test can show tree view

        public TreeViewItem BuildTreeView ()
        {
            TreeViewItem treeView = new TreeViewItem ();

            string headerString = "";

            if (tree.Operator.Length > 0)
                headerString += tree.Operator + ", " + tree.NodeType.ToString ();

            if (tree.ValueValid)
                headerString += ", Value = " + tree.Value.ToString ();

            treeView.Header = headerString;

            foreach (ExpressionTreeNode node in tree.Operands)
                node.BuildTreeView (treeView);

            treeView.ExpandSubtree ();

            return treeView;
        }

        //******************************************************************************

        // this is necessary for A:B:C expressions ouside of brackets, streamlines other trees

        void Compact ()
        {
            tree.Compact ();
        }

        //******************************************************************************

        public PLVariable Evaluate ()
        {
            PLVariable answer;

            try
            {
                answer = tree.Evaluate ();

                if (ShowExprTree)
                {
                    TreeView tv = new TreeView ();
                    tv.Items.Add (BuildTreeView ());
                    Window win = new Window
                    {
                        Content = tv,
                        Title   = "Expression Tree after Evaluate" + Counter,
                        Width   = 400,
                        Height  = 300
                    };

                    win.Show ();
                }
            }

            catch (Exception ex)
            {
                throw new Exception ("Error evaluating " + originalExpression + ", " + ex.Message + "\n");
            }

            return answer;
        }
    }
}
