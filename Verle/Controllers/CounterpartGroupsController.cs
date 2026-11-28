using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Verle.Data;
using Verle.Models;
using Verle.ViewModels;

namespace Verle.Controllers
{

    public class CounterpartGroupsController : Controller
    {
        private readonly VerleContext _context;

        public CounterpartGroupsController(VerleContext context)
        {
            _context = context;
        }

        // GET: CounterpartGroups
        public async Task<IActionResult> Index()
        {
            var groups = await _context.ClientGroups
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            return View(groups);
        }

        // GET: CounterpartGroups/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var counterpartGroup = await _context.ClientGroups
                .FirstOrDefaultAsync(m => m.Id == id);
            if (counterpartGroup == null)
            {
                return NotFound();
            }

            return View(counterpartGroup);
        }

        // GET: CounterpartGroups/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new ClientGroupFormViewModel();

            return View(model);
        }

        // POST: CounterpartGroups/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClientGroupFormViewModel model)
        {
            model.Name = model.Name?.Trim() ?? string.Empty;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var group = new ClientGroup
            {
                Name = model.Name
            };

            _context.ClientGroups.Add(group);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: CounterpartGroups/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var group = await _context.ClientGroups
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id.Value);

            if (group is null)
            {
                return NotFound();
            }

            var model = new ClientGroupFormViewModel
            {
                Id = group.Id,
                Name = group.Name,
            };

            return View(model);
        }

        // POST: CounterpartGroups/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClientGroupFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            model.Name = model.Name?.Trim() ?? string.Empty;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var group = await _context.ClientGroups
                .FirstOrDefaultAsync(x => x.Id == id);

            if (group is null)
            {
                return NotFound();
            }

            group.Name = model.Name;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: CounterpartGroups/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var counterpartGroup = await _context.ClientGroups
                .FirstOrDefaultAsync(m => m.Id == id);
            if (counterpartGroup == null)
            {
                return NotFound();
            }

            return View(counterpartGroup);
        }

        // POST: CounterpartGroups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var counterpartGroup = await _context.ClientGroups.FindAsync(id);
            if (counterpartGroup != null)
            {
                _context.ClientGroups.Remove(counterpartGroup);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CounterpartGroupExists(int id)
        {
            return _context.ClientGroups.Any(e => e.Id == id);
        }
    }
}
