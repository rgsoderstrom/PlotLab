
/*
    Workspace - Container and public interface
              - Two components:
                    - a stack of:
                        - DefaultWorkspace
                        - possibly one or more FunctionWorkspaces 
                        - top-of-stack is "current" workspace
                    - a single GlobalWorkspace
                        - searched if a variable is not found in current workspace
*/

using System;
using System.Collections.Generic;

using PLCommon;

namespace PLWorkspace
{
    static public class Workspace
    {
        private  static readonly Stack<WorkspaceBaseClass> workSpaceStack = new Stack<WorkspaceBaseClass> ();
        internal static readonly GlobalWorkspace Global;  // secondary for retrieval. Must be explicitly specified for storage 

        static Workspace ()
        {
            workSpaceStack.Push (new DefaultWorkspace ("Default"));
            Global = new GlobalWorkspace ();
        }

        static private WorkspaceBaseClass Current {get {return workSpaceStack.Peek ();}}
        static public  PrintFunction Print   {set {WorkspaceBaseClass.Print = value;}}

        //************************************************************************************
        //
        // Write or read variables
        //

        // Add () - add to Current workspace
        static public void Add (PLVariable var)  
        {
            //Common.EventLog.WriteLine ("adding " + var.Name + " to " + workSpaceStack.Peek ().Name);

            Current.Add (var);
        }

        // test whether a variable is defined
        static public bool IsVariable (string str) 
        {
            return Current.Contains (str) || Global.Contains (str);
        }

        // AddGlobal () - add to global workspace
        static public void AddGlobal (PLVariable var) 
        {
            Global.Add (var);
        }

        // Get () - read and return a variable
        static public PLVariable Get (string name) 
        {
            //Common.EventLog.WriteLine ("getting " + name + " from " + workSpaceStack.Peek ().Name);

            PLVariable plv = null;

            if (Current.Get (name, ref plv)) return plv; // check Current first. if not there check global 
            if (Global.Get  (name, ref plv)) return plv;

            throw new Exception ("Cannot find " + name + " in Workspace");
        }


        //************************************************************************************
        //************************************************************************************
        //************************************************************************************

        // stack management

        static public void Push (string name, 
                                 List<string> currentNames, 
                                 List<string> localNames)
        {
            //Common.EventLog.WriteLine ("push1 " + name);

            if (workSpaceStack.Count > 100)
                throw new Exception ("Workspace stack overflow");

            workSpaceStack.Push (new FunctionWorkspace (name, Current, currentNames, localNames));
        }

        static public void Push (string name)
        {
            //Common.EventLog.WriteLine ("push2 " + name);

            if (workSpaceStack.Count > 100)
                throw new Exception ("Workspace stack overflow");

            workSpaceStack.Push (new FunctionWorkspace (name));
        }

        //************************************************************************************

        static public void Pop (List<string> callersNames, List<string> functionsNames)
        {
            //Common.EventLog.WriteLine ("pop1 " + workSpaceStack.Peek ().Name);

            if (workSpaceStack.Count == 1)
                throw new Exception ("Workspace stack underflow, attempt to pop base workspace");

            FunctionWorkspace function = workSpaceStack.Pop () as FunctionWorkspace;

            function.GetOutputs (Current,         // copy into Current
                                 callersNames,    // names in Current
                                 functionsNames); // names in function
        }

        static public void Pop ()
        {
            //Common.EventLog.WriteLine ("pop2 " + workSpaceStack.Peek ().Name);
            workSpaceStack.Pop ();
        }

        //************************************************************************************
        //************************************************************************************
        //************************************************************************************

        // Queries from other services

        static public bool IsFunction (string str)
        {
            return Current.Functions.ContainsKey (str);
        }


        /*
            WhatIs can return:
                SymbolicNameTypes.Variable;
                SymbolicNameTypes.WorkspaceCommand;
                SymbolicNameTypes.Function;
        */

        static public SymbolicNameTypes WhatIs (string str)
        {
            SymbolicNameTypes type = Current.WhatIs (str); // check Current workspace first, ...

            if (type == SymbolicNameTypes.Unknown) // ... and if not there check Global
                type = Global.WhatIs (str);

            return type;
        }

        static public List<string> PartialMatch (string str)
        {
            return Current.PartialMatch (str);
        }

        //************************************************************************************

        // Requests from other services

        static public PLVariable EvaluateFunction(string funcName, PLVariable args) 
        {
            return Current.Evaluate (funcName, args);
        }

        static public PLVariable EvaluateFunction(string funcName, string name) 
        {
            return Current.Evaluate (funcName, Get (name));
        }

        // Workspace commands print information on things in the
        // workspace, e.g. whos

        static public bool RunCommand (string cmnd, string args) 
        {
            return Current.RunCommand (cmnd, args);
        }

        static public bool RunCommand (string cmnd) 
        {
            return Current.RunCommand (cmnd);
        }

        //**********************************************************************************************

        static public void OverwriteSubmatrix (string name,            // name of matrix already in workspace
                                               int tlcRow, int tlcCol, // start over-write here, 1-based
                                               PLVariable var)         // new data to overwrite some of old
        {
            Current.OverwriteSubmatrix (name, tlcRow, tlcCol, var);
        }
    }
}
