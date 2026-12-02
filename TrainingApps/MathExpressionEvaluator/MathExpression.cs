using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpFundamentals.ConsoleApp.TrainingApps.MathExpressionEvaluator
{
    public class MathExpression
    {
        // proprites
        // the AST
        public double LeftSideOperand { get; set; }
        public double RightSideOperand { get; set; }
        public MathOperation Operation { get; set; } // enum
    }
}
