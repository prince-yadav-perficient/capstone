using Microsoft.SemanticKernel;
using OpsMind.Ai.Domain.Contracts;
using System.ComponentModel;

namespace OpsMind.Ai.Domain.Tools
{
    public class CurrencyTool : IAgentTool
    {
        public string Name => "CurrencyTool";
        public string Description => "A tool that provides current exchange rates for various currencies.";
        public string Instruction => """
            This will only give converstion form INR to diffrent tool.
            Inside it the data is in upper case so give the name of currency in upper case
            """;
        public string Category => "Finance";

        [KernelFunction, Description("Gives current exchange rates")]
        public double GetExchangeRates([Description("The currency to convert to")] string convertTo)
        {
            var exchangeRates = new Dictionary<string, double>
            {
                { "USD", 1.0 },
                { "EUR", 0.85 },
                { "GBP", 0.75 },
                { "JPY", 110.0 },
                { "CAD", 1.25 }
            };

            return exchangeRates.ContainsKey(convertTo) ? exchangeRates[convertTo] : 1.0;
        }
    }
}
