using CarInspectionApp.Data;
using CarInspectionApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarInspectionApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            return View();
        }

        public IActionResult Vehicles()
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            var brands = _context.Brands
                .Include(b => b.Models)
                .ToList();

            return View(brands);
        }

        [HttpPost]
        public IActionResult AddBrand(string brandName)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            if (!string.IsNullOrWhiteSpace(brandName))
            {
                var exists = _context.Brands.Any(b => b.BrandName == brandName);

                if (!exists)
                {
                    _context.Brands.Add(new Brand
                    {
                        BrandName = brandName
                    });

                    _context.SaveChanges();
                }
            }

            return RedirectToAction("Vehicles");
        }

        [HttpPost]
        public IActionResult AddModel(int brandId, string modelName)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            if (!string.IsNullOrWhiteSpace(modelName))
            {
                var exists = _context.CarModels.Any(m => m.ModelName == modelName);

                if (!exists)
                {
                    _context.CarModels.Add(new CarModel
                    {
                        BrandId = brandId,
                        ModelName = modelName
                    });

                    _context.SaveChanges();
                }
            }

            return RedirectToAction("Vehicles");
        }

        public IActionResult Stations()
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            ViewBag.Cities = _context.Cities.ToList();

            var stations = _context.Stations
                .Include(s => s.City)
                .Include(s => s.Workers)
                .Include(s => s.TimeSlots)
                .ToList();

            return View(stations);
        }

        [HttpPost]
        public IActionResult AddStation(Station station)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            int? adminId = HttpContext.Session.GetInt32("AdminId");

            if (adminId == null)
                return RedirectToAction("Login", "Auth");

            station.AdminId = adminId.Value;

            _context.Stations.Add(station);
            _context.SaveChanges();

            return RedirectToAction("Stations");
        }

        [HttpPost]
        public IActionResult AddWorker(Worker worker)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            _context.Workers.Add(worker);
            _context.SaveChanges();

            return RedirectToAction("Stations");
        }

        [HttpPost]
        public IActionResult AddTimeSlot(TimeSlot timeSlot)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            timeSlot.Status = "Free";

            _context.TimeSlots.Add(timeSlot);
            _context.SaveChanges();

            return RedirectToAction("Stations");
        }

        public IActionResult DeleteTimeSlot(int id)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            var slot = _context.TimeSlots.FirstOrDefault(t => t.TimeSlotId == id);

            if (slot == null)
                return NotFound();

            if (slot.Status == "Occupied")
                return RedirectToAction("Stations");

            _context.TimeSlots.Remove(slot);
            _context.SaveChanges();

            return RedirectToAction("Stations");
        }

        public IActionResult Appointments()
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            var appointments = _context.Appointments
                .Include(a => a.Vehicle)
                    .ThenInclude(v => v.User)
                .Include(a => a.Vehicle)
                    .ThenInclude(v => v.CarModel)
                    .ThenInclude(m => m.Brand)
                .Include(a => a.TimeSlot)
                    .ThenInclude(t => t.Station)
                    .ThenInclude(s => s.City)
                .Include(a => a.Worker)
                .ToList();

            return View(appointments);
        }

        [HttpPost]
        public IActionResult ChangeAppointmentStatus(int appointmentId, string status)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            var appointment = _context.Appointments
                .FirstOrDefault(a => a.AppointmentId == appointmentId);

            if (appointment == null)
                return NotFound();

            appointment.Status = status;

            _context.SaveChanges();

            return RedirectToAction("Appointments");
        }

        public IActionResult DeleteWorker(int id)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            var worker = _context.Workers.FirstOrDefault(w => w.WorkerId == id);

            if (worker == null)
                return NotFound();

            bool hasAppointments = _context.Appointments.Any(a => a.WorkerId == id);

            if (hasAppointments)
                return RedirectToAction("Stations");

            _context.Workers.Remove(worker);
            _context.SaveChanges();

            return RedirectToAction("Stations");
        }

        public IActionResult DeleteStation(int id)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            var station = _context.Stations
                .Include(s => s.Workers)
                .Include(s => s.TimeSlots)
                .FirstOrDefault(s => s.StationId == id);

            if (station == null)
                return NotFound();

            bool hasAppointments = _context.Appointments
                .Any(a => a.TimeSlot.StationId == id || a.Worker.StationId == id);

            if (hasAppointments)
                return RedirectToAction("Stations");

            _context.TimeSlots.RemoveRange(station.TimeSlots);
            _context.Workers.RemoveRange(station.Workers);
            _context.Stations.Remove(station);

            _context.SaveChanges();

            return RedirectToAction("Stations");
        }

        public IActionResult DeleteModel(int id)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            var carModel = _context.CarModels.FirstOrDefault(m => m.CarModelId == id);

            if (carModel == null)
                return NotFound();

            bool hasVehicles = _context.Vehicles.Any(v => v.CarModelId == id);

            if (hasVehicles)
                return RedirectToAction("Vehicles");

            _context.CarModels.Remove(carModel);
            _context.SaveChanges();

            return RedirectToAction("Vehicles");
        }

        public IActionResult DeleteBrand(int id)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
                return RedirectToAction("Login", "Auth");

            var brand = _context.Brands
                .Include(b => b.Models)
                .FirstOrDefault(b => b.BrandId == id);

            if (brand == null)
                return NotFound();

            bool hasVehicles = _context.Vehicles
                .Any(v => v.CarModel.BrandId == id);

            if (hasVehicles)
                return RedirectToAction("Vehicles");

            _context.CarModels.RemoveRange(brand.Models);
            _context.Brands.Remove(brand);

            _context.SaveChanges();

            return RedirectToAction("Vehicles");
        }
    }
}
