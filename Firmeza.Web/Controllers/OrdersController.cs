// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.Rendering;
// using Microsoft.EntityFrameworkCore;
// using Firmeza.Web.Data;
// using Firmeza.Web.Models;
//
// namespace Firmeza.Web
// {
//     public class OrdersController : Controller
//     {
//         private readonly ApplicationDbContext _context;
//
//         public OrdersController(ApplicationDbContext context)
//         {
//             _context = context;
//         }
//
//         // GET: Orders
//         public async Task<IActionResult> Index()
//         {
//             return View(await _context.Clients.ToListAsync());
//         }
//
//         // GET: Orders/Details/5
//         public async Task<IActionResult> Details(Guid? id)
//         {
//             if (id == null)
//             {
//                 return NotFound();
//             }
//
//             var client = await _context.Clients
//                 .FirstOrDefaultAsync(m => m.Id == id);
//             if (client == null)
//             {
//                 return NotFound();
//             }
//
//             return View(client);
//         }
//
//         // GET: Orders/Create
//         public IActionResult Create()
//         {
//             return View();
//         }
//
//         // POST: Orders/Create
//         // To protect from overposting attacks, enable the specific properties you want to bind to.
//         // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//         [HttpPost]
//         [ValidateAntiForgeryToken]
//         public async Task<IActionResult> Create([Bind("Id,Name,LastName,Email,PhoneNumber,Age,IsActive")] Client client)
//         {
//             if (ModelState.IsValid)
//             {
//                 client.Id = Guid.NewGuid();
//                 _context.Add(client);
//                 await _context.SaveChangesAsync();
//                 return RedirectToAction(nameof(Index));
//             }
//             return View(client);
//         }
//
//         // GET: Orders/Edit/5
//         public async Task<IActionResult> Edit(Guid? id)
//         {
//             if (id == null)
//             {
//                 return NotFound();
//             }
//
//             var client = await _context.Clients.FindAsync(id);
//             if (client == null)
//             {
//                 return NotFound();
//             }
//             return View(client);
//         }
//
//         // POST: Orders/Edit/5
//         // To protect from overposting attacks, enable the specific properties you want to bind to.
//         // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//         [HttpPost]
//         [ValidateAntiForgeryToken]
//         public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,LastName,Email,PhoneNumber,Age,IsActive")] Client client)
//         {
//             if (id != client.Id)
//             {
//                 return NotFound();
//             }
//
//             if (ModelState.IsValid)
//             {
//                 try
//                 {
//                     _context.Update(client);
//                     await _context.SaveChangesAsync();
//                 }
//                 catch (DbUpdateConcurrencyException)
//                 {
//                     if (!ClientExists(client.Id))
//                     {
//                         return NotFound();
//                     }
//                     else
//                     {
//                         throw;
//                     }
//                 }
//                 return RedirectToAction(nameof(Index));
//             }
//             return View(client);
//         }
//
//         // GET: Orders/Delete/5
//         public async Task<IActionResult> Delete(Guid? id)
//         {
//             if (id == null)
//             {
//                 return NotFound();
//             }
//
//             var client = await _context.Clients
//                 .FirstOrDefaultAsync(m => m.Id == id);
//             if (client == null)
//             {
//                 return NotFound();
//             }
//
//             return View(client);
//         }
//
//         // POST: Orders/Delete/5
//         [HttpPost, ActionName("Delete")]
//         [ValidateAntiForgeryToken]
//         public async Task<IActionResult> DeleteConfirmed(Guid id)
//         {
//             var client = await _context.Clients.FindAsync(id);
//             if (client != null)
//             {
//                 _context.Clients.Remove(client);
//             }
//
//             await _context.SaveChangesAsync();
//             return RedirectToAction(nameof(Index));
//         }
//
//         private bool ClientExists(Guid id)
//         {
//             return _context.Clients.Any(e => e.Id == id);
//         }
//     }
// }
