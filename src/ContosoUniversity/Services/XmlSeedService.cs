using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using ContosoUniversity.Data;
using ContosoUniversity.Models;

namespace ContosoUniversity.Services
{
    public class XmlSeedService(SchoolContext context)
    {
        private readonly SchoolContext _context = context;

        public async Task ImportAsync(string xmlPath, CancellationToken ct = default)
        {
            var doc = XDocument.Load(xmlPath);
            var root = doc.Root ?? throw new InvalidOperationException("Missing root element");

            foreach (var c in root.Element("Courses")?.Elements("Course") ?? Enumerable.Empty<XElement>())
            {
                int id = (int)c.Attribute("CourseID")!;
                string title = (string)c.Attribute("Title")!;
                int credits = (int)c.Attribute("Credits")!;

                var course = await _context.Courses.FirstOrDefaultAsync(x => x.CourseID == id, ct);
                if (course == null) _context.Courses.Add(new Course { CourseID = id, Title = title, Credits = credits });
                else { course.Title = title; course.Credits = credits; }
            }
            await _context.SaveChangesAsync(ct);

            foreach (var s in root.Element("Students")?.Elements("Student") ?? Enumerable.Empty<XElement>())
            {
                string last = (string)s.Attribute("LastName")!;
                string first = (string)s.Attribute("FirstMidName")!;
                DateTime enroll = DateTime.Parse((string)s.Attribute("EnrollmentDate")!);

                var student = await _context.Students
                    .FirstOrDefaultAsync(x => x.LastName == last && x.FirstMidName == first && x.EnrollmentDate == enroll, ct);
                if (student == null)
                {
                    student = new Student { LastName = last, FirstMidName = first, EnrollmentDate = enroll };
                    _context.Students.Add(student);
                    await _context.SaveChangesAsync(ct);
                }

                foreach (var e in s.Elements("Enrollment"))
                {
                    int courseId = (int)e.Attribute("CourseID")!;
                    Grade? grade = null;
                    var gradeAttr = e.Attribute("Grade")?.Value;
                    if (!string.IsNullOrEmpty(gradeAttr) && Enum.TryParse<Grade>(gradeAttr, out var g)) grade = g;

                    bool exists = await _context.Enrollments.AnyAsync(en =>
                        en.StudentID == student.ID && en.CourseID == courseId, ct);
                    if (!exists) _context.Enrollments.Add(new Enrollment { StudentID = student.ID, CourseID = courseId, Grade = grade });
                }
            }
            await _context.SaveChangesAsync(ct);
        }
    }

    public class StudentNameService
    {
        public string FormatFullName(string first, string last)
        {
            string f = (first ?? string.Empty).Trim();
            string l = (last ?? string.Empty).Trim();
            return string.IsNullOrEmpty(f + l) ? string.Empty : $"{f} {l}".Trim();
        }

        public bool LooksValid(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (name.Length < 2 || name.Length > 50) return false;
            foreach (var ch in name)
            {
                if (!(char.IsLetter(ch) || ch == ' ' || ch == '-' || ch == '\'')) return false;
            }
            return true;
        }
    }
}
