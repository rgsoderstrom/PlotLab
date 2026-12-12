using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommonMath;

//
// Matrix of any PLVariables
//

namespace PLCommon
{
    public class PLVMatrix : PLMatrix
    {
        public PLVariable [][] Data;

        public PLVMatrix (int r, int c)
        {
            Data = new PLVMatrix [r][];

            for (int i=0; i<r; i++)
                Data [i] = new PLVariable [c];
        }

        public override PLVariable Get (int row, int col)
        {
            return Data [row][col];
        }

        public override void Set (int row, int col, PLVariable plv)
        {
            Data [row][col] = plv;
        }

        public List<PLVariable> ReadByColumn ()
        {
            List<PLVariable> results = new List<PLVariable> (Rows * Cols);

            for (int j = 0; j<Cols; j++)
            {
                for (int i = 0; i<Rows; i++)
                    results.Add (Data [i][j]);
            }

            return results;
        }

        public override PLMatrix CollapseToColumn ()
        {
            PLVMatrix result = new PLVMatrix (Size, 1);

            List<PLVariable> data = ReadByColumn ();

            for (int i = 0; i<Size; i++)
            {
                result.Data [i][0] = data [i];
            }

            return result;
        }
    }
}
