using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace BTJ_JASM
{
        /// <summary>
        /// Holds the data for methods/classes
        /// </summary>
    internal class Stack
    {
        /// <summary>
        /// How large the stack is
        /// </summary>
        internal int StackSize = 0;

        /// <summary>
        /// The current index of the stack to write at
        /// </summary>
        internal int CurrentIndex = 0;

        /// <summary>
        /// The Data of the stack
        /// </summary>
        internal String[] Data;

        public Stack()
        {
            // Set the stack's size
            ResetStack();
        }

        public Stack(int stackSize)
        {
            // Set the stack's size
            this.StackSize = stackSize;
            ResetStack();
        }

        /// <summary>
        /// Reset's the data in the stack
        /// </summary>
        internal void ResetStack()
        {
            Data = new String[StackSize];
            this.CurrentIndex = 0;
        }

        /// <summary>
        /// Writes a variable to the top of the stack
        /// </summary>
        /// <param name="toAdd">Variable to write</param>
        internal void WriteObject(String toAdd)
        {
            Data[CurrentIndex] = toAdd;
            CurrentIndex++;
        }

        /// <summary>
        /// Get the variable from the top of the stop at the offset given
        /// </summary>
        /// <param name="offset">How many variables down to look for the wanted variable</param>
        /// <returns>Variable at the top of the stack - offset</returns>
        internal String GetVar(int offset)
        {
            // If the index will go below 0
            if ((CurrentIndex - 1) - offset < 0)
            {
                // Return the bottom of the stack Variable
                return Data[0];
            }

            // Return the data the program wanted
            return Data[(CurrentIndex - 1) - offset];
        }

        // Removes the variable at the top of the stack
        internal void Pop()
        {
            if (CurrentIndex != 0)
                CurrentIndex--;

            Data[CurrentIndex] = null;
        }

        // Reverses the stack
        internal void Reverse()
        {
            List<String> Variables = new List<String>();

            // From the top of the stack to the bottom
            for (int i = (CurrentIndex - 1); i > -1; i--)
            {
                // Write the variable
                Variables.Add(Data[i]);
            }

            // Write in the null data
            for (int i = 0; i < (Data.Length - (CurrentIndex)); i++)
            {
                Variables.Add("");
            }

            // Set the stack to the now reversed stack
            this.Data = Variables.ToArray();
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            String sFile = "";

            while (true)
            {
                Console.Write("Enter path to BTJ File: ");
                sFile = Console.ReadLine();

                if (!File.Exists(sFile))
                {
                    Console.WriteLine("ERROR: File doesn't exist!");
                }
                else
                {
                    Compile(sFile);
                }

                Console.WriteLine("\n");
            }
        }

        static void Compile(String path)
        {
            String[] Data = File.ReadAllLines(path);

            List<String> Contents = new List<String>();
            Dictionary<String, List<String>> Methods = new Dictionary<string,List<string>>();
            Dictionary<String, String> Fields = new Dictionary<string, string>();

            String CurrentMethod = "Main";

            Stack IfStack = new Stack(254);
            Stack ForStack = new Stack(254);

            int Index = 0;
            int ForIndex = 0;

            Methods[CurrentMethod] = new List<string>();

            for (int i = 0; i < Data.Length; i++)
            {
                String Line = Data[i];
                String[] LineData = ParseLine(Line);

                if (String.IsNullOrEmpty(Line) || LineData.Length == 0)
                {
                    continue;
                }

                if (LineData[0].Equals("var"))
                {
                    Fields[LineData[2]] = LineData[4];
                }

                if (LineData[0].Equals("output"))
                {
                    if (LineData[1].StartsWith("$") || LineData[1].StartsWith("&"))
                    {
                        Methods[CurrentMethod].Add("\tldfld " + LineData[1] + "\n\toutput\n\tpop\n");
                    }
                    else
                    {
                        Methods[CurrentMethod].Add("\tldstr \"" + LineData[1] + "\"\n\toutput\n\tpop\n");
                    }
                }

                if (LineData[0].Equals("input"))
                {
                    Methods[CurrentMethod].Add("\tinput\n\tstrfld " + LineData[1] + "\n\tpop\n");
                }

                if (LineData[0].Equals("method"))
                {
                    CurrentMethod = LineData[1];
                    Methods[CurrentMethod] = new List<string>();
                }

                if (LineData[0].Equals("endmethod"))
                {
                    CurrentMethod = "Main";
                }

                if (LineData[0].Equals("call"))
                {
                    Methods[CurrentMethod].Add("\tcall " + LineData[1] + "\n");
                }

                // maths : 1 + 68
                if (LineData[0].Equals("maths"))
                {
                    if (LineData[1].StartsWith("$"))
                    {
                        Methods[CurrentMethod].Add("\tldfld " + LineData[1]);
                    }
                    else
                    {
                        Methods[CurrentMethod].Add("\tldint " + LineData[1]);
                    }

                    if (LineData[3].StartsWith("$"))
                    {
                        Methods[CurrentMethod].Add("\tldfld " + LineData[3]);
                    }
                    else
                    {
                        Methods[CurrentMethod].Add("\tldint " + LineData[3]);
                    }

                    switch (LineData[2])
                    {
                        case "+":
                            Methods[CurrentMethod].Add("\tadds\n\tpop\n\tstrfld " + LineData[4] + "\n\tpop\n");
                            break;

                        case "-":
                            Methods[CurrentMethod].Add("\tsubs\n\tpop\n\tstrfld " + LineData[4] + "\n\tpop\n");
                            break;

                        case "/":
                            Methods[CurrentMethod].Add("\tdivs\n\tpop\n\tstrfld " + LineData[4] + "\n\tpop\n");
                            break;

                        case "*":
                            Methods[CurrentMethod].Add("\tmuls\n\tpop\n\tstrfld " + LineData[4] + "\n\tpop\n");
                            break;

                        case "%":
                            Methods[CurrentMethod].Add("\tmods\n\tstrfld " + LineData[4] + "\n\tpop\n\tpop\n\tpop\n");
                            break;

                        default:
                            throw new Exception("Invalid Maths Operator: " + LineData[2]);
                    }
                }

                if (LineData[0].Equals("continue"))
                {
                    Methods[CurrentMethod].Add("\tjmp Start_" + ForStack.GetVar(0) + "\n");
                }

                // while : x Condition y
                if (LineData[0].Equals("while"))
                {
                    string WhileName = "While_" + ForIndex++;

                    ForStack.WriteObject(WhileName);

                    Methods[CurrentMethod].Add(".label Start_" + WhileName);

                    if (LineData[1].StartsWith("$") || LineData[1].StartsWith("&"))
                    {
                        Methods[CurrentMethod].Add("\tldfld " + LineData[1]);
                    }
                    else
                    {
                        Methods[CurrentMethod].Add("\tldstr \"" + LineData[1] + "\"");
                    }

                    if (LineData[3].StartsWith("$") || LineData[3].StartsWith("&"))
                    {
                        Methods[CurrentMethod].Add("\tldfld " + LineData[3]);
                    }
                    else
                    {
                        Methods[CurrentMethod].Add("\tldstr \"" + LineData[3] + "\"");
                    }

                    switch (LineData[2])
                    {
                        case "==":
                            Methods[CurrentMethod].Add("\tjmpneq End_" + ForStack.GetVar(0));
                            break;

                        case "!=":
                            Methods[CurrentMethod].Add("\tjmpeq End_" + ForStack.GetVar(0));
                            break;

                        case "<":
                            Methods[CurrentMethod].Add("\tsub 2\n\tjmpbt End_" + ForStack.GetVar(0));
                            break;
                    }

                    Methods[CurrentMethod].Add("\tpop\n\tpop\n");
                }

                if (LineData[0].Equals("endwhile"))
                {
                    Methods[CurrentMethod].Add("\tjmp Start_" + ForStack.GetVar(0));
                    Methods[CurrentMethod].Add(".label End_" + ForStack.GetVar(0) + "\n");
                    ForStack.Pop();
                }

                if (LineData[0].Equals("if"))
                {
                    String IfName = "IF_" + (Index++);

                    IfStack.WriteObject(IfName);
                    Methods[CurrentMethod].Add("\t// START OF IF_" + (Index - 1));

                    if (LineData[1].StartsWith("$") || LineData[1].StartsWith("&"))
                    {
                        Methods[CurrentMethod].Add("\tldfld " + LineData[1]);
                    }
                    else
                    {
                        Methods[CurrentMethod].Add("\tldstr \"" + LineData[1] + "\"");
                    }

                    if (LineData[3].StartsWith("$") || LineData[3].StartsWith("&"))
                    {
                        Methods[CurrentMethod].Add("\tldfld " + LineData[3]);
                    }
                    else
                    {
                        Methods[CurrentMethod].Add("\tldstr \"" + LineData[3] + "\"");
                    }

                    switch (LineData[2])
                    {
                        case "==":
                            Methods[CurrentMethod].Add("\tjmpneq " + IfStack.GetVar(0) + "\n\tpop\n\tpop\n");
                            break;

                        case "!=":
                            Methods[CurrentMethod].Add("\tjmpeq " + IfStack.GetVar(0) + "\n\tpop\n\tpop\n");
                            break;
                    }
                }

                if (LineData[0].Equals("endif"))
                {
                    Methods[CurrentMethod].Add(".label " + IfStack.GetVar(0) + "\n\tpop\n\tpop\n");
                    IfStack.Pop();
                }

                // Methods[CurrentMethod].Add("");
            }

            Contents.Add(".class BTJ\n\n");
            Methods["COMPILER_SETUP_FIELDS"] = new List<string>();

            foreach (KeyValuePair<String, String> kvp in Fields)
            {
                Contents.Add(".field " + kvp.Key + "\n");

                Methods["COMPILER_SETUP_FIELDS"].Add("\tldstr \"" + kvp.Value + "\"\n\tstrfld " + kvp.Key + "\n");
            }

            foreach (KeyValuePair<String, List<String>> kvp in Methods)
            {
                if (kvp.Key.Equals("Main"))
                {
                    Contents.Add("entrypoint");
                    Contents.Add(".method " + kvp.Key + "\n{\n\t.stack 254\n\tcall COMPILER_SETUP_FIELDS\n");
                }
                else
                {
                    Contents.Add(".method " + kvp.Key + "\n{\n\t.stack 254\n");
                }

                foreach (String s in kvp.Value)
                {
                    Contents.Add(s);
                }

                Contents.Add("}\n\n");
            }

            File.WriteAllLines(Path.ChangeExtension(path, ".jasm"), Contents.ToArray());
        }

        static String[] ParseLine(String inputLine)
        {
            List<String> ToReturn = new List<String>();
            inputLine = inputLine.Trim(' ', '\t');

            String Buffer = "";
            bool InString = false;

            for (int i = 0; i < inputLine.Length; i++)
            {
                Char c = inputLine[i];

                if (c == '"')
                {
                    InString = !InString;
                    continue;
                }

                if (!InString)
                {
                    if (c == ' ' && Buffer != "")
                    {
                        if (Buffer == ":")
                        {
                            Buffer = "";
                            continue;
                        }

                        ToReturn.Add(Buffer);
                        Buffer = "";
                        continue;
                    }

                    Buffer += c;
                }
                else
                {
                    Buffer += c;
                }
            }

            if (Buffer != "")
            {
                ToReturn.Add(Buffer);
            }

            return ToReturn.ToArray();
        }
    }
}
