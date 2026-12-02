using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentRecordSystem.Data;
using StudentRecordSystem.Models;

namespace StudentRecordSystem.Controllers;

public class StudentsController : Controller
{
    private readonly StudentRepository repo;

    public StudentsController(StudentRepository repo)
    {
        this.repo = repo;
    }

    // Fills the course dropdown
    private void LoadCourses()
    {
        ViewBag.Courses = new SelectList(repo.GetCourses(), "CourseId", "CourseName");
    }

    // READ: list + search
    public IActionResult Index(string? search)
    {
        search = (search ?? "").Trim();
        ViewBag.Search = search;

        try
        {
            List<Student> list = repo.GetAll(search);

            if (search != "" && list.Count == 0)
                ViewBag.NoResults = "No student matches \"" + search + "\".";

            return View(list);
        }
        catch (Exception ex)
        {
            ViewBag.Error = "Could not load students. Is MySQL running in XAMPP? " + ex.Message;
            return View(new List<Student>());
        }
    }

    // READ: one student
    public IActionResult Details(string id)
    {
        try
        {
            Student? s = repo.GetById(id);
            if (s == null)
            {
                TempData["Error"] = "This student no longer exists.";
                return RedirectToAction(nameof(Index));
            }
            return View(s);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Database error: " + ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // CREATE: show the empty form
    public IActionResult Create()
    {
        LoadCourses();
        return View(new Student());
    }

    // CREATE: save
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Student s)
    {
        s.StudentId = (s.StudentId ?? "").Trim();
        s.FullName = (s.FullName ?? "").Trim();
        if (s.Email != null) s.Email = s.Email.Trim().ToLower();

        if (s.DateOfBirth.HasValue && s.DateOfBirth.Value.Date > DateTime.Today)
            ModelState.AddModelError("DateOfBirth", "Date of birth cannot be in the future.");

        try
        {
            if (s.StudentId != "" && repo.Exists(s.StudentId))
                ModelState.AddModelError("StudentId", "A student with this ID already exists.");

            if (!ModelState.IsValid)
            {
                LoadCourses();
                return View(s);
            }

            repo.Add(s);
            TempData["Success"] = "Student added successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "The operation could not be completed. " + ex.Message);
            LoadCourses();
            return View(s);
        }
    }

    // UPDATE: show the form with saved data
    public IActionResult Edit(string id)
    {
        try
        {
            Student? s = repo.GetById(id);
            if (s == null)
            {
                TempData["Error"] = "This student no longer exists.";
                return RedirectToAction(nameof(Index));
            }

            LoadCourses();
            return View(s);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Database error: " + ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // UPDATE: save
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Student s)
    {
        s.FullName = (s.FullName ?? "").Trim();
        if (s.Email != null) s.Email = s.Email.Trim().ToLower();

        if (s.DateOfBirth.HasValue && s.DateOfBirth.Value.Date > DateTime.Today)
            ModelState.AddModelError("DateOfBirth", "Date of birth cannot be in the future.");

        if (!ModelState.IsValid)
        {
            LoadCourses();
            return View(s);
        }

        try
        {
            int rows = repo.Update(s);
            if (rows == 0)
            {
                TempData["Error"] = "This student no longer exists.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Student updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "The operation could not be completed. " + ex.Message);
            LoadCourses();
            return View(s);
        }
    }

    // DELETE: confirmation page
    public IActionResult Delete(string id)
    {
        try
        {
            Student? s = repo.GetById(id);
            if (s == null)
            {
                TempData["Error"] = "This student no longer exists.";
                return RedirectToAction(nameof(Index));
            }
            return View(s);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Database error: " + ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // DELETE: after the user confirms
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(string id)
    {
        try
        {
            int rows = repo.Delete(id);
            if (rows == 0)
                TempData["Error"] = "This student no longer exists.";
            else
                TempData["Success"] = "Student deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Delete failed: " + ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}