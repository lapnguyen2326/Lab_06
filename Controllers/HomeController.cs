using Microsoft.AspNetCore.Mvc;

namespace Lab_06.Controllers
{
    public class HomeController : Controller
    {
        // Bước 7: Sau khi đăng nhập hiển thị Email người dùng
        public IActionResult Index()
        {
            return View();
        }
    }
}
