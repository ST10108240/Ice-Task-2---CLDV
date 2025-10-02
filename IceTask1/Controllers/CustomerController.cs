using IceTask1.Models;
using IceTask1.Services;
using Microsoft.AspNetCore.Mvc;

namespace IceTask1.Controllers
{
    public class CustomersController : Controller
    {
        private readonly TableStorageService _storage;

        public CustomersController(TableStorageService storage)
        {
            _storage = storage;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            var customers = await _storage.GetAllCustomersAsync();
            return View(customers);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerEntity customer)
        {
            if (ModelState.IsValid)
            {
                await _storage.AddCustomerAsync(customer);
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customers/Edit
        public async Task<IActionResult> Edit(string partitionKey, string rowKey)
        {
            var customer = await _storage.GetCustomerAsync(partitionKey, rowKey);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: Customers/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CustomerEntity customer)
        {
            if (ModelState.IsValid)
            {
                await _storage.UpdateCustomerAsync(customer);
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customers/Delete
        public async Task<IActionResult> Delete(string partitionKey, string rowKey)
        {
            var customer = await _storage.GetCustomerAsync(partitionKey, rowKey);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: Customers/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string partitionKey, string rowKey)
        {
            await _storage.DeleteCustomerAsync(partitionKey, rowKey);
            return RedirectToAction(nameof(Index));
        }
    }
}
