using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Firmeza.Web.Data;
using Firmeza.Web.Models;
using Firmeza.Web.Service;

namespace Firmeza.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        // public async Task<IActionResult> Index()
        // {rrrrrrrrrr
        //     var products = await _service.GetAllAsync();
        //     return View(products);
        // }
        
        
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
                return View(product);

            await _service.CreateAsync(product);
            return RedirectToAction(nameof(Index));
        }
        
        public async Task<IActionResult> Index(int page = 1)
        {
            var products = await _service.GetPagedAsync(page);
            return View(products);
        }

    }
}
