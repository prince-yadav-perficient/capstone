namespace OpsMind.Ai.Application.Contracts
{
    public interface IAppContext<T> where T : class
    {
        public T Get();
        public void Set(T data);
    }
}
