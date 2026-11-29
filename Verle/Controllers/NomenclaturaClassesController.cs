using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using NuGet.Packaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Verle.Data;
using Verle.Data.Models;
using Verle.ViewModels;

namespace Verle.Controllers
{
    public class NomenclaturaClassesController : Controller
    {
        private readonly VerleContext _context;

        public NomenclaturaClassesController(VerleContext context)
        {
            _context = context;
        }

        // GET: NomenclaturaClasses
        public async Task<IActionResult> Index()
        {
            return View(await _context.NomenclaturaClasses.ToListAsync());
        }

        // GET: NomenclaturaClasses/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nomenclaturaClass = await _context.NomenclaturaClasses
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nomenclaturaClass == null)
            {
                return NotFound();
            }

            return View(nomenclaturaClass);
        }

        private async Task<SelectListItem[]> LoadOptionsAsync()
        {
            var data = await _context.NomenclaturaClasses.AsNoTracking().Select(x => new
            {
                x.Id,
                x.ParentId,
                x.Name
            }).ToListAsync();

            SelectListItem[] getTree(long? parentID = null, int lvl = 0)
            {
                var result = new List<SelectListItem>();
                var childs = data
                    .Where(x => x.ParentId == parentID)
                    .Select(x => new SelectListItem()
                    {
                        Value = x.Id.ToString(),
                        Text = new string('-', lvl * 3) + x.Name,
                    }).ToArray();

                foreach (var child in childs)
                {
                    result.Add(child);
                    result.AddRange(getTree(long.Parse(child.Value), lvl+1));
                }

                return result.ToArray();
            }

            return getTree();
        }

        // GET: NomenclaturaClasses/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.ParentOptions = await LoadOptionsAsync();

            return View();
        }

        // POST: NomenclaturaClasses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ParentId,Name")] NomenclaturaClass nomenclaturaClass)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nomenclaturaClass);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(nomenclaturaClass);
        }

        // GET: NomenclaturaClasses/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nomenclaturaClass = await _context.NomenclaturaClasses.FindAsync(id);
            if (nomenclaturaClass == null)
            {
                return NotFound();
            }
            return View(nomenclaturaClass);
        }

        // POST: NomenclaturaClasses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,Name")] NomenclaturaClass nomenclaturaClass)
        {
            if (id != nomenclaturaClass.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nomenclaturaClass);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NomenclaturaClassExists(nomenclaturaClass.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(nomenclaturaClass);
        }

        // GET: NomenclaturaClasses/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nomenclaturaClass = await _context.NomenclaturaClasses
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nomenclaturaClass == null)
            {
                return NotFound();
            }

            return View(nomenclaturaClass);
        }

        // POST: NomenclaturaClasses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var nomenclaturaClass = await _context.NomenclaturaClasses.FindAsync(id);
            if (nomenclaturaClass != null)
            {
                _context.NomenclaturaClasses.Remove(nomenclaturaClass);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NomenclaturaClassExists(long id)
        {
            return _context.NomenclaturaClasses.Any(e => e.Id == id);
        }
    }
}
