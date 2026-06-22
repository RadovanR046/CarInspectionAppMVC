using CarInspectionApp.Data;
using CarInspectionApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarInspectionApp.Controllers
{
    public class VehicleController : Controller
    {
        private readonly AppDbContext _context;

        public VehicleController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "user")
                return RedirectToAction("Login", "Auth");

            int? userId = HttpContext.Session.GetInt32("UserId");

            var vehicles = _context.Vehicles
                .Include(v => v.CarModel)
                .ThenInclude(m => m.Brand)
                .Where(v => v.UserId == userId)
                .ToList();

            return View(vehicles);
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "user")
                return RedirectToAction("Login", "Auth");

            ViewBag.CarModels = _context.CarModels
                .Include(m => m.Brand)
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Vehicle vehicle)
        {
            if (HttpContext.Session.GetString("Role") != "user")
                return RedirectToAction("Login", "Auth");

            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Auth");

            vehicle.UserId = userId.Value;

            _context.Vehicles.Add(vehicle);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("Role") != "user")
                return RedirectToAction("Login", "Auth");

            int? userId = HttpContext.Session.GetInt32("UserId");

            var vehicle = _context.Vehicles
                .FirstOrDefault(v => v.VehicleId == id && v.UserId == userId);

            if (vehicle == null)
                return NotFound();

            _context.Vehicles.Remove(vehicle);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("Role") != "user")
                return RedirectToAction("Login", "Auth");

            int? userId = HttpContext.Session.GetInt32("UserId");

            var vehicle = _context.Vehicles
                .FirstOrDefault(v => v.VehicleId == id && v.UserId == userId);

            if (vehicle == null)
                return NotFound();

            ViewBag.CarModels = _context.CarModels
                .Include(m => m.Brand)
                .ToList();

            return View(vehicle);
        }

        [HttpPost]
        public IActionResult Edit(Vehicle vehicle)
        {
            if (HttpContext.Session.GetString("Role") != "user")
                return RedirectToAction("Login", "Auth");

            int? userId = HttpContext.Session.GetInt32("UserId");

            var existingVehicle = _context.Vehicles
                .FirstOrDefault(v => v.VehicleId == vehicle.VehicleId && v.UserId == userId);

            if (existingVehicle == null)
                return NotFound();

            existingVehicle.VinNumber = vehicle.VinNumber;
            existingVehicle.CarModelId = vehicle.CarModelId;
            existingVehicle.EngineDisplacement = vehicle.EngineDisplacement;
            existingVehicle.FuelType = vehicle.FuelType;
            existingVehicle.TransmissionType = vehicle.TransmissionType;
            existingVehicle.ProductionYear = vehicle.ProductionYear;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}