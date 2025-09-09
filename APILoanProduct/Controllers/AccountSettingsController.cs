using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APILoanProduct.Models;
using APILoanProduct.Data;

namespace APILoanProduct.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountSettingsController : ControllerBase
    {
        private readonly context _context;

        public AccountSettingsController(context context)
        {
            _context = context;
        }

        // GET: api/AccountSettings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AccountSettings>>> GetAccountSettings()
        {
            return await _context.AccountSettings.ToListAsync();
        }

        // GET: api/AccountSettings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AccountSettings>> GetAccountSettings(int id)
        {
            var accountSettings = await _context.AccountSettings.FindAsync(id);

            if (accountSettings == null)
            {
                return NotFound();
            }

            return accountSettings;
        }

        // PUT: api/AccountSettings/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAccountSettings(int id, AccountSettings accountSettings)
        {
            if (id != accountSettings.settingId)
            {
                return BadRequest();
            }

            _context.Entry(accountSettings).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AccountSettingsExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/AccountSettings
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<AccountSettings>> PostAccountSettings(AccountSettings accountSettings)
        {
            _context.AccountSettings.Add(accountSettings);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAccountSettings", new { id = accountSettings.settingId }, accountSettings);
        }

        // DELETE: api/AccountSettings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAccountSettings(int id)
        {
            var accountSettings = await _context.AccountSettings.FindAsync(id);
            if (accountSettings == null)
            {
                return NotFound();
            }

            _context.AccountSettings.Remove(accountSettings);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AccountSettingsExists(int id)
        {
            return _context.AccountSettings.Any(e => e.settingId == id);
        }
    }
}
