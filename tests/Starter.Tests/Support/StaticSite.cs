using System.Net;
using System.Net.Sockets;

namespace Starter.Tests.Support;

/// <summary>Serves the built-in mock site in /site from a free local port. Tests never touch a third-party site.</summary>
public sealed class StaticSite : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly string _root;
    public string BaseUrl { get; }

    public StaticSite(string root)
    {
        _root = Path.GetFullPath(root);
        var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        BaseUrl = $"http://127.0.0.1:{port}/";
        _listener.Prefixes.Add(BaseUrl);
        _listener.Start();
        _ = Task.Run(Loop);
    }

    private async Task Loop()
    {
        while (_listener.IsListening)
        {
            HttpListenerContext ctx;
            try { ctx = await _listener.GetContextAsync(); } catch { return; }
            var rel = ctx.Request.Url!.AbsolutePath.TrimStart('/');
            if (rel == "") rel = "index.html";
            var file = Path.GetFullPath(Path.Combine(_root, rel));
            if (!file.StartsWith(_root) || !File.Exists(file)) { ctx.Response.StatusCode = 404; ctx.Response.Close(); continue; }
            ctx.Response.ContentType = Path.GetExtension(file) switch { ".css" => "text/css", ".html" => "text/html; charset=utf-8", _ => "application/octet-stream" };
            var bytes = await File.ReadAllBytesAsync(file);
            await ctx.Response.OutputStream.WriteAsync(bytes);
            ctx.Response.Close();
        }
    }

    public static string FindSiteFolder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "site"))) dir = dir.Parent;
        return dir == null ? throw new DirectoryNotFoundException("site folder not found") : Path.Combine(dir.FullName, "site");
    }

    public void Dispose() { _listener.Stop(); _listener.Close(); }
}
