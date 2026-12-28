using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PLCommon;
using PLWorkspace;
//using PLLibrary;

namespace PLMain
{
    internal partial class ExpressionTreeNode
    {
        //*******************************************************************************************
        //*******************************************************************************************

        // return true if all operands are same size or are scalars

        private bool AllOperandsSameSize (out int rows, out int cols)
        {
            rows = 1;
            cols = 1;

            // find first matrix operand. use it to set numb rows & cols
            foreach (ExpressionTreeNode op in Operands)
            {
                op.Evaluate ();

                if (op.Value is PLRMatrix || op.Value is PLCMatrix)
                {
                    rows = op.Value.Rows;
                    cols = op.Value.Cols;
                    break;
                }
            }

            foreach (ExpressionTreeNode op in Operands)
            {
                if (op.Value is PLRMatrix || op.Value is PLCMatrix)
                    if (op.Value.Rows != rows || op.Value.Cols != cols)
                        return false;
            }

            return true;
        }

        //*******************************************************************************************

        private List<int> ExpandSelection (PLVariable select)
        { 
            List<int> selection = new List<int> ();

            PLRMatrix selectRVect   = select as PLRMatrix; // actually a vector
            PLVMatrix selectVVect   = select as PLVMatrix;
            PLDouble  selectDouble  = select as PLDouble;
            PLInteger selectInteger = select as PLInteger;

            if (selectRVect  != null) 
            {
                for (int i = 0; i<selectRVect.Size; i++) 
                    selection.Add ((int) selectRVect [i] - 1); 
            }

            else if (selectVVect  != null) 
            {
                for (int i = 0; i<selectVVect.Size; i++)
                {
                    int index = -1;
                    PLVariable plv = selectVVect [0, i];

                    if      (plv is PLInteger) index = (plv as PLInteger).Data;
                    else if (plv is PLDouble)  index = (plv as PLDouble).DataAsInteger;
                    else throw new Exception ("Unsupported sub-matrix selection type: " + plv.GetType ());

                    selection.Add (index - 1); 
                }
            }

            else if (selectDouble != null) 
                selection.Add ((int) selectDouble.Data - 1); 

            else if (selectInteger != null) 
                selection.Add (selectInteger.Data - 1); 

            else
                throw new Exception ("Unsupported sub-matrix selection type: " + select.GetType ());

            return selection;
        }


        //*******************************************************************************************

