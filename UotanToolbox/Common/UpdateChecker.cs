using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace UotanToolbox.Common;

/// <summary>检查 GitHub Releases 上是否有新版本。</summary>
public static class UpdateChecker
{
    public const string Repo = "tuvhh1990-arch/qingyu-toolbox-desktop";

    public const string ReleasePage = "https://github.com/tuvhh1990-arch/qingyu-toolbox-desktop/releases/latest";

    public record UpdateInfo(bool HasUpdate, string LatestVersion, string Notes);

    private static HttpClient CreateClient()
    {
        HttpClient client = new() { Timeout = TimeSpan.FromSeconds(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("QingyuToolbox/" + Global.currentVersion);
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    public static async Task<UpdateInfo> CheckAsync()
    {
        string tag;
        string notes;

        try
        {
            using HttpClient client = CreateClient();
            string json = await client.GetStringAsync($"https://api.github.com/repos/{Repo}/releases/latest").ConfigureAwait(false);
            // 用 JObject 解析，字段缺失时不再抛 RuntimeBinderException
            JObject obj = JObject.Parse(json);
            tag = (string?)obj["tag_name"] ?? string.Empty;
            notes = (string?)obj["body"] ?? string.Empty;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            // API 限流或被网络阻断时，退回到 releases/latest 的跳转地址取 tag
            tag = await GetLatestTagFromRedirectAsync().ConfigureAwait(false);
            notes = string.Empty;
        }

        tag = tag.Trim().TrimStart('v', 'V');
        if (!Version.TryParse(tag, out Version? latest) || !Version.TryParse(Global.currentVersion, out Version? current))
        {
            return new UpdateInfo(false, tag, notes.Trim());
        }

        return new UpdateInfo(latest > current, tag, notes.Trim());
    }

    private static async Task<string> GetLatestTagFromRedirectAsync()
    {
        using HttpClientHandler handler = new() { AllowAutoRedirect = false };
        using HttpClient client = new(handler) { Timeout = TimeSpan.FromSeconds(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("QingyuToolbox/" + Global.currentVersion);

        using HttpResponseMessage resp = await client.GetAsync(ReleasePage).ConfigureAwait(false);
        if (resp.StatusCode is not (HttpStatusCode.Found or HttpStatusCode.MovedPermanently or HttpStatusCode.TemporaryRedirect or HttpStatusCode.SeeOther))
        {
            throw new HttpRequestException($"无法访问 GitHub 获取版本信息（HTTP {(int)resp.StatusCode}），请检查网络后重试。");
        }

        Uri? location = resp.Headers.Location;
        string text = location?.ToString() ?? string.Empty;
        int idx = text.LastIndexOf("/tag/", StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
        {
            throw new HttpRequestException("无法从 GitHub 返回地址中解析版本号，请稍后重试。");
        }

        return text[(idx + "/tag/".Length)..].TrimEnd('/');
    }
}