using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.DAL;
using SchoolManagementSystem.Models;
using System.Security.Cryptography.Xml;

namespace SchoolManagementSystem.Controllers
{
    public class SchoolController : Controller
    {
        private readonly SchoolContext _context;
        public SchoolController(SchoolContext context)
        {
            _context = context;
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(Register register)
        {
            if (ModelState.IsValid)
            {
                bool userExists = _context.Users
            .Any(x => x.UserName.ToLower().Trim() == register.UserName.ToLower().Trim());

                if (userExists)
                {
                    ModelState.AddModelError("UserName", "Username already exists.");
                    return View(register);
                }

                var user = new User
                {
                    FirstName = register.FirstName,
                    LastName = register.LastName,
                    UserName = register.UserName,
                    Password = register.Password
                };
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(register);
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(Login login)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Users.FirstOrDefault(x => x.UserName == login.Username && x.Password == login.Password);
                if (user != null)
                {
                    return RedirectToAction("Index", "School");
                }
                else
                {
                    ViewBag.ErrorMessage = "Invalid username or password";
                }

            }
            return View(login);
        }


        // GET: Display all attendance records
        public async Task<IActionResult> Index()
        {
            return View(await _context.TeacherAttendances.ToListAsync());
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TeacherAttendance attendance)
        {
            if (ModelState.IsValid)
            {
                attendance.TotalPresentDays = CalculatePresentDays(attendance);

                _context.TeacherAttendances.Add(attendance);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(attendance);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var attendance = await _context.TeacherAttendances.FindAsync(id);

            if (attendance == null)
            {
                return NotFound();
            }

            return View(attendance);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TeacherAttendance attendance)
        {
            if (id != attendance.TeacherId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                attendance.TotalPresentDays = CalculatePresentDays(attendance);

                _context.Update(attendance);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(attendance);
        }

        // GET: Details
        public async Task<IActionResult> Details(int id)
        {
            var attendance = await _context.TeacherAttendances.FindAsync(id);

            if (attendance == null)
            {
                return NotFound();
            }

            return View(attendance);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int id)
        {
            var attendance = await _context.TeacherAttendances.FindAsync(id);

            if (attendance == null)
            {
                return NotFound();
            }

            return View(attendance);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var attendance = await _context.TeacherAttendances.FindAsync(id);

            if (attendance != null)
            {
                _context.TeacherAttendances.Remove(attendance);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Method to calculate total present days
        private int CalculatePresentDays(TeacherAttendance attendance)
        {
            int total = 0;

            if (attendance.Monday == "P") total++;
            if (attendance.Tuesday == "P") total++;
            if (attendance.Wednesday == "P") total++;
            if (attendance.Thursday == "P") total++;
            if (attendance.Friday == "P") total++;
            if (attendance.Saturday == "P") total++;
            if (attendance.Sunday == "P") total++;

            return total;
        }
    }
}


