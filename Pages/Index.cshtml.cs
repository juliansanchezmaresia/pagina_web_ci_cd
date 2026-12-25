using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PaginaWebCiCd.Pages;

public class IndexModel : PageModel
{
    public string Hostname { get; private set; } = string.Empty;
    public string Framework { get; private set; } = string.Empty;
    public string OsDescription { get; private set; } = string.Empty;
    public string EnvironmentName { get; private set; } = string.Empty;

    private readonly IWebHostEnvironment _env;

    public IndexModel(IWebHostEnvironment env)
    {
        _env = env;
    }

    public void OnGet()
    {
        Hostname = Environment.MachineName;
        Framework = RuntimeInformation.FrameworkDescription;
        OsDescription = RuntimeInformation.OSDescription;
        EnvironmentName = _env.EnvironmentName;
    }
}
