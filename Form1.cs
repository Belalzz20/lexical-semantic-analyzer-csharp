using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace project_compiler
{
    public partial class Form1 : Form
    {
        string[] keywords = { "int", "float", "double", "string", "bool", "char",
                              "if", "else", "for", "while", "do", "return", "break", "continue", "end" };

        string[] operators = { "==", "!=", "&&", "||", "+", "-", "*", "/", "%", "=", "<", ">", "!" };

        string[] symbols = { "{", "}", "(", ")", ",", ";" };

        public Form1()
        {
            InitializeComponent();

            this.BackColor = Color.FromArgb(30, 30, 30);
            this.Text = "🔍 Code Scanner";

            scanButton.FlatStyle = FlatStyle.Flat;
            scanButton.FlatAppearance.BorderSize = 0;
            scanButton.BackColor = Color.FromArgb(0, 120, 215);
            scanButton.ForeColor = Color.White;
            scanButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            scanButton.Cursor = Cursors.Hand;

            inputTextBox.BorderStyle = BorderStyle.FixedSingle;
            inputTextBox.BackColor = Color.FromArgb(44, 44, 44);
            inputTextBox.ForeColor = Color.White;
            inputTextBox.Font = new Font("Consolas", 10);

            tokensListBox.BackColor = Color.FromArgb(28, 28, 28);
            tokensListBox.ForeColor = Color.Lime;
            tokensListBox.Font = new Font("Cascadia Code", 10, FontStyle.Regular);

            tokenCountLabel.ForeColor = Color.White;
            tokenCountLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            clearButton.Text = "Clear";
            clearButton.BackColor = Color.DarkRed;
            clearButton.ForeColor = Color.White;
            clearButton.FlatStyle = FlatStyle.Flat;
            clearButton.FlatAppearance.BorderSize = 0;
            clearButton.Cursor = Cursors.Hand;
            clearButton.Click += (s, e) => inputTextBox.Clear();

            exitButton.Text = "Exit";
            exitButton.BackColor = Color.Gray;
            exitButton.ForeColor = Color.White;
            exitButton.FlatStyle = FlatStyle.Flat;
            exitButton.FlatAppearance.BorderSize = 0;
            exitButton.Cursor = Cursors.Hand;
            exitButton.Click += (s, e) => Application.Exit();
        }

        private void scanButton_Click_1(object sender, EventArgs e)
        {
            List<(int, int)> whileBlocks = new List<(int, int)>();
            Dictionary<string, int> memory = new Dictionary<string, int>();
            Dictionary<string, string> variableTypes = new Dictionary<string, string>();


            tokensListBox.Items.Clear();
            string code = inputTextBox.Text;
            List<string> matches = Tokenize(code);
            string[] reservedWords = { "if", "while", "for", "break", "continue", "else", "return", "do", "end" };
            string[] dataTypes = { "int", "float", "double", "string", "bool", "char" };
            string[] symbols = { "+", "-", "*", "/", "%", "=", "<", ">", "==", "!=", "&&", "||", "!", "(", ")", "{", "}", ",", ";" };
            HashSet<string> errors = new HashSet<string>();
            Stack<string> blockStack = new Stack<string>();
            int ifDepth = 0;


            /////////////////;;
            for (int i = 0; i < matches.Count; i++)
            {
                string token = matches[i];

                // كشف العمليات اللي لازم بعدها ;
                string[] assignmentOps = { "=", "+=", "-=", "*=", "/=", "++", "--" };

                // لو كان التعبير عملية إسناد أو تعديل
                if (assignmentOps.Contains(token) ||
                    (i > 0 && (matches[i - 1] == "+" || matches[i - 1] == "-" || matches[i - 1] == "*" || matches[i - 1] == "/") && IsVariable(matches[i - 2])))
                {
                    // نبحث عن ;
                    bool hasSemicolon = false;
                    for (int j = i + 1; j < matches.Count; j++)
                    {
                        if (matches[j] == ";")
                        {
                            hasSemicolon = true;
                            break;
                        }
                        else if (matches[j] == "{" || matches[j] == "}" || Contains(reservedWords, matches[j]))
                        {
                            break;
                        }
                    }

                    if (!hasSemicolon)
                    {
                        string errorMsg = $"❌ [SEMANTIC ERROR] Missing semicolon ';' after statement near '{matches[i - 1]} {token}'.";
                        if (!errors.Contains(errorMsg))
                        {
                            errors.Add(errorMsg);
                            tokensListBox.Items.Add(errorMsg);
                        }
                    }
                }
            }
            //////////////;;
            foreach (string token in matches)
            {

                if (IsVariable(token))
                {

                    int currentIndex = matches.IndexOf(token);
                    if (currentIndex > 0 && matches[currentIndex - 1] != "=")
                    {
                        bool hasDeclaredType = false;
                        for (int j = 0; j < currentIndex; j++)
                        {
                            if (Contains(dataTypes, matches[j]) && j + 1 == currentIndex)
                            {
                                hasDeclaredType = true;
                                break;
                            }
                        }

                        if (!hasDeclaredType)
                        {
                            string errorMsg = $"❌ [SEMANTIC ERROR] Variable '{token}' used without declaring its type.";
                            if (!errors.Contains(errorMsg))
                            {
                                errors.Add(errorMsg);
                                tokensListBox.Items.Add(errorMsg);
                            }
                        }
                    }
                }
                if (Contains(reservedWords, token))
                {
                    if (token == "if")
                    {
                        if (ifDepth == 0)
                            tokensListBox.Items.Add("[RESERVED WORD] IF condition");
                        else
                            tokensListBox.Items.Add("[RESERVED WORD] NESTED IF condition");

                        ifDepth++;
                        blockStack.Push("if");
                    }
                    else if (token == "while")
                    {
                        tokensListBox.Items.Add("[RESERVED WORD] WHILE loop");
                        blockStack.Push("while");
                    }
                    else if (token == "for")
                    {
                        tokensListBox.Items.Add("[RESERVED WORD] FOR loop");
                        blockStack.Push("for");
                    }
                    else if (token == "break")
                    {
                        tokensListBox.Items.Add("[RESERVED WORD] BREAK statement");
                    }
                    else if (token == "continue")
                    {
                        tokensListBox.Items.Add("[RESERVED WORD] CONTINUE statement");
                    }
                    else if (token == "do")
                    {
                        tokensListBox.Items.Add("[RESERVED WORD] DO loop start");
                        blockStack.Push("do");
                    }
                    else if (token == "return")
                    {
                        tokensListBox.Items.Add("[RESERVED WORD] RETURN statement");
                    }
                    else if (token == "end")
                    {
                        tokensListBox.Items.Add("[RESERVED WORD] END block");
                        if (blockStack.Count > 0)
                        {
                            blockStack.Pop();
                            ifDepth--;
                        }
                    }
                }

                else if (Contains(dataTypes, token))
                {
                    tokensListBox.Items.Add($"[IDENTIFIER TYPE] {token}");
                }
                else if (Contains(symbols, token))
                {
                    switch (token)
                    {
                        case "+":
                        case "-":
                        case "*":
                        case "/":
                        case "%":
                            tokensListBox.Items.Add($"[Symbols][OPERATOR] {token}"); break;
                        case "==":
                        case "=":
                            tokensListBox.Items.Add("[Symbols][EQUAL] " + token); break;
                        case "!=":
                        case "!":
                            tokensListBox.Items.Add("[Symbols][NOT] " + token); break;
                        case "&&":
                            tokensListBox.Items.Add("[Symbols][AND] &&"); break;
                        case "||":
                            tokensListBox.Items.Add("[Symbols][OR] ||"); break;
                        case "<":
                            tokensListBox.Items.Add("[Symbols][LESS THAN] <"); break;
                        case ">":
                            tokensListBox.Items.Add("[Symbols][GREATER THAN] >"); break;
                        case "(":
                            tokensListBox.Items.Add("[Symbols][OPEN BRACKET] ("); break;
                        case ")":
                            tokensListBox.Items.Add("[Symbols][CLOSE BRACKET] )"); break;
                        case "{":
                            tokensListBox.Items.Add("[Symbols][OPEN CURLY BRACKET] {"); break;
                        case "}":
                            tokensListBox.Items.Add("[Symbols][CLOSE CURLY BRACKET] }");
                            if (blockStack.Count > 0 && blockStack.Peek() == "if")
                            {
                                blockStack.Pop();
                                ifDepth--;
                            }
                            break;
                        case ",":
                            tokensListBox.Items.Add("[Symbols][COMMA] ,"); break;
                        case ";":
                            tokensListBox.Items.Add("[Symbols][SEMICOLON] ;"); break;
                    }
                }
                else if (IsNumber(token))
                {
                    tokensListBox.Items.Add($"[NUMBER] {token}");
                }
                else if (IsBoolean(token))
                {
                    tokensListBox.Items.Add($"[BOOLEAN] {token}");
                }
                else if (IsVariable(token))
                {
                    tokensListBox.Items.Add($"[VARIABLE] {token}");
                }
                else
                {
                    tokensListBox.Items.Add($"[UNKNOWN] {token}");
                }
            }
            /////////////////////////////////////////////////////




            for (int i = 0; i < matches.Count; i++)
            {
                if (keywords.Contains(matches[i]) && i + 1 < matches.Count && matches[i + 1] == "=")
                {
                    string errorMsg = $"❌ [SEMANTIC ERROR] '{matches[i]}' is a reserved keyword and cannot be used as a variable.";
                    if (!errors.Contains(errorMsg))
                    {
                        errors.Add(errorMsg);
                        tokensListBox.Items.Add(errorMsg);
                    }
                }

                if (i > 0 && i + 1 < matches.Count &&
                    (matches[i - 1] == "if" || matches[i - 1] == "while") &&
                    matches[i] == "(" && i + 2 < matches.Count)
                {
                    int j = i + 1;
                    while (j < matches.Count && matches[j] != ")")
                    {
                        if (matches[j] == "=" && j + 1 < matches.Count && matches[j + 1] != "=")
                        {
                            string errorMsg = $"❌ [SEMANTIC ERROR] Assignment in condition - Use '==' for comparison.";
                            if (!errors.Contains(errorMsg))
                            {
                                errors.Add(errorMsg);
                                tokensListBox.Items.Add(errorMsg);
                            }
                        }
                        j++;
                    }
                }

                if ((matches[i] == "int" || matches[i] == "float" || matches[i] == "double") &&
                    i + 2 < matches.Count && IsVariable(matches[i + 1]) && matches[i + 2] == "=" &&
                    i + 3 < matches.Count)
                {
                    if (matches[i + 3].StartsWith("\"") || matches[i + 3].EndsWith("\""))
                    {
                        string errorMsg = $"❌ [SEMANTIC ERROR] Type mismatch for '{matches[i]}'. Cannot assign string to numeric type.";
                        if (!errors.Contains(errorMsg))
                        {
                            errors.Add(errorMsg);
                            tokensListBox.Items.Add(errorMsg);
                        }
                    }
                    else if (matches[i + 3] == "true" || matches[i + 3] == "false")
                    {
                        string errorMsg = $"❌ [SEMANTIC ERROR] Type mismatch for '{matches[i]}'. Cannot assign boolean to numeric type.";
                        if (!errors.Contains(errorMsg))
                        {
                            errors.Add(errorMsg);
                            tokensListBox.Items.Add(errorMsg);
                        }
                    }
                }

                if (matches[i] == "string" && i + 2 < matches.Count &&
                    IsVariable(matches[i + 1]) && matches[i + 2] == "=" &&
                    i + 3 < matches.Count)
                {
                    if (IsNumber(matches[i + 3]))
                    {
                        string errorMsg = $"❌ [SEMANTIC ERROR] Type mismatch for 'string'. Cannot assign numeric value to string.";
                        if (!errors.Contains(errorMsg))
                        {
                            errors.Add(errorMsg);
                            tokensListBox.Items.Add(errorMsg);
                        }
                    }
                    else if (matches[i + 3] == "true" || matches[i + 3] == "false")
                    {
                        string errorMsg = $"❌ [SEMANTIC ERROR] Type mismatch for 'string'. Cannot assign boolean value to string.";
                        if (!errors.Contains(errorMsg))
                        {
                            errors.Add(errorMsg);
                            tokensListBox.Items.Add(errorMsg);
                        }
                    }
                }

                if (matches[i] == "bool" && i + 2 < matches.Count &&
                    IsVariable(matches[i + 1]) && matches[i + 2] == "=" &&
                    i + 3 < matches.Count)
                {
                    if (IsNumber(matches[i + 3]) && matches[i + 3] != "0" && matches[i + 3] != "1")
                    {
                        string errorMsg = $"❌ [SEMANTIC ERROR] Type mismatch for 'bool'. Expected boolean value (true/false) or 0/1.";
                        if (!errors.Contains(errorMsg))
                        {
                            errors.Add(errorMsg);
                            tokensListBox.Items.Add(errorMsg);
                        }
                    }
                    else if (matches[i + 3].StartsWith("\"") || matches[i + 3].EndsWith("\""))
                    {
                        string errorMsg = $"❌ [SEMANTIC ERROR] Type mismatch for 'bool'. Cannot assign string to boolean type.";
                        if (!errors.Contains(errorMsg))
                        {
                            errors.Add(errorMsg);
                            tokensListBox.Items.Add(errorMsg);
                        }
                    }
                }


                if (dataTypes.Contains(matches[i]) && i + 1 < matches.Count && matches[i + 1] == "=")
                {
                    string errorMsg = $"❌ [SEMANTIC ERROR] Invalid syntax: cannot assign value directly to type '{matches[i]}'.";
                    if (!errors.Contains(errorMsg))
                    {
                        errors.Add(errorMsg);
                        tokensListBox.Items.Add(errorMsg);
                    }
                }

                if (i > 0 && matches[i] == "/" && i + 1 < matches.Count && matches[i + 1] == "0")
                {
                    string errorMsg = "❌ [SEMANTIC ERROR] Division by zero detected.";
                    if (!errors.Contains(errorMsg))
                    {
                        errors.Add(errorMsg);
                        tokensListBox.Items.Add(errorMsg);
                    }
                }

                // Check for boolean values in comparisons with incorrect operators
                if ((matches[i] == "==" || matches[i] == "!=" || matches[i] == "<" || matches[i] == ">" ||
                     matches[i] == "<=" || matches[i] == ">=") &&
                    ((i > 0 && IsBoolean(matches[i - 1])) || (i + 1 < matches.Count && IsBoolean(matches[i + 1]))))
                {
                    // Only == and != are valid for boolean comparisons
                    if (matches[i] != "==" && matches[i] != "!=")
                    {
                        string errorMsg = $"❌ [SEMANTIC ERROR] Invalid comparison: Cannot use '{matches[i]}' with boolean values. Use '==' or '!=' instead.";
                        if (!errors.Contains(errorMsg))
                        {
                            errors.Add(errorMsg);
                            tokensListBox.Items.Add(errorMsg);
                        }
                    }
                }

                // Check for invalid arithmetic operators with string literals or boolean values
                if ((matches[i] == "+" || matches[i] == "-" || matches[i] == "*" || matches[i] == "/" || matches[i] == "%"))
                {
                    bool hasStringOperand = (i > 0 && (matches[i - 1].StartsWith("\"") || matches[i - 1].EndsWith("\""))) ||
                                           (i + 1 < matches.Count && (matches[i + 1].StartsWith("\"") || matches[i + 1].EndsWith("\"")));

                    bool hasBooleanOperand = (i > 0 && IsBoolean(matches[i - 1])) ||
                                            (i + 1 < matches.Count && IsBoolean(matches[i + 1]));

                    // Handle string operations
                    if (hasStringOperand)
                    {
                        // Exception for + which can concatenate strings
                        if (matches[i] != "+" ||
                            (matches[i] == "+" &&
                             ((i > 0 && !matches[i - 1].StartsWith("\"") && !matches[i - 1].EndsWith("\"")) ||
                              (i + 1 < matches.Count && !matches[i + 1].StartsWith("\"") && !matches[i + 1].EndsWith("\"")))))
                        {
                            string errorMsg = $"❌ [SEMANTIC ERROR] Invalid operation: Cannot use '{matches[i]}' with string literals.";
                            if (!errors.Contains(errorMsg))
                            {
                                errors.Add(errorMsg);
                                tokensListBox.Items.Add(errorMsg);
                            }
                        }
                    }

                    // Handle boolean operations
                    if (hasBooleanOperand)
                    {
                        string errorMsg = $"❌ [SEMANTIC ERROR] Invalid operation: Cannot use arithmetic operator '{matches[i]}' with boolean values.";
                        if (!errors.Contains(errorMsg))
                        {
                            errors.Add(errorMsg);
                            tokensListBox.Items.Add(errorMsg);
                        }
                    }
                }

                if ((matches[i] == "+" || matches[i] == "-" || matches[i] == "*" || matches[i] == "/" || matches[i] == "%") &&
                    ((i > 0 && IsBoolean(matches[i - 1])) || (i + 1 < matches.Count && IsBoolean(matches[i + 1]))))
                {
                    string errorMsg = $"❌ [SEMANTIC ERROR] Cannot perform arithmetic operations on boolean values.";
                    if (!errors.Contains(errorMsg))
                    {
                        errors.Add(errorMsg);
                        tokensListBox.Items.Add(errorMsg);
                    }
                }
            }
            ///////////
            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i] == "while")
                {
                    bool isValid = true;

                    if (i + 1 >= matches.Count || matches[i + 1] != "(")
                    {
                        string errorMsg = "❌ [SEMANTIC ERROR] Missing '(' after 'while'";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                        isValid = false;
                    }

                    int closingParenIndex = -1;
                    for (int j = i + 2; j < matches.Count; j++)
                    {
                        if (matches[j] == ")")
                        {
                            closingParenIndex = j;
                            break;
                        }
                    }

                    if (closingParenIndex == -1)
                    {
                        string errorMsg = "❌ [SEMANTIC ERROR] Missing ')' in 'while' condition";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                        isValid = false;
                    }
                    else
                    {

                        for (int j = i + 2; j < closingParenIndex; j++)
                        {
                            if ((matches[j] == "&" && (j + 1 >= closingParenIndex || matches[j + 1] != "&")) ||
                                (matches[j] == "|" && (j + 1 >= closingParenIndex || matches[j + 1] != "|")))
                            {
                                string errorMsg = $"❌ [SEMANTIC ERROR] Invalid logical operator '{matches[j]}' in while condition. Use '&&' or '||'";
                                if (!errors.Contains(errorMsg))
                                {
                                    tokensListBox.Items.Add(errorMsg);
                                    errors.Add(errorMsg);
                                }
                                isValid = false;
                                break;
                            }
                        }

                    }

                    if (closingParenIndex + 1 >= matches.Count || matches[closingParenIndex + 1] != "{")
                    {
                        string errorMsg = "❌ [SEMANTIC ERROR] Missing '{' to start 'while' block";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                        isValid = false;
                    }

                    int blockEndIndex = -1;
                    for (int j = closingParenIndex + 2; j < matches.Count; j++)
                    {
                        if (matches[j] == "}")
                        {
                            blockEndIndex = j;
                            break;
                        }
                    }

                    if (blockEndIndex == -1)
                    {
                        string errorMsg = "❌ [SEMANTIC ERROR] Missing '}' to end 'while' block";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                        isValid = false;
                    }

                    if (blockEndIndex != -1)
                    {
                        bool isBlockEmpty = true;

                        for (int j = closingParenIndex + 2; j < blockEndIndex; j++)
                        {
                            if (matches[j] != "break" && matches[j] != "continue")
                            {
                                isBlockEmpty = false;
                                break;
                            }
                        }

                        if (closingParenIndex != -1 && closingParenIndex == i + 2)
                        {
                            string errorMsg = "❌ [SEMANTIC ERROR] Invalid 'while' condition is empty";
                            if (!errors.Contains(errorMsg))
                            {
                                tokensListBox.Items.Add(errorMsg);
                                errors.Add(errorMsg);
                            }
                            isValid = false;
                        }

                        if (isValid)
                        {
                            whileBlocks.Add((closingParenIndex + 1, blockEndIndex));
                        }
                    }

                    if (isValid)
                    {
                        tokensListBox.Items.Add("✅ [SEMANTIC] Valid 'while' statement");
                    }
                }
            }

            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i] == "break" || matches[i] == "continue")
                {
                    bool insideWhile = false;

                    foreach (var block in whileBlocks)
                    {
                        if (i > block.Item1 && i < block.Item2)
                        {
                            insideWhile = true;
                            break;
                        }
                    }

                    if (!insideWhile)
                    {
                        string errorType = matches[i] == "break" ? "break" : "continue";
                        string errorMsg = $"❌ [SEMANTIC ERROR] '{errorType}' used outside of a 'while' block at position {i}";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                    }
                }
            }

            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i] == "break")
                {
                    bool insideWhile = false;

                    foreach (var block in whileBlocks)
                    {
                        if (i > block.Item1 && i < block.Item2)
                        {
                            insideWhile = true;
                            break;
                        }
                    }

                    if (!insideWhile)
                    {
                        string errorMsg = $"❌ [SEMANTIC ERROR] 'break' used outside of a 'while' block at position {i}";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                    }
                }
            }


            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i] == "continue")
                {
                    bool insideWhile = false;

                    foreach (var block in whileBlocks)
                    {
                        if (i > block.Item1 && i < block.Item2)
                        {
                            insideWhile = true;
                            break;
                        }
                    }

                    if (!insideWhile)
                    {
                        string errorMsg = $"❌ [SEMANTIC ERROR] 'continue' used outside of a 'while' block at position {i}";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                    }
                }
            }


            ///// end b
            for (int i = 0; i < matches.Count; i++)
            {
                if (matches[i] == "if")
                {
                    bool isValid = true;

                    if (i + 1 >= matches.Count || matches[i + 1] != "(")
                    {
                        string errorMsg = "❌ [SEMANTIC ERROR] Missing '(' after 'if'";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                        isValid = false;
                    }

                    int closingParenIndex = -1;
                    for (int j = i + 2; j < matches.Count; j++)
                    {
                        if (matches[j] == ")")
                        {
                            closingParenIndex = j;
                            break;
                        }
                    }

                    if (closingParenIndex == -1)
                    {
                        string errorMsg = "❌ [SEMANTIC ERROR] Missing ')' in 'if' condition";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                        isValid = false;
                    }

                    if (closingParenIndex != -1 && closingParenIndex == i + 2)
                    {
                        string errorMsg = "❌ [SEMANTIC ERROR] Invalid 'if' condition - condition is empty";
                        tokensListBox.Items.Add(errorMsg);
                        errors.Add(errorMsg);
                        isValid = false;
                    }

                    if (closingParenIndex + 1 >= matches.Count || matches[closingParenIndex + 1] != "{")
                    {
                        string errorMsg = "❌ [SEMANTIC ERROR] Missing '{' to start 'if' block";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                        isValid = false;
                    }

                    int blockEndIndex = -1;
                    for (int j = closingParenIndex + 2; j < matches.Count; j++)
                    {
                        if (matches[j] == "}")
                        {
                            blockEndIndex = j;
                            break;
                        }
                    }

                    if (blockEndIndex == -1)
                    {
                        string errorMsg = "❌ [SEMANTIC ERROR] Missing '}' to end 'if' block";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                        isValid = false;
                    }

                    if (isValid)
                    {
                        tokensListBox.Items.Add("✅ [SEMANTIC] Valid 'if' statement");
                    }
                }
                else if (matches[i] == "}")
                {
                    if (blockStack.Count == 0)
                    {
                        string errorMsg = "❌ [SEMANTIC ERROR] Unexpected '}' - No matching '{' found.";
                        if (!errors.Contains(errorMsg))
                        {
                            tokensListBox.Items.Add(errorMsg);
                            errors.Add(errorMsg);
                        }
                    }
                    else
                    {
                        blockStack.Pop();
                    }
                }
                else if (matches[i] == "{")
                {
                    blockStack.Push("{");
                }
            }
            while (blockStack.Count > 0)
            {
                string unclosedBlock = blockStack.Pop();

                if (unclosedBlock == "if")
                {
                    string errorMsg = $"❌ [SEMANTIC ERROR] Missing '}}' for close '{unclosedBlock}' block.";
                    tokensListBox.Items.Remove("✅ [SEMANTIC] Valid 'if' statement");
                    if (!errors.Contains(errorMsg))
                    {
                        tokensListBox.Items.Add(errorMsg);
                        errors.Add(errorMsg);
                    }
                }
            }

            tokenCountLabel.Text = $"Total Tokens: {matches.Count} | Errors: {errors.Count}";
        }
        //////////////////////////////////////////////////////
        private List<string> Tokenize(string input)
        {
            List<string> tokens = new List<string>();
            string token = "";
            bool inString = false;
            string stringLiteral = "";

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                // Handle string literals
                if (c == '"')
                {
                    if (!inString)
                    {
                        // Starting a string
                        if (token != "")
                        {
                            tokens.Add(token);
                            token = "";
                        }
                        inString = true;
                        stringLiteral = "\"";
                    }
                    else
                    {
                        // Ending a string
                        stringLiteral += '"';
                        tokens.Add(stringLiteral);
                        stringLiteral = "";
                        inString = false;
                    }
                    continue;
                }

                if (inString)
                {
                    stringLiteral += c;
                    continue;
                }

                if (IsWhiteSpace(c))
                {
                    if (token != "")
                    {
                        tokens.Add(token);
                        token = "";
                    }
                    continue;
                }

                if (IsLetterOrDigit(c) || c == '_')
                {
                    token += c;
                    continue;
                }

                if (token != "")
                {
                    tokens.Add(token);
                    token = "";
                }

                if (i + 1 < input.Length)
                {
                    char next = input[i + 1];
                    string twoChar = c.ToString() + next.ToString();

                    if (twoChar == "==" || twoChar == "!=" || twoChar == "&&" || twoChar == "||")
                    {
                        tokens.Add(twoChar);
                        i++;
                        continue;
                    }
                    if (c == '&' || c == '|')
                    {
                        tokens.Add(c.ToString()); // لإضافة & أو | كـ Token لوحدها
                        continue;
                    }

                }

                if ("+-*/%=<>(){};,!".IndexOf(c) != -1)
                {
                    tokens.Add(c.ToString());
                }
            }

            if (token != "")
            {
                tokens.Add(token);
            }

            // If we're still in a string at the end, add it as is
            if (inString && stringLiteral != "")
            {
                tokens.Add(stringLiteral);
            }

            return tokens;
        }

        private bool IsWhiteSpace(char c)
        {
            return c == ' ' || c == '\t' || c == '\n' || c == '\r';
        }

        private bool IsLetterOrDigit(char c)
        {
            return (c >= 'a' && c <= 'z') ||
                   (c >= 'A' && c <= 'Z') ||
                   (c >= '0' && c <= '9');
        }

        private bool IsNumber(string token)
        {
            bool dotFound = false;
            for (int i = 0; i < token.Length; i++)
            {
                if (token[i] == '.')
                {
                    if (dotFound) return false;
                    dotFound = true;
                }
                else if (!(token[i] >= '0' && token[i] <= '9'))
                {
                    return false;
                }
            }
            return token.Length > 0;
        }

        private bool IsBoolean(string token)
        {
            return token == "true" || token == "false";
        }

        private bool IsVariable(string token)
        {
            if (token.Length == 0) return false;

            // Skip keywords and boolean literals
            if (Contains(keywords, token) || IsBoolean(token))
                return false;

            char first = token[0];
            if (!((first >= 'a' && first <= 'z') || (first >= 'A' && first <= 'Z') || first == '_'))
                return false;

            for (int i = 1; i < token.Length; i++)
            {
                char c = token[i];
                if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_'))
                    return false;
            }

            return true;
        }

        private bool Contains(string[] arr, string value)
        {
            foreach (string s in arr)
            {
                if (s == value)
                    return true;
            }
            return false;
        }
    }
}