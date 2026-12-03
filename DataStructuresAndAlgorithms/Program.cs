namespace DataStructuresAndAlgorithms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Balanced("(){}]"));  
            Console.WriteLine(Balanced("(){}[]"));

            Console.WriteLine(InfixToPostfix("a+b*c"));
            Console.WriteLine(EvaluatePostfix("35+2*"));
        }

        public static bool Balanced(string str)
        {
            Stack<char> stack = new Stack<char>();
            for(int i = 0; i < str.Length; i++) 
            {
                if(str[i] == '(' || str[i] == '{' || str[i] == '[')
                {
                    stack.Push(str[i]);
                }
                else if (str[i] == ')' || str[i] == '}' || str[i] == ']')
                {
                    if (stack.IsEmpty())
                        return false;
                    else if (!IsMatchingPair(stack.Top(), str[i]))
                        return false;
                    else
                        stack.Pop();
                }
            }
            return stack.IsEmpty();
        }

        private static bool IsMatchingPair(int character1, int character2)
        {
            if (character1 == '(' && character2 == ')')
                return true;
            else if (character1 == '{' && character2 == '}')
                return true;
            else if (character1 == '[' && character2 == ']')
                return true;
            else
                return false;
        }
    
        public static string InfixToPostfix(string infix)
        {
            Stack<char> stk = new Stack<char>();
            string output = "";

            for(int i = 0; i < infix.Length; i++)
            {
                if(Char.IsWhiteSpace(infix[i]))
                    continue;
                else if (Char.IsLetterOrDigit(infix[i]))
                    output += infix[i];
                else if(infix[i] == '(')
                    stk.Push(infix[i]);
                else if (infix[i] == ')')
                {
                    while (!stk.IsEmpty() && stk.Top() != '(')
                    {
                        output += stk.Top();
                        stk.Pop();
                    }
                    stk.Pop(); // Pop the '(' from the stack
                }
                else
                {
                    while (!stk.IsEmpty() && Precedence(stk.Top()) >= Precedence(infix[i]))
                    {
                        output += stk.Top();
                        stk.Pop();
                    }
                    stk.Push(infix[i]);
                }
            }
            while (!stk.IsEmpty())
            {
                output += stk.Top();
                stk.Pop();
            }
            return output;
        }

        public static int Precedence(char op)
        {
            if (op == '+' || op == '-')
                return 1;
            if (op == '*' || op == '/')
                return 2;
            return 0;
        }
    
        public static float EvaluatePostfix(string postfix)
        {
            Stack<float> stk = new Stack<float>();
            for (int i = 0; i < postfix.Length; i++)
            {
                if(Char.IsDigit(postfix[i]))
                {
                    stk.Push(float.Parse(postfix[i].ToString()));
                }
                else
                {
                    float val2 = stk.Top();
                    stk.Pop();
                    float val1 = stk.Top();
                    stk.Pop();

                    switch (postfix[i])
                    {
                        case '+':
                            stk.Push(val1 + val2);
                            break;
                        case '-':
                            stk.Push(val1 - val2);
                            break;
                        case '*':
                            stk.Push(val1 * val2);
                            break;
                        case '/':
                            stk.Push(val1 / val2);
                            break;
                    }
                }
            }
            return stk.Top();
        }
    }
}
