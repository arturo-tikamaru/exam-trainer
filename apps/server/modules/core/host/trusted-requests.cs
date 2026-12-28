namespace ExamTrainer.Core.Host;

public static class TrustedRequests
{
    public static bool IsTrusted(HttpRequest request, IReadOnlyCollection<string> allowedHosts)
    {
        var host = request.Host.Value;
        if (host is null || !allowedHosts.Contains(host))
            return false;
        if (HttpMethods.IsGet(request.Method))
            return true;
        return request.HasJsonContentType() && request.Headers.Origin == $"http://{host}";
    }
}
