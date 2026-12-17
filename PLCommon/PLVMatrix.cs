using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PLCommon;

//
// Matrix of any PLVariables
//

namespace PLCommon
{
    public class PLVMatrix : PLMatrix
    {
        //
        // implemented as a List<> of PLLists
        //
        private List<PLList>Data;

        private int dataRows;
        private int dataCols;



        public PLVMatrix (int rows, int cols)
        {
            dataRows = rows;
            dataCols = cols;

            Data = new List<PLList> (Rows); 

            for (int r=0; r<Rows; r++)
            {
                PLList nextRow = new PLList ();

                for (int c=0; c<cols; c++)
                    nextRow.Add (new PLDouble (0));   // placeholder. can be overwritten by 
                                                      // any type derived from PLVariable
                Data.Add (nextRow);
            }
        }


        public override int Rows {get {return dataRows;}}
        public override int Cols {get {return dataCols;}}
        public override int Size {get {return Rows * Cols;}}

        public PLVariable this [int row, int col]  // zero-based indices
        {
            get {return Data [row][col];}
            set {Data [row][col] = value;}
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
