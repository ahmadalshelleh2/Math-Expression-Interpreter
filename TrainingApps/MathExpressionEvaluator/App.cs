using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpFundamentals.ConsoleApp.TrainingApps.MathExpressionEvaluator
{
    public static class App
    {
        /* simple math expression evaluator
         * ask the user to enter math expression
         * evaluate the expression and print the result  
         */
        public static void Run(string[] args)
        {
            while (true)
            {
                Console.Write("plz enter math expression: ");
                var input = Console.ReadLine();
                var expr = ExpressionParser.Parse(input);
                Console.WriteLine($"Left side = {expr.LeftSideOperand}, Operation = {expr.Operation},Right side = {expr.RightSideOperand}");
                Console.WriteLine($"{input} = {EvaluateExpression(expr)}");
            }
        }
        private static object EvaluateExpression(MathExpression expr)
        {
            if (expr.Operation == MathOperation.Addition)
                return expr.LeftSideOperand + expr.RightSideOperand;
            else if (expr.Operation == MathOperation.Subtraction)
                return expr.LeftSideOperand - expr.RightSideOperand;
            else if (expr.Operation == MathOperation.Multiplication)
                return expr.LeftSideOperand * expr.RightSideOperand;
            else if (expr.Operation == MathOperation.Division)
                return expr.LeftSideOperand / expr.RightSideOperand;
            else if (expr.Operation == MathOperation.Modulus)
                return expr.LeftSideOperand % expr.RightSideOperand;
            else if (expr.Operation == MathOperation.Power)
                return Math.Pow(expr.LeftSideOperand, expr.RightSideOperand);
            else if (expr.Operation == MathOperation.Sin)
                return Math.Sin(expr.LeftSideOperand);
            else if (expr.Operation == MathOperation.Cos)
                return Math.Cos(expr.LeftSideOperand);
            else if (expr.Operation == MathOperation.Tan)
                return Math.Tan(expr.LeftSideOperand);
            return 0;
        }
    }
}
