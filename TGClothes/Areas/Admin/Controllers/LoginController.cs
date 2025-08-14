using Common;
using Data.Services;
using System.Linq;
using System.Web.Mvc;
using TGClothes.Models;

namespace TGClothes.Areas.Admin.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAccountService _user;

        public LoginController(IAccountService user)
        {
           _user = user;
        }

        // GET: Admin/Login
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                var result = _user.LoginByEmail(model.Email, Encryptor.MD5Hash(model.Password), true);
                if (result == 1)
                {
                    var user = _user.GetUserByEmail(model.Email);
                    
                    // Clear tất cả cart sessions cũ trước khi tạo session mới
                    var sessionKeys = Session.Keys.Cast<string>().Where(key => key.StartsWith(CommonConstants.CART_SESSION)).ToList();
                    foreach (var key in sessionKeys)
                    {
                        Session[key] = null;
                    }
                    
                    var userSession = new UserLogin();
                    userSession.Email = user.Email;
                    userSession.UserId = user.Id;
                    userSession.Name = user.Name;
                    Session.Add(CommonConstants.USER_SESSION, userSession);
                    // Kiểm tra quyền admin
                    if (user.GroupId == Common.CommonConstants.ADMIN_GROUP)
                    {
                        return RedirectToAction("Index", "Product", new { area = "Admin" });
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home", new { area = "" });
                    }
                }
                else if (result == 0)
                {
                    ModelState.AddModelError("", "Tài khoản không tồn tại.");
                }
                else if (result == -1)
                {
                    ModelState.AddModelError("", "Tài khoản đang bị khóa.");
                }
                else if (result == -2)
                {
                    ModelState.AddModelError("", "Mật khẩu không đúng.");
                }
                else if (result == -3)
                {
                    ModelState.AddModelError("", "Tài khoản của bạn không có quyền đăng nhập.");
                }
                else
                {
                    ModelState.AddModelError("", "Đăng nhập thất bại.");
                }
            }
            return View("Index");
        }

        public ActionResult Logout()
        {
            // Lưu user info trước khi clear session
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            
            // Clear user session
            Session[CommonConstants.USER_SESSION] = null;
            
            // Clear cart session cho user này (nếu có)
            if (user != null)
            {
                var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
                Session[cartKey] = null;
            }
            
            // Clear tất cả cart sessions để đảm bảo an toàn
            var sessionKeys = Session.Keys.Cast<string>().Where(key => key.StartsWith(CommonConstants.CART_SESSION)).ToList();
            foreach (var key in sessionKeys)
            {
                Session[key] = null;
            }
            
            // Clear all session data
            Session.Clear();
            
            // Abandon session để đảm bảo hoàn toàn clear
            Session.Abandon();
            
            return RedirectToAction("Index", "Login");
        }
    }
}