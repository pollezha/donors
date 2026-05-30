using System.Net;
using System.Text;

namespace Donors.Shared.Tests.Testing;

public sealed class FakeHttpHandler : HttpMessageHandler
{
    public List<HttpRequestMessage> Requests { get; } = new();
    public List<string> RequestBodies { get; } = new();
    public Queue<HttpResponseMessage> Responses { get; } = new();

    public FakeHttpHandler Enqueue(HttpStatusCode code, string? json = null,
        string mediaType = "application/json")
    {
        var resp = new HttpResponseMessage(code);
        if (json is not null)
            resp.Content = new StringContent(json, Encoding.UTF8, mediaType);
        Responses.Enqueue(resp);
        return this;
    }

    public FakeHttpHandler EnqueueBytes(HttpStatusCode code, byte[] bytes, string mediaType)
    {
        var resp = new HttpResponseMessage(code) { Content = new ByteArrayContent(bytes) };
        resp.Content.Headers.ContentType = new(mediaType);
        Responses.Enqueue(resp);
        return this;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req,
        CancellationToken ct)
    {
        Requests.Add(req);
        RequestBodies.Add(req.Content is null ? "" : await req.Content.ReadAsStringAsync(ct));
        if (Responses.Count == 0)
            throw new InvalidOperationException("FakeHttpHandler: no canned response queued");
        return Responses.Dequeue();
    }
}
