using CarInspectionApp.Data;
using CarInspectionApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarInspectionApp.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly AppDbContext _context;

        public AppointmentController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "user")
                return RedirectToAction("Login", "Auth");

            int? userId = HttpContext.Session.GetInt32("UserId");

            var appointments = _context.Appointments
                .Include(a => a.Vehicle)
                    .ThenInclude(v => v.CarModel)
                    .ThenInclude(m => m.Brand)
                .Include(a => a.TimeSlot)
                    .ThenInclude(t => t.Station)
                    .ThenInclude(s => s.City)
                .Include(a => a.Worker)
                .Where(a => a.Vehicle.UserId == userId)
                .ToList();

            return View(appointments);
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "user")
                return RedirectToAction("Login", "Auth");

            int? userId = HttpContext.Session.GetInt32("UserId");

            ViewBag.Vehicles = _context.Vehicles
                .Include(v => v.CarModel)
                .ThenInclude(m => m.Brand)
                .Where(v => v.UserId == userId)
                .ToList();

            ViewBag.TimeSlots = _context.TimeSlots
                .Include(t => t.Station)
                .ThenInclude(s => s.City)
                .Where(t => t.Status == null || t.Status == "" || t.Status == "Free")
                .ToList();

            ViewBag.Workers = _context.Workers
                .Include(w => w.Station)
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Appointment appointment)
        {
            if (HttpContext.Session.GetString("Role") != "user")
                return RedirectToAction("Login", "Auth");

            appointment.Status = "Pending";

            _context.Appointments.Add(appointment);

            var slot = _context.TimeSlots.Find(appointment.TimeSlotId);
            if (slot != null)
            {
                slot.Status = "Occupied";
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Cancel(int id)
        {
            if (HttpContext.Session.GetString("Role") != "user")
                return RedirectToAction("Login", "Auth");

            int? userId = HttpContext.Session.GetInt32("UserId");

            var appointment = _context.Appointments
                .Include(a => a.Vehicle)
                .FirstOrDefault(a =>
                    a.AppointmentId == id &&
                    a.Vehicle.UserId == userId);

            if (appointment == null)
                return NotFound();

            appointment.Status = "Cancelled";

            var slot = _context.TimeSlots
                .Find(appointment.TimeSlotId);

            if (slot != null)
            {
                slot.Status = "Free";
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}