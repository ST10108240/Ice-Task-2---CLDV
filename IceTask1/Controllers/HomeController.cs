using IceTask1.Models;
using IceTask1.Services;
using Microsoft.AspNetCore.Mvc;

namespace IceTask1.Controllers
{
    public class HomeController : Controller
    {
        private readonly TableStorageService _tableService;

        public HomeController(TableStorageService tableService)
        {
            _tableService = tableService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CustomerEntity customer)
        {
            // Always set PartitionKey + RowKey (needed by Azure Table Storage)
            customer.PartitionKey = "Customer";
            customer.RowKey = Guid.NewGuid().ToString();

            await _tableService.AddCustomerAsync(customer);

            ViewBag.Message = "Customer saved to Azure Table Storage ✅";
            return View("Index"); // reloads the Index view
        }
    }
}
