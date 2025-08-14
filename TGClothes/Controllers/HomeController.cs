using Common;
using Data.Services;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TGClothes.Models;

namespace TGClothes.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMenuService _menuService;
        private readonly ISlideService _slideService;
        private readonly IProductService _productService;
        private readonly INewsCategoryService _categoryService;
        private readonly IProductCategoryService _productCategoryService;

        public HomeController(
            IMenuService menuService, 
            ISlideService slideService, 
            IProductService productService,
            INewsCategoryService categoryService,
            IProductCategoryService productCategoryService)
        {
            _menuService = menuService;
            _slideService = slideService;
            _productService = productService;
            _categoryService = categoryService;
            _productCategoryService = productCategoryService;
        }

        // GET: Home
        public ActionResult Index()
        {
            var model = _productCategoryService.GetAll();
            ViewBag.Slides = _slideService.GetAll();
            ViewBag.NewProducts = _productService.ListNewProduct(8);
            //ViewBag.FeatureProducts = _productService.ListFeatureProduct(8);
            ViewBag.SaleProducts = _productService.ListSaleProduct(8);
            ViewBag.TopSeller = _productService.ListTopProduct(8);
            return View(model);
        }

        [ChildActionOnly]
        public ActionResult TopMenu()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            return PartialView();
        }

        [ChildActionOnly]
        public ActionResult MainMenu()
        {
            var model = _menuService.GetByGroupId(1);
            return PartialView(model);
        }



        [ChildActionOnly]
        public PartialViewResult HeaderCart()
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            var list = new List<CartItem>();
            
            if (user != null)
            {
                var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
                var cart = Session[cartKey];
                if (cart != null)
                {
                    list = (List<CartItem>)cart;
                }
            }
            else
            {
                // Nếu không có user, clear tất cả cart sessions để tránh hiển thị dữ liệu cũ
                var sessionKeys = Session.Keys.Cast<string>().Where(key => key.StartsWith(CommonConstants.CART_SESSION)).ToList();
                foreach (var key in sessionKeys)
                {
                    Session[key] = null;
                }
                // Đảm bảo trả về list rỗng
                list = new List<CartItem>();
            }
            
            // Đảm bảo list không null và có ít nhất 0 items
            if (list == null)
            {
                list = new List<CartItem>();
            }
            
            // Force clear nếu không có user
            if (user == null)
            {
                list.Clear();
            }
            
            return PartialView(list);
        }

        [ChildActionOnly]
        public ActionResult Footer()
        {
            var model = _productCategoryService.GetAll();
            ViewBag.Category = _categoryService.GetAll();
            return PartialView(model);
        }

        public ActionResult FixMetaTitles()
        {
            _productCategoryService.FixDuplicateMetaTitles();
            return RedirectToAction("Index");
        }


    }
}