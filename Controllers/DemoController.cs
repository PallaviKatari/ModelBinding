using Microsoft.AspNetCore.Mvc;
using ModelBinding.Models;

namespace ModelBinding.Controllers
{
    public class DemoController : Controller
    {
        // ---------------- BASIC MODEL BINDING ----------------
        public IActionResult Basic() => View(new BasicDto());

        [HttpPost]
        public IActionResult Basic(BasicDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            TempData["Toast"] = "Customer saved successfully!";
            return RedirectToAction(nameof(Basic));
        }


        // ---------------- NESTED MODEL BINDING ----------------
        public IActionResult Nested() => View(new CustomerDto());

        [HttpPost]
        public IActionResult Nested(CustomerDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            TempData["Toast"] = "Customer saved!";
            return RedirectToAction(nameof(Nested));
        }


        // ---------------- COLLECTION BINDING (List<T>) ----------------
        public IActionResult Collection()
        {
            return View(new OrderListDto
            {
                Orders = new List<OrderDto>
            {
                new(), new() // two empty rows
            }
            });
        }

        [HttpPost]
        public IActionResult Collection(OrderListDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            TempData["Toast"] = "Orders submitted!";
            return RedirectToAction(nameof(Collection));
        }


        // ---------------- FILE UPLOAD ----------------
        public IActionResult FileUpload() => View(new UploadDto());

        [HttpPost]
        public IActionResult FileUpload(UploadDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Create directory if missing
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            // Save file
            var filePath = Path.Combine(path, model.File.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                model.File.CopyTo(stream);
            }

            TempData["Toast"] = "File upload successful!";
            return RedirectToAction(nameof(FileUpload));
        }
    }

}
