using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PLCommon;

namespace utVariables
{
    internal class PLVMatrixTest
    {
        public void Run ()
        {
            PLVMatrix mat1 = new PLVMatrix (2, 3);

            mat1 [1,1] = new PLDouble (22);
            mat1 [1,2] = new PLString ("yes");

            Console.WriteLine (mat1);
        }

    }
}
