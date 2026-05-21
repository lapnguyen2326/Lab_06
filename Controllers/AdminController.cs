using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab_06.Controllers
{
    // Bước 8: Tạo AdminController, sử dụng [Authorize] để chỉ cho phép
    //         người dùng đã đăng nhập truy cập
    [Authorize]
    public class AdminController : Controller
    {
        // Bước 8: Tạo action Index() trong AdminController
        public IActionResult Index()
        {
            return View();
        }
    }
}
