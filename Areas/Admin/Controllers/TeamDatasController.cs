using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Bilet_7.Data;
using Bilet_7.Models;
using Microsoft.AspNetCore.Authorization;
using NuGet.ContentModel;

namespace Bilet_7.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TeamDatasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TeamDatasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/TeamDatas
        public async Task<IActionResult> Index()
        {
            return View(await _context.teamDatas.ToListAsync());
        }

        // GET: Admin/TeamDatas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teamData = await _context.teamDatas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (teamData == null)
            {
                return NotFound();
            }

            return View(teamData);
        }

        // GET: Admin/TeamDatas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/TeamDatas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,WorkRole,ImageUrl")] TeamData teamData)
        {
            if (ModelState.IsValid)
            {
                if (teamData.ImageUrl == "team-1.jpg" || teamData.ImageUrl == "team-2.jpg" || teamData.ImageUrl == "team-3.jpg")
                {
                    _context.Add(teamData);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(teamData);
        }

        // GET: Admin/TeamDatas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teamData = await _context.teamDatas.FindAsync(id);
            if (teamData == null)
            {
                return NotFound();
            }
            return View(teamData);
        }

        // POST: Admin/TeamDatas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,WorkRole,ImageUrl")] TeamData teamData)
        {
            if (id != teamData.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(teamData);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TeamDataExists(teamData.Id))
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
            return View(teamData);
        }

        // GET: Admin/TeamDatas/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var teamData = await _context.teamDatas
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (teamData == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(teamData);
        //}

        // POST: Admin/TeamDatas/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var teamData = await _context.teamDatas.FindAsync(id);
            if (teamData != null)
            {
                _context.teamDatas.Remove(teamData);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TeamDataExists(int id)
        {
            return _context.teamDatas.Any(e => e.Id == id);
        }
    }
}
