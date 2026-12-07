using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
namespace MHub;
public static class CloudVault
{
    static HttpClient Client(string token)
    {
        if(string.IsNullOrWhiteSpace(token)) throw new ArgumentException("GitHub token required.");
        var c = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(45) };
        c.DefaultRequestHeaders.UserAgent.ParseAdd("M-Hub/0.2.0");
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",token);
        c.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return c;
    }
    static async Task<string> Verify(HttpClient c,string repo)
    {
        if(!Regex.IsMatch(repo,@"^[A-Za-z0-9_-]+/[A-Za-z0-9_.-]+$")) throw new ArgumentException("Invalid repository.");
        string url="https://api.github.com/repos/"+repo;
        using var r=await c.GetAsync(url);r.EnsureSuccessStatusCode();
        using var doc=JsonDocument.Parse(await r.Content.ReadAsStringAsync());
        var root=doc.RootElement;
        if(!root.GetProperty("private").GetBoolean() || root.GetProperty("visibility").GetString()!="private" || !string.Equals(root.GetProperty("full_name").GetString(),repo,StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Vault must be the configured private repository.");
        return url;
    }
    public static async Task<string> Upload(string repo,string token,byte[] encryptedZip)
    {
        if(encryptedZip.Length>16*1024*1024+4096)throw new InvalidDataException("Archive too large.");
        using var c=Client(token);string url=await Verify(c,repo);
        string id=Guid.NewGuid().ToString("N")+".zip";
        using var body=new StringContent(JsonSerializer.Serialize(new{message="Encrypted vehicle backup",content=Convert.ToBase64String(encryptedZip)}),Encoding.UTF8,"application/json");
        using var r=await c.PutAsync(url+"/contents/backups/"+id,body);r.EnsureSuccessStatusCode();return id;
    }
    public static async Task<string[]> List(string repo,string token)
    {
        using var c=Client(token);string url=await Verify(c,repo);
        using var r=await c.GetAsync(url+"/contents/backups");
        if(r.StatusCode==System.Net.HttpStatusCode.NotFound)return Array.Empty<string>();
        r.EnsureSuccessStatusCode();using var doc=JsonDocument.Parse(await r.Content.ReadAsStringAsync());
        return doc.RootElement.EnumerateArray().Select(x=>x.GetProperty("name").GetString()??"").Where(x=>Regex.IsMatch(x,@"^[a-f0-9]{32}\.zip$")).ToArray();
    }
    public static async Task<byte[]> Download(string repo,string token,string id)
    {
        if(!Regex.IsMatch(id,@"^[a-f0-9]{32}\.zip$"))throw new ArgumentException("Invalid backup ID.");
        using var c=Client(token);string url=await Verify(c,repo);
        using var request=new HttpRequestMessage(HttpMethod.Get,url+"/contents/backups/"+id);
        request.Headers.Accept.Clear();request.Headers.Accept.ParseAdd("application/vnd.github.raw+json");
        using var r=await c.SendAsync(request,HttpCompletionOption.ResponseHeadersRead);r.EnsureSuccessStatusCode();
        using var input=await r.Content.ReadAsStreamAsync();using var output=new MemoryStream();byte[] buffer=new byte[8192];int n;
        while((n=await input.ReadAsync(buffer))>0){if(output.Length+n>16*1024*1024+4096)throw new InvalidDataException("Archive too large.");output.Write(buffer,0,n);}
        return output.ToArray();
    }
}
