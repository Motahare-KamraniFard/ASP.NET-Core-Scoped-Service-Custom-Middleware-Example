namespace ScopedMiddlewareSample.Services
{
    public class RequestIdService : IRequestIdService
    {
        private readonly string _requestid;

        public RequestIdService()
        {
            _requestid = Guid.NewGuid().ToString();
        }

        public string GetRequestId() => _requestid;
    }
}
