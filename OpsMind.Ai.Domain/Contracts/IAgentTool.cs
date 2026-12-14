namespace OpsMind.Ai.Domain.Contracts
{
    public interface IAgentTool
    {
        public string Name { get; }
        public string Description { get; }
        public string Instruction { get; }
        public string Category { get; }

    }
}
