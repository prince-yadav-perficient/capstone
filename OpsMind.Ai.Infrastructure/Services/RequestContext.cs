using OpsMind.Ai.Application.Contracts;

namespace OpsMind.Ai.Infrastructure.Services
{
    public class RequestContext<T> : IAppContext<T> where T : class
    {
        private T _data;
        public T Get()
        {
            return _data;
        }

        public void Set(T data)
        {
            _data = data;
        }
    }
}
