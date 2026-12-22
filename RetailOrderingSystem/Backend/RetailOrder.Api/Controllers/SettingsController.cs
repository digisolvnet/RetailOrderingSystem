using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RetailOrder.Api.Hubs;
using RetailOrder.Core.Entities;
using RetailOrder.Infrastructure.Data;
using System.Linq;
using System.Threading.Tasks;

namespace RetailOrder.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<StoreHub> _hub;
        private static readonly string[] AllowedCurrencies = { "USD", "INR", "EUR", "GBP", "AED" };

        public SettingsController(ApplicationDbContext context, IHubContext<StoreHub> hub)
        {
            _context = context;
            _hub = hub;
        }

        [HttpGet("currency")]
        public async Task<ActionResult<object>> GetCurrency()
        {
            var setting = await _context.StoreSettings.FirstOrDefaultAsync(s => s.Id == 1);
            return Ok(new { currencyCode = setting?.CurrencyCode ?? "USD" });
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
    }

    public class UpdateCurrencyDto
    {
        public string CurrencyCode { get; set; } = "USD";
    }
}