        private void GetVariable (string variable)
        {
            Value = Workspace.Get (variable);            

            if (Value is PLScalar)
            { 
            // for a scalar check for operands. if any present, all must evaluate to 1
            //  - someScalar (1, 1) is OK
            //  - someScalar (2, 3) is an error
                bool error = false;

                foreach (ExpressionTreeNode node in Operands)
                {
                    PLVariable var = node.Value;

                    if (var is PLDouble)  {if ((var as PLDouble).Data != 1)  error = true;}
                    if (var is PLInteger) {if ((var as PLInteger).Data != 1) error = true;}
                }

                if (error)
                    throw new Exception ("Scalar read as a matrix must have all Indices equal 1");

                return;
            }

            if (Operands.Count == 0)
                return;    

            // save a copy of the input
            PLMatrix matValue  = Value as PLMatrix;

            if (matValue == null) 
                throw new Exception ("Cannot take submatrix of a scalar");

            bool srcIsRowVector = Value.IsRowVector;
            bool srcIsColVector = Value.IsColVector;

            //************************************************************************

            // A (3), A (5:9), A (:)

            if (Operands.Count == 1)
            {
                PLVariable select = Operands [0].Evaluate ();

                PLRMatrix selectVect   = select as PLRMatrix;
                PLVMatrix selectVect2  = select as PLVMatrix;

                PLDouble  selectDouble = select as PLDouble;
                PLString  selectString = select as PLString;
                PLInteger selectInt    = select as PLInteger;

                if (select is PLComplex)
                    throw new Exception ("Can't use a complex number as an index");

                if (selectString != null && selectString.Data == "All")
                {
                    Value = matValue.CollapseToColumn ();
                    return;
                }

                if (selectDouble != null)
                {
                    int i = (int)selectDouble.Data - 1;
                    Value = srcIsRowVector ? matValue.Get (0, i) : matValue.Get (i, 0);
                    return;
                }

                if (selectInt != null)
                {
                    int i = selectInt.Data - 1;
                    Value = srcIsRowVector ? matValue.Get (0, i) : matValue.Get (i, 0);
                    return;
                }

                // if is a PLVMatrix try to convert it to a real matrix and fall through
                // to that processing case
                if (selectVect2 != null)
                {
                    selectVect = new PLRMatrix (selectVect2.Rows, selectVect2.Cols);

                    for (int r=0; r<selectVect2.Rows; r++)
                    {
                        for (int c=0; c<selectVect2.Cols; c++)
                        {
                            PLVariable plv = selectVect2 [r, c];

                            if      (plv is PLDouble)  selectVect [r, c] = (plv as PLDouble).Data;
                            else if (plv is PLInteger) selectVect [r, c] = (plv as PLInteger).Data;
                            else throw new Exception ("Selection indices must be doubles or integers");
                        }
                    }
                }

                if (selectVect != null)
                {
                    if (srcIsRowVector)
                    {
                        if (Value is PLRMatrix) Value = new PLRMatrix (1, selectVect.Size);
                        else                    Value = new PLCMatrix (1, selectVect.Size);

                        for (int i = 0; i<selectVect.Size; i++)
                        {
                            PLVariable v = matValue.IsRowVector ? matValue.Get (0, (int) selectVect [0, i] - 1)
                                                                : matValue.Get ((int) selectVect [0, i] - 1, 0);

                            (Value as PLMatrix).Set (0, i, v);
                        }
                    }

                    else if (srcIsColVector)
                    {
                        if (Value is PLRMatrix) Value = new PLRMatrix (selectVect.Size, 1);
                        else                    Value = new PLCMatrix (selectVect.Size, 1);

                        for (int i = 0; i<selectVect.Size; i++)
                        { 
                            PLVariable v = matValue.IsRowVector ? matValue.Get (0, (int) selectVect [0, i] - 1)
                                                                : matValue.Get ((int) selectVect [0, i] - 1, 0);

                            (Value as PLMatrix).Set (i, 0, v);
                        }
                    }

                    else throw new Exception ("Error 1 extracting sub-matrix");

                    return;
                }

                throw new Exception ("Error 2 extracting sub-matrix");
            }

            //************************************************************************

            // A (3, 4), A (2:4, 5:7)

            else if (Operands.Count == 2)
            {
                PLVariable selectRows = Operands [0].Evaluate ();
                PLVariable selectCols = Operands [1].Evaluate ();

                List<int> rows = ExpandSelection (selectRows);
                List<int> cols = ExpandSelection (selectCols);

                if (rows.Count == 1 && cols.Count == 1)
                {
                    if (Value is PLRMatrix) 
                        Value = new PLDouble (matValue.Get (rows [0], cols [0]));

                    else if (Value is PLCMatrix) 
                        Value = new PLComplex (matValue.Get (rows [0], cols [0]));

                    else // PLVMatrix 
                        Value = matValue.Get (rows [0], cols [0]);
                }

                else
                { 
                    if      (Value is PLRMatrix) Value = new PLRMatrix (rows.Count, cols.Count);
                    else if (Value is PLCMatrix) Value = new PLCMatrix (rows.Count, cols.Count);
                    else                         Value = new PLVMatrix (rows.Count, cols.Count);

                    for (int r=0; r<rows.Count; r++)
                    {
                        for (int c=0; c<cols.Count; c++)
                        {
                            PLVariable v = matValue.Get (rows [r], cols [c]);
                            (Value as PLMatrix).Set (r, c, v);
                        }
                    }
                }
            }
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_Logical_And ()
        {
            bool val = true;

            foreach (ExpressionTreeNode node in Operands)
            {
                if      (node.Value is PLDouble)  val &= ((node.Value as PLDouble).Data  != 0);
                else if (node.Value is PLInteger) val &= ((node.Value as PLInteger).Data != 0);
                else if (node.Value is PLBool)    val &=  (node.Value as PLBool).Data;
                else throw new Exception ("Logical AND argument type error");
                Value = new PLBool (val);
            }
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_Logical_Not ()
        {
            try
            { 
                PLBool op = new PLBool (Operands [0].nodeValue);
                Value = new PLBool (!op.Data);
            }

            catch (Exception)
            {
                throw new Exception ("Error converting operand to a boolean");
            }
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_Logical_Or ()
        {
            bool val = false;

            foreach (ExpressionTreeNode node in Operands)
            {
                if      (node.Value is PLDouble)  val |= ((node.Value as PLDouble).Data  != 0);
                else if (node.Value is PLInteger) val |= ((node.Value as PLInteger).Data != 0);
                else if (node.Value is PLBool)    val |=  (node.Value as PLBool).Data;
                else throw new Exception ("Logical OR argument type error");
                Value = new PLBool (val);
            }
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_EqualityTest ()
        {
            if (Operands.Count != 2) 
                throw new Exception ("Equality test requires two operands");
            
            bool failFlag = false;

            double v1 = PLVariable.ToNumber (Operands [0].Value, ref failFlag);
            double v2 = PLVariable.ToNumber (Operands [1].Value, ref failFlag);

            if (failFlag == true)
                throw new Exception ("Inequality test argument type error");

            Value = new PLBool (v1 == v2);
        }
        
        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_Inequality ()
        {
            if (Operands.Count != 2) 
                throw new Exception ("Inequality test requires two operands");
            
            bool failFlag = false;

            double v1 = PLVariable.ToNumber (Operands [0].Value, ref failFlag);
            double v2 = PLVariable.ToNumber (Operands [1].Value, ref failFlag);

            if (failFlag == true)
                throw new Exception ("Inequality test argument type error");

            Value = new PLBool (v1 != v2);
        }

        //*******************************************************************************************
        //*******************************************************************************************

        // Operator_Equal, 3 cases:
        //      [out1, out2] = someFunction (in1, in2, in3); % multi-output function
        //      A (3:7) = 13:17; % submatrix overwrite
        //      everything else

        private void Operator_Equal ()
        {
            if (Operands.Count != 2)
                throw new Exception ("Equal Operator needs two operands");
                        
            ExpressionTreeNode LHS = Operands [0]; // left hand side
            ExpressionTreeNode RHS = Operands [1]; // right hand side

            //Common.EventLog.WriteLine ("Operator_Equal");

            //***********************************************************************

            // [out1, out2] = someFunction (in1, in2, in3);

            if (LHS.NodeType == TokenType.BracketsFuncOut)
            {
                // get the names of the caller's actual output variables
                List<string> callersOutputArgs = new List<string> ();

                foreach (ExpressionTreeNode op in LHS.Operands)
                    callersOutputArgs.Add (op.Operator);

                // the function's results are stored in the RHS Value
                PLList functionOutputData = RHS.Value as PLList;

                if (functionOutputData == null)
                    throw new Exception ("No function output data");
                    
                // will copy as many output args as caller wants.
                if (functionOutputData.Count < callersOutputArgs.Count)
                    throw new Exception ("Function does not output " + callersOutputArgs.Count + " args");

                // create a variable for each name, assign the appropriate vale and place in Workspace
                for (int i=0; i<callersOutputArgs.Count; i++)
                {
                    PLVariable oneFunctionOutput = functionOutputData [i];
                    oneFunctionOutput.Name       = callersOutputArgs  [i];

                    Workspace.Add (oneFunctionOutput);
                }

                Value = RHS.Value;
                Value.Name = RHS.Operator;
                return;
            }

            //***********************************************************************

            // A (3:7) = 13:17;

            string lhsName  = LHS.Operator;
            bool isSubmatrixOverwrite = IsExistingMatrix (lhsName) && Operands [0].Operands.Count > 0;

            if (isSubmatrixOverwrite)
            {
                //Common.EventLog.WriteLine ("submatrix overwrite " + lhsName);
                OverwriteExistingMatrix (lhsName);
                Value = Workspace.Get (lhsName);
                return;
            }

            //***********************************************************************

            if (Operands [1].Value is PLList)
            {
                PLList pll = Operands [1].Value as PLList;

                //if (pll.Count != 1)
                //    throw new Exception ("Expected and actual function output counts don't match");

                Value = pll [0];
            }

            else
                Value = Operands [1].Value;

            Value.Name = Operands [0].Operator;
            Workspace.Add (Value);
        }

        //*******************************************************************************************

        private bool IsExistingMatrix (string name)
        {
            if (Workspace.IsVariable (name) == false) return false;
            return Workspace.Get (name) is PLMatrix;
        }

        private void OverwriteExistingMatrix (string name)
        {
            PLMatrix LeftSide = Workspace.Get (name) as PLMatrix;

            if (LeftSide != null) // left side is a matrix
            {
                if (Operands [0].Operands.Count > 0) // left side is a sub-matrix
                {
                    PLVariable overwriteData = Operands [1].Value;  // new data to replace some of the old
                    PLDouble overwrite1 = overwriteData as PLDouble;
                    PLRMatrix overwrite2 = overwriteData as PLRMatrix;


                    PLVariable r; // rows to overwrite
                    PLVariable c; // cols to overwrite

                    if (Operands [0].Operands.Count == 1 && LeftSide.Rows == 1)
                    {
                        r = new PLDouble (1);
                        c = Operands [0].Operands [0].Value;
                    }

                    else if (Operands [0].Operands.Count == 1 && LeftSide.Cols == 1)
                    {
                        r = Operands [0].Operands [0].Value;
                        c = new PLDouble (1);
                    }

                    else if (Operands [0].Operands.Count == 2)
                    {
                        r = Operands [0].Operands [0].Value; // rows to overwrite
                        c = Operands [0].Operands [1].Value; // cols to overwrite
                    }

                    else
                        throw new Exception ("Left side operand error");

                    PLDouble rr  = r as PLDouble;
                    PLDouble cc  = c as PLDouble;
                    PLRMatrix rrr = r as PLRMatrix;
                    PLRMatrix ccc = c as PLRMatrix;

                    List<int> rows = new List<int> (); // to be overwritten
                    List<int> cols = new List<int> ();

                    if (rr != null) rows.Add ((int) rr.Data);
                    else for (int i = 0; i<rrr.Size; i++) rows.Add ((int)rrr [0, i]);
                        
                    if (cc != null) cols.Add ((int) cc.Data);
                    else for (int i = 0; i<ccc.Size; i++) cols.Add ((int)ccc [0, i]);

                    Workspace.OverwriteSubmatrix (name,               // name of matrix already in workspace
                                                  rows [0], cols [0], // 1-based
                                                  overwriteData);     // new data to overwrite some of old
                }
            }
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_GreaterTest ()
        {
            if (Operands.Count != 2) 
                throw new Exception ("GT test requires two operands");
            
            bool failFlag = false;

            double v1 = PLVariable.ToNumber (Operands [0].Value, ref failFlag);
            double v2 = PLVariable.ToNumber (Operands [1].Value, ref failFlag);

            if (failFlag == true)
                throw new Exception ("GT test argument type error");

            Value = new PLBool (v1 > v2);
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_GreaterOrEqualTest ()
        {
            if (Operands.Count != 2) 
                throw new Exception ("GE test requires two operands");
            
            bool failFlag = false;

            double v1 = PLVariable.ToNumber (Operands [0].Value, ref failFlag);
            double v2 = PLVariable.ToNumber (Operands [1].Value, ref failFlag);

            if (failFlag == true)
                throw new Exception ("GE test argument type error");

            Value = new PLBool (v1 >= v2);
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_LessTest ()
        {
            if (Operands.Count != 2) 
                throw new Exception ("LT test requires two operands");
            
            bool failFlag = false;

            double v1 = PLVariable.ToNumber (Operands [0].Value, ref failFlag);
            double v2 = PLVariable.ToNumber (Operands [1].Value, ref failFlag);

            if (failFlag == true)
                throw new Exception ("LT test argument type error");

            Value = new PLBool (v1 < v2);
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_LessOrEqualTest ()
        {
            if (Operands.Count != 2) 
                throw new Exception ("LE test requires two operands");
            
            bool failFlag = false;

            double v1 = PLVariable.ToNumber (Operands [0].Value, ref failFlag);
            double v2 = PLVariable.ToNumber (Operands [1].Value, ref failFlag);

            if (failFlag == true)
                throw new Exception ("LE test argument type error");

            Value = new PLBool (v1 <= v2);
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_Plus ()
        {
            Value = Operands [0].Evaluate ();

            for (int i=1; i<Operands.Count; i++)
                Value += Operands [i].Value;
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_Minus ()
        {
                Value = Operands [0].Value;
                            
                for (int i=1; i<Operands.Count; i++)
                        Value -= Operands [i].Value;
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_Divide ()
        {
            Value = Operands [0].Evaluate ();

            for (int i = 1; i<Operands.Count; i++)
            {
                Operands [i].Evaluate ();
                Value /= Operands [i].Value;
            }
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_DotDivide ()
        {
            Value = InternalFunctions.DotDivide (Operands [0].Value, Operands [1].Value);

            for (int i = 2; i<Operands.Count; i++)
                Value = InternalFunctions.DotDivide (Value, Operands [i].Evaluate ());
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_Multiply ()
        {
            Value = Operands [0].Value * Operands [1].Value;

            for (int i = 2; i<Operands.Count; i++)
                Value *= Operands [i].Value;
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_DotMultiply ()
        {
            Value = InternalFunctions.DotTimes (Operands [0].Value, Operands [1].Value);

            for (int i = 2; i<Operands.Count; i++)
                Value = InternalFunctions.DotTimes (Value, Operands [i].Value);
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_Exponent ()
        {
            Value = Operands [0].Value ^ Operands [1].Value;
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_DotExponent ()
        {
            Value = Operands [0].Value ^ Operands [1].Value;
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_RowVectorElements ()
        {
            PLList values = new PLList ();

            foreach (ExpressionTreeNode node in Operands)
                values.Add (node.Evaluate ());

            Value = InternalFunctions.RowVector (values);
        }

        //*******************************************************************************************
        //*******************************************************************************************

        private void Operator_RowVectorIterator ()
        {
            if (Operands.Count == 0)
            {
                Value = new PLString ("All");
            }

            else
            {
                double start, step, stop;

                PLDouble op1 = new PLDouble (Operands [0].Value);
                PLDouble op2 = new PLDouble (Operands [1].Value);
                start = op1.Data;

                if (Operands.Count == 2)
                {
                    step  = 1;
                    stop  = op2.Data;
                }
                else if (Operands.Count == 3)
                {
                    PLDouble op3 = new PLDouble (Operands [2].Value);
                    step = op2.Data;
                    stop = op3.Data;
                }
                else
                    throw new Exception ("Syntax error at \":\", operands");

                Value = InternalFunctions.RowVector (start, step, stop);
            }
        }

        //*******************************************************************************************

        private void Operator_ColVectorElements ()
        {
            PLList ops = new PLList ();

            foreach (ExpressionTreeNode node in Operands)
                ops.Add (node.Value);

            Value = InternalFunctions.ColVector (ops);
        }

        //*******************************************************************************************


    }
}
