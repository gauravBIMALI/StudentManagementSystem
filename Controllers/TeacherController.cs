using Microsoft.AspNetCore.Mvc;

namespace StudentManagementSystem.Controllers
{
    public class TeacherController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
