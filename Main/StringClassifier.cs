/*
    StringClassifier 
        - classify a single input string
*/

using System;

using Common;
using PLCommon;
using PLSystem;
using PLFileSystem;
using PLLibrary;
using PLWorkspace;

namespace PLMain
{
    public class StringClassifier
    {
        public StringClassifier ()
        {

        }

        //***************************************************************************
        //
        // Classify () - return InputLineType for a single string
        //
        public InputLineType Classify (AnnotatedString astr)
        {
            string FirstWord = astr.FirstWord;

            // anything remaining unknown will be passed to the expression tree
            InputLineType defaultType = InputLineType.Unknown;

            // for lines with alphanumeric only
            if (astr.AlphanumericOnly)
            {
                // if it's a single word, check commands, variables and scripts
                if (astr.SingleWord)
                {
                    // run this test first. gives higher priority to variables if
                    // there is a name collision
                    if (Workspace.WhatIs (astr.Plain) == SymbolicNameTypes.Variable)
                        return InputLineType.VariableName;

                    if (LibraryManager.IsZeroArgFunction (astr.Plain))
                        return InputLineType.ZeroArgFunction;

                    if (FileSystem.IsFunctionFile (astr.Plain))
                        throw new Exception ("Function " + astr.Plain + " requires arguments");

                    if (FileSystem.IsScriptFile (astr.Plain))
                        return InputLineType.ScriptFile;

                    if (BlockManager.IsBlockName (astr.Plain))
                        return InputLineType.BlockName;

                    if (LibraryManager.IsPlotCommand (astr.Plain))
                        return InputLineType.PlotCommand;
                }

                else
                {
                    if (LibraryManager.IsPlotCommand (FirstWord))
                        return InputLineType.PlotCommand;

                    if (LibraryManager.IsIOCommand (FirstWord))
                        return InputLineType.IOCommand;
                }
            }

            // see if the first word is a defined variable
            if (Workspace.WhatIs (FirstWord) == SymbolicNameTypes.Variable)
                return InputLineType.ExpressionTree;

            if (SystemFunctions.WhatIs (FirstWord) == SymbolicNameTypes.SystemCommand)
                return InputLineType.SystemCommand;

            if (LibraryManager.WhatIs (FirstWord) == SymbolicNameTypes.PlotCommand)
                return InputLineType.PlotCommand;

            if (Workspace.WhatIs (FirstWord) == SymbolicNameTypes.WorkspaceCommand)
                return InputLineType.WorkspaceCommand;

            if (BlockManager.WhatIs (FirstWord) == SymbolicNameTypes.BlockStart)
                return InputLineType.BlockStart;

            if (BlockManager.WhatIs (FirstWord) == SymbolicNameTypes.BlockEnd)
                return InputLineType.BlockEnd;

            return defaultType;
        }
    }
}
