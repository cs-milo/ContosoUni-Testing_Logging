using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContosoUniversity.Data;
using ContosoUniversity.Models;
using ContosoUniversity.ViewModels;
using ContosoUniversity.Services;

namespace ContosoUniversity.Controllers
{
    public class StudentsController : Controller
    {
        private readonly SchoolContext _context;
        private readonly ILogger<StudentsController> _logger;
        private readonly StudentNameService _nameService;
        private const int PageSize = 10;

        public StudentsController(SchoolContext context, ILogger<StudentsController> logger, StudentNameService nameService)
        {
            _context = context;
            _logger = logger;
            _nameService = nameService;
        }

        public async Task<IActionResult> Index(string? sort, string? search, int page = 1)
        {
            _logger.LogInformation("Students.Index sort={Sort} search={Search} page={Page}", sort, search, page);

            ViewData["CurrentSort"] = sort;
            ViewData["NameSort"] = string.IsNullOrEmpty(sort) ? "name_desc" : "";
            ViewData["DateSort"] = sort == "date" ? "date_desc" : "date";
            ViewData["CurrentFilter"] = search;

            var query = _context.Students.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(s => s.LastName.Contains(search) || s.FirstMidName.Contains(search));

            query = sort switch
            {
                "name_desc" => query.OrderByDescending(s => s.LastName),
                "date" => query.OrderBy(s => s.EnrollmentDate),
                "date_desc" => query.OrderByDescending(s => s.EnrollmentDate),
                _ => query.OrderBy(s => s.LastName)
            };

            var total = await query.CountAsync();
            var students = await query.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();

            ViewData["TotalPages"] = (int)Math.Ceiling(total / (double)PageSize);
            ViewData["Page"] = page;

            return View(students);
        }

        public IActionResult Create() => View(new ViewModels.StudentEditViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ViewModels.StudentEditViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var fullName = _nameService.FormatFullName(vm.FirstMidName, vm.LastName);
            _logger.LogInformation("CreateStudent attempt FullName={FullName} EnrollmentDate={EnrollmentDate}", fullName, vm.EnrollmentDate);

            var s = new Student { LastName = vm.LastName, FirstMidName = vm.FirstMidName, EnrollmentDate = vm.EnrollmentDate };
            _context.Students.Add(s);
            await _context.SaveChangesAsync();

            _logger.LogInformation("StudentCreated StudentId={StudentId} LastName={LastName} FirstMidName={FirstMidName}", s.ID, s.LastName, s.FirstMidName);

            TempData["Status"] = "Student created.";
            return RedirectToAction(nameof(Index));
        }
    }
}
