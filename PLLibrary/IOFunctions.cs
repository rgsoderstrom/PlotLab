using System;
using System.Collections.Generic;

using PLCommon;

namespace FunctionLibrary
{
    static public partial class IOFunctions
    {
        static public PrintFunction Print = null; // print directly to PlotLab console

        //*********************************************************************************************
        //
        // map function name strings to executable functions
        //
        static public void AddIOFunctions (ref Dictionary<string, PLFunction> dst)
        {
            dst.Add ("sprintf", PrintToString);
            dst.Add ("disp",    Display);  
        }

        static public void AddIOCommands (ref Dictionary<string, BSFunction> dst)
        {
            dst.Add ("format",  Format);  
        }

        static public void AddZeroArgIOFunctions (ref Dictionary<string, PZFunction> dst)
        {
        }

        //*********************************************************************************************
        //*********************************************************************************************
        //*********************************************************************************************

        static public bool Format (string arg)
        {
            switch (arg)
            {
                case "short": PLVariable.PrintFormat = PLVariable.PrintFormatType.Short; break;
                case "long":  PLVariable.PrintFormat = PLVariable.PrintFormatType.Long;  break;

                default: throw new Exception ("Unrecognized \"format\" option");
            }

            return true;
        }

        //*********************************************************************************************

        static public PLVariable PrintToString (PLVariable arg)
        {
            if (arg is PLString) // remove leading and trailing single quotes and return remainder
            { 
                return new PLString ((arg as PLString).Text);
            }

            PLList lst = arg as PLList;
            if (lst == null) throw new Exception ("sprintf error");
            PLString FormatString = lst [0] as PLString;
            if (FormatString == null) throw new Exception ("sprintf error");

            List<string> formatTokens = ParseFormat (FormatString.Data);
            PLString str = new PLString (""); // build return string here

            int valueIndex = 1;

            foreach (string ft in formatTokens)
            {
                if (valueIndex > lst.Count)  // syntax error?
                    break;

                if (ft [0] == '%')
                    str.Add (lst [valueIndex++].ToString (ft));

                else
                    str.Add (ft);
            }

            return str;
        }

        //******************************************************************************

        // format tokens:
        //  %d
        //  %f
        //  %e

        static List<string> ParseFormat (string fmt)
        {
            // remove outer quotes
            int i1 = fmt.IndexOf ('\'');
            int i2 = fmt.LastIndexOf ('\'');

            string format = fmt.Remove (i2, 1);
            format = format.Remove (i1, 1);

            // find all of the % signs in format string
            List<int> formatTokenStartsAt = new List<int> ();
            int i3;
            int startAt = 0;

            while (true)
            {
                i3 = format.IndexOf ('%', startAt);

                if (i3 == -1) break;
                else {formatTokenStartsAt.Add (i3); startAt = i3 + 1;}
            }

            // remove indexes of any 2 consecutive percent signs
            List<int> diffs = new List<int> ();
            for (int i = 1; i<formatTokenStartsAt.Count; i++)
                diffs.Add (formatTokenStartsAt [i] - formatTokenStartsAt [i-1]);

            while ((i2 = diffs.LastIndexOf (1)) != -1)
            {
                formatTokenStartsAt.RemoveAt (i2+1);
                formatTokenStartsAt.RemoveAt (i2);
                diffs.RemoveAt (i2);
            }

            List<int> formatTokenEndsAt = new List<int> ();

            foreach (int s in formatTokenStartsAt)
            {
                int endsAt = s + 1;

                if (endsAt == format.Length)
                    throw new Exception ("sprintf format string syntax error");

                while (char.IsDigit (format [endsAt]) || format [endsAt] == '.')
                {
                    endsAt++;

                    if (endsAt == format.Length)
                        throw new Exception ("sprintf format string syntax error");
                }

                formatTokenEndsAt.Add (endsAt);
            }

            
            // build list of tokens
            List<string> tokens = new List<string> ();

            int current = 0;

            for (int i=0; i<formatTokenStartsAt.Count; i++)
            {
                i1 = formatTokenStartsAt [i];
                i2 = formatTokenEndsAt [i];

                if (i1 > current)
                    tokens.Add (format.Substring (current, i1 - current));

                tokens.Add (format.Substring (i1, i2 - i1 + 1));

                current = i2 + 1;
            }

            if (current < format.Length)
                tokens.Add (format.Substring (current));

            return tokens;
        }

        //****************************************************************************************
        //****************************************************************************************
        //****************************************************************************************

        static public PLVariable Display (PLVariable a)
        {
            if (a is PLString str)
            {
                if  (str.Data != null && str.Data.Length > 0)
                { 
                    if (str.Data [str.Data.Length - 1] == '\'') str.Data = str.Data.Substring (0, str.Data.Length - 1);
                    if (str.Data [0] == '\'') str.Data = str.Data.Substring (1, str.Data.Length - 1);
                    Print?.Invoke (str.Text + "\n");
                }
                // else print nothing
            }

            else if (a is PLRMatrix mat)
            {
                Print?.Invoke (mat.ToString () + "\n");
            }

            else if (a is PLCMatrix cmat)
            {
                Print?.Invoke (cmat.ToString () + "\n");
            }

            else if (a is PLDouble dbl)
            {
                Print?.Invoke (dbl.ToString () + "\n");
            }

            else if (a is PLList lst)
            {
                Print?.Invoke ("list" + "\n");
            }

            else if (a is PLInteger igr)
            {
                Print?.Invoke (igr.ToString () + "\n");
            }

            else if (a is PLBool bl)
            {
                Print?.Invoke (bl.ToString () + "\n");
            }

            else
                throw new Exception ("Unsupported type passed to function disp: " + a.GetType ().ToString ());

            return new PLNull ();
        }
    }
}
