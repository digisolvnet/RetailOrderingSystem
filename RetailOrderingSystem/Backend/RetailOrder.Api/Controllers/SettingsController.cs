using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RetailOrder.Api.Hubs;
using RetailOrder.Core.Entities;
using RetailOrder.Infrastructure.Data;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace RetailOrder.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<StoreHub> _hub;
        private readonly IWebHostEnvironment _env;
        private static readonly string[] AllowedCurrencies = { "USD", "INR", "EUR", "GBP", "AED" };

        public SettingsController(ApplicationDbContext context, IHubContext<StoreHub> hub, IWebHostEnvironment env)
        {
            _context = context;
            _hub = hub;
            _env = env;
        }

        [HttpGet]
        public async Task<ActionResult<object>> GetSettings()
        {
            var setting = await _context.StoreSettings.FirstOrDefaultAsync(s => s.Id == 1);
            return Ok(new
            {
                shopName = setting?.ShopName ?? "RetailOrder",
                currencyCode = setting?.CurrencyCode ?? "USD"
            });
        }

        [HttpGet("currency")]
        public async Task<ActionResult<object>> GetCurrency()
        {
            var setting = await _context.StoreSettings.FirstOrDefaultAsync(s => s.Id == 1);
            return Ok(new
            {
                shopName = setting?.ShopName ?? "RetailOrder",
                currencyCode = setting?.CurrencyCode ?? "USD"
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("currency")]
        public async Task<ActionResult<object>> UpdateCurrency([FromBody] UpdateCurrencyDto dto)
        {
            var code = (dto.CurrencyCode ?? "").Trim().ToUpperInvariant();
            if (!AllowedCurrencies.Contains(code))
                return BadRequest(new { message = "Unsupported currency code." });

            var setting = await _context.StoreSettings.FirstOrDefaultAsync(s => s.Id == 1);
            if (setting == null)
            {
                setting = new StoreSetting { Id = 1, CurrencyCode = code };
                _context.StoreSettings.Add(setting);
            }
            else
            {
                setting.CurrencyCode = code;
            }

            await _context.SaveChangesAsync();
            await _hub.Clients.All.SendAsync("CurrencyUpdated", setting.CurrencyCode);
            return Ok(new { currencyCode = setting.CurrencyCode });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("instances")]
        public ActionResult<IEnumerable<StoreInstanceDto>> GetStoreInstances()
        {
            var list = new List<StoreInstanceDto>
            {
                new StoreInstanceDto
                {
                    StoreKey = "default",
                    ShopName = "RetailOrder (Main)",
                    CurrencyCode = "USD",
                    Database = "RetailOrderDb",
                    WebUrl = "http://localhost:4200",
                    ApiUrl = "http://localhost:5271"
                }
            };

            var dir = new DirectoryInfo(_env.ContentRootPath);
            string? instancesPath = null;
            while (dir != null)
            {
                var candidate = Path.Combine(dir.FullName, "instances");
                if (Directory.Exists(candidate))
                {
                    instancesPath = candidate;
                    break;
                }
                dir = dir.Parent;
            }

            if (instancesPath != null)
            {
                foreach (var storeDir in Directory.GetDirectories(instancesPath))
                {
                    var appSettingsPath = Path.Combine(storeDir, "appsettings.json");
                    var proxyPath = Path.Combine(storeDir, "proxy.conf.json");
                    if (!System.IO.File.Exists(appSettingsPath)) continue;

                    using var doc = JsonDocument.Parse(System.IO.File.ReadAllText(appSettingsPath));
                    var root = doc.RootElement;
                    var shopName = root.TryGetProperty("StoreConfig", out var sc) && sc.TryGetProperty("ShopName", out var sn)
                        ? sn.GetString() ?? Path.GetFileName(storeDir)
                        : Path.GetFileName(storeDir);
                    var currency = root.TryGetProperty("StoreConfig", out var sc2) && sc2.TryGetProperty("CurrencyCode", out var cc)
                        ? cc.GetString() ?? "INR"
                        : "INR";
                    var webUrl = root.TryGetProperty("AllowedOrigin", out var ao)
                        ? ao.GetString() ?? ""
                        : "";
                    var connStr = root.TryGetProperty("ConnectionStrings", out var cs) && cs.TryGetProperty("DefaultConnection", out var dc)
                        ? dc.GetString() ?? ""
                        : "";
                    var dbName = connStr.Split(';').FirstOrDefault(p => p.TrimStart().StartsWith("Database="))?.Split('=').LastOrDefault() ?? "";

                    var apiUrl = "";
                    if (System.IO.File.Exists(proxyPath))
                    {
                        using var pDoc = JsonDocument.Parse(System.IO.File.ReadAllText(proxyPath));
                        if (pDoc.RootElement.TryGetProperty("/api", out var apiObj) && apiObj.TryGetProperty("target", out var tgt))
                        {
                            apiUrl = tgt.GetString() ?? "";
                        }
                    }

                    list.Add(new StoreInstanceDto
                    {
                        StoreKey = Path.GetFileName(storeDir),
                        ShopName = shopName,
                        CurrencyCode = currency,
                        Database = dbName,
                        WebUrl = webUrl,
                        ApiUrl = apiUrl
                    });
                }
            }

            return Ok(list);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("instances")]
        public ActionResult<StoreInstanceDto> CreateStoreInstance([FromBody] CreateStoreInstanceDto dto)
        {
            var shopName = (dto.ShopName ?? "").Trim();
            var rawKey = (dto.StoreKey ?? shopName).Trim().ToLowerInvariant();
            var cleanKey = new string(rawKey.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
            if (string.IsNullOrWhiteSpace(shopName) || string.IsNullOrWhiteSpace(cleanKey))
                return BadRequest(new { message = "Valid ShopName and StoreKey are required." });

            var currency = string.IsNullOrWhiteSpace(dto.CurrencyCode) ? "INR" : dto.CurrencyCode.Trim().ToUpperInvariant();
            var apiPort = dto.ApiPort > 0 ? dto.ApiPort : 5283;
            var webPort = dto.WebPort > 0 ? dto.WebPort : 4203;

            var dir = new DirectoryInfo(_env.ContentRootPath);
            string? rootDir = null;
            while (dir != null)
            {
                if (System.IO.File.Exists(Path.Combine(dir.FullName, "create-store-instance.ps1")) || Directory.Exists(Path.Combine(dir.FullName, "instances")))
                {
                    rootDir = dir.FullName;
                    break;
                }
                dir = dir.Parent;
            }
            if (rootDir == null)
                return StatusCode(500, new { message = "Project root directory not found." });

            var instanceDir = Path.Combine(rootDir, "instances", cleanKey);
            Directory.CreateDirectory(instanceDir);
            Directory.CreateDirectory(Path.Combine(instanceDir, "wwwroot", "uploads"));

            var dbName = $"RetailOrderDb_{cleanKey}";
            var appSettings = JsonSerializer.Serialize(new
            {
                Logging = new { LogLevel = new { Default = "Information", Microsoft_AspNetCore = "Warning" } },
                AllowedHosts = "*",
                AllowedOrigin = $"http://localhost:{webPort}",
                StoreConfig = new { ShopName = shopName, CurrencyCode = currency },
                ConnectionStrings = new
                {
                    DefaultConnection = $"Server=(localdb)\\v11.0;Database={dbName};Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False;"
                }
            }, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(Path.Combine(instanceDir, "appsettings.json"), appSettings);

            var proxyJson = $@"{{
  ""/api"": {{
    ""target"": ""http://localhost:{apiPort}"",
    ""secure"": false,
    ""changeOrigin"": true
  }},
  ""/hubs"": {{
    ""target"": ""http://localhost:{apiPort}"",
    ""secure"": false,
    ""ws"": true,
    ""changeOrigin"": true
  }}
}}";
            System.IO.File.WriteAllText(Path.Combine(instanceDir, "proxy.conf.json"), proxyJson);

            var dockerCompose = $@"services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      ACCEPT_EULA: ""Y""
      MSSQL_SA_PASSWORD: ""StrongPass@123""
  api:
    build:
      context: ../../Backend
      dockerfile: Dockerfile
    environment:
      ASPNETCORE_URLS: ""http://+:8080""
      ConnectionStrings__DefaultConnection: ""Server=sqlserver;Database={dbName};User Id=sa;Password=StrongPass@123;TrustServerCertificate=True;""
      AllowedOrigin: ""http://localhost:{webPort}""
      StoreConfig__ShopName: ""{shopName}""
      StoreConfig__CurrencyCode: ""{currency}""
    ports:
      - ""{apiPort}:8080""
    depends_on:
      - sqlserver
  web:
    build:
      context: ../../Frontend/retail-order-app
      dockerfile: Dockerfile
    ports:
      - ""{webPort}:80""
    depends_on:
      - api
";
            System.IO.File.WriteAllText(Path.Combine(instanceDir, "docker-compose.yml"), dockerCompose);

            return Ok(new StoreInstanceDto
            {
                StoreKey = cleanKey,
                ShopName = shopName,
                CurrencyCode = currency,
                Database = dbName,
                WebUrl = $"http://localhost:{webPort}",
                ApiUrl = $"http://localhost:{apiPort}"
            });
        }
    }

    public class CreateStoreInstanceDto
    {
        public string ShopName { get; set; } = string.Empty;
        public string StoreKey { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = "INR";
        public int ApiPort { get; set; } = 5283;
        public int WebPort { get; set; } = 4203;
    }

    public class StoreInstanceDto
    {
        public string StoreKey { get; set; } = string.Empty;
        public string ShopName { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = string.Empty;
        public string Database { get; set; } = string.Empty;
        public string WebUrl { get; set; } = string.Empty;
        public string ApiUrl { get; set; } = string.Empty;
    }

    public class UpdateCurrencyDto
    {
        public string CurrencyCode { get; set; } = "USD";
    }
}
