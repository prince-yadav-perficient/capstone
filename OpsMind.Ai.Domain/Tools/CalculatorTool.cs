using Microsoft.SemanticKernel;
using OpsMind.Ai.Domain.Contracts;
using System.ComponentModel;

namespace OpsMind.Ai.Domain.Tools
{
    public class CalculatorTool : IAgentTool
    {
        public string Name => "CalculatorTool";

        public string Description => "A tool that performs basic arithmetic operations.";

        public string Instruction => """use arthamatic transation here""";

        public string Category => "Utility";

        [KernelFunction, Description("Perform addition of two numbers.")]
        public double Add([Description("The first number")] double a, [Description("The second number")] double b)
        {
            Console.WriteLine("Addition is called");
            return a + b;
        }

        [KernelFunction, Description("Perform subtraction of two numbers.")]
        public double Subtract([Description("The first number")] double a, [Description("The second number")] double b)
        {
            Console.WriteLine("Subtraction is called");
            return a - b;
        }

        [KernelFunction, Description("Perform multiplication of two numbers.")]
        public double Multiply([Description("The first number")] double a, [Description("The second number")] double b)
        {
            Console.WriteLine("Multiplication is called");
            return a * b;
        }

        [KernelFunction, Description("Perform division of two numbers.")]
        public double Divide([Description("The first number")] double a, [Description("The second number")] double b)
        {
            Console.WriteLine("Division is called");
            return a / b;
        }
    }
}
