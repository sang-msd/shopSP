using Common;
using Common.Payment;
using Data.EF;
using Data.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using TGClothes.Models;

namespace TGClothes.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductService _productService;
        private readonly ISizeService _sizeService;
        private readonly IProductStockService _productSizeService;
        private readonly IOrderDetailService _orderDetailService;
        private readonly IOrderService _orderService;
        private readonly IAccountService _accountService;

        public CartController(
            IProductService productService, 
            ISizeService sizeService, 
            IProductStockService productSizeService, 
            IOrderDetailService orderDetailService, 
            IOrderService orderService, IAccountService accountService)
        {
            _productService = productService;
            _sizeService = sizeService;
            _productSizeService = productSizeService;
            _orderDetailService = orderDetailService;
            _orderService = orderService;
            _accountService = accountService;
        }

        // GET: Cart
        public ActionResult Index()
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (user == null)
            {
                return RedirectToAction("Login", "User");
            }

            // Sử dụng session key riêng cho từng user
            var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
            var cart = Session[cartKey];
            var list = new List<CartItem>();
            if (cart != null)
            {
                list = (List<CartItem>)cart;
            }
            ViewBag.SubTotal = SubTotal(user.UserId);
            ViewBag.Promotion = Promotion(user.UserId);
            return View(list);
        }

        public ActionResult AddToCart(CartModel model)
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (user == null)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để thêm vào giỏ hàng." }, JsonRequestBehavior.AllowGet);
            }

            var product = _productService.GetProductById(model.ProductId);
            var size = _sizeService.GetSizeById(model.SizeId);
            var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
            var cart = Session[cartKey];
            if (cart != null)
            {
                var list = (List<CartItem>)cart;
                if (list.Exists(x => x.Product.Id == model.ProductId && x.Size.Id == model.SizeId))
                {
                    foreach (var item in list)
                    {
                        var stock = _productSizeService.GetStock(item.Product.Id, item.Size.Id);
                        if (item.Product.Id == model.ProductId && item.Size.Id == model.SizeId)
                        {
                            if (item.Quantity < stock && stock > 0)
                            {
                                item.Quantity += model.Quantity;
                                Session[cartKey] = list;
                                return Json(new { success = true, message = "Thêm vào giỏ hàng thành công." }, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                return Json(new { success = false, message = "Sản phẩm không được vượt quá số lượng tồn." }, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }
                }
                else
                {
                    //tao moi doi tuong cart item
                    var item = new CartItem();
                    item.Product = product;
                    item.Size = size;
                    item.Quantity = model.Quantity;
                    list.Add(item);
                    Session[cartKey] = list;
                    return Json(new { success = true, message = "Thêm vào giỏ hàng thành công." }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                //tao moi doi tuong cart item
                var item = new CartItem();
                item.Product = product;
                item.Size = size;
                item.Quantity = model.Quantity;
                var list = new List<CartItem>();
                list.Add(item);
                //gan vao session
                Session[cartKey] = list;
            }
            return Json(new { success = true, message = "Thêm vào giỏ hàng thành công." }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Update(string cartModel)
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (user == null)
            {
                return Json(new { status = false, message = "Vui lòng đăng nhập." }, JsonRequestBehavior.AllowGet);
            }

            var jsonCart = new JavaScriptSerializer().Deserialize<List<CartItem>>(cartModel);
            var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
            var sessionCart = (List<CartItem>)Session[cartKey];
            
            if (sessionCart != null)
            {
                foreach (var item in sessionCart)
                {
                    var stock = _productSizeService.GetStock(item.Product.Id, item.Size.Id);
                    var jsonItem = jsonCart.SingleOrDefault(x => x.Product.Id == item.Product.Id && x.Size.Id == item.Size.Id);
                    if (jsonItem != null && jsonItem.Quantity <= stock)
                    {
                        item.Quantity = jsonItem.Quantity;
                    }
                    else
                    {
                        TempData["msg"] = "<script>alert('Sản phẩm không được vượt quá số lượng tồn');</script>";
                        break;
                    }
                }
                Session[cartKey] = sessionCart;
            }
            return Json(new
            {
                status = true
            });
        }

        public JsonResult Delete(long productId, long sizeId)
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (user == null)
            {
                return Json(new { status = false, message = "Vui lòng đăng nhập." }, JsonRequestBehavior.AllowGet);
            }

            var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
            var sessionCart = (List<CartItem>)Session[cartKey];
            if (sessionCart != null)
            {
                sessionCart.RemoveAll(x => x.Product.Id == productId && x.Size.Id == sizeId);
                Session[cartKey] = sessionCart;
            }
            return Json(new
            {
                status = true
            });
        }

        public JsonResult DeleteAll()
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (user == null)
            {
                return Json(new { status = false, message = "Vui lòng đăng nhập." }, JsonRequestBehavior.AllowGet);
            }

            var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
            Session[cartKey] = null;
            return Json(new
            {
                status = true
            });
        }

        public ActionResult Payment()
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (user == null)
            {
                return RedirectToAction("Login", "User");
            }

            var customer = _accountService.GetUserById(user.UserId);
            var data = new CustomerInfo()
            {
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address
            };

            var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
            var cart = Session[cartKey];
            var list = new List<CartItem>();
            if (cart != null)
            {
                list = (List<CartItem>)cart;
            }
            
            // Debug: Log thông tin session
            System.Diagnostics.Debug.WriteLine($"Payment - UserId: {user.UserId}, CartKey: {cartKey}");
            System.Diagnostics.Debug.WriteLine($"Cart session exists: {cart != null}");
            System.Diagnostics.Debug.WriteLine($"Cart items count: {list?.Count ?? 0}");
            
            // Kiểm tra nếu giỏ hàng trống
            if (list == null || list.Count == 0)
            {
                TempData["msg"] = "Giỏ hàng trống. Vui lòng thêm sản phẩm vào giỏ hàng trước khi thanh toán.";
                return RedirectToAction("Index", "Cart");
            }
            
            // Debug: Log thông tin giỏ hàng
            foreach (var item in list)
            {
                System.Diagnostics.Debug.WriteLine($"Product: {item.Product?.Name}, Price: {item.Product?.Price}, PromotionPrice: {item.Product?.PromotionPrice}, Quantity: {item.Quantity}");
            }
            
            var subtotal = SubTotal(user.UserId);
            var promotion = Promotion(user.UserId);
            
            // Debug: Log các giá trị để kiểm tra
            System.Diagnostics.Debug.WriteLine($"Payment - SubTotal: {subtotal}, Promotion: {promotion}");
            
            ViewBag.SubTotal = subtotal;
            ViewBag.Promotion = promotion;
            return View(data);
        }

        #region COD
        [HttpPost]
        public ActionResult PaymentCOD(CustomerInfo model)
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            var order = new Order();
            order.OrderDate = DateTime.Now;
            order.CustomerId = user.UserId;
            order.Name = model.Name;
            order.Email = model.Email;
            order.Phone = model.Phone;
            order.DeliveryAddress = model.Address;
            order.Status = (int)OrderStatus.PENDING;
            order.PaymentMethod = (int)PaymentMethods.COD;

            var id = _orderService.Insert(order);
            var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
            var cart = (List<CartItem>)Session[cartKey];
            foreach (var item in cart)
            {
                var orderDetail = new OrderDetail();
                orderDetail.ProductId = item.Product.Id;
                orderDetail.OrderId = id;
                orderDetail.SizeId = item.Size.Id;
                orderDetail.Price = item.Product.PromotionPrice ?? item.Product.Price;
                orderDetail.Quantity = item.Quantity;
                orderDetail.TotalQuantity = TotalQuantity(user.UserId);
                orderDetail.TotalPrice = Total(user.UserId);

                var stock = _productSizeService.GetProductSizeByProductIdAndSizeId(item.Product.Id, item.Size.Id);
                stock.Stock -= orderDetail.Quantity;
                _productSizeService.Update(stock);

                _orderDetailService.Insert(orderDetail);
            }
            string content = System.IO.File.ReadAllText(Server.MapPath("~/Assets/Client/template/neworder.html"));
            content = content.Replace("{{CustomerName}}", model.Name);
            content = content.Replace("{{Phone}}", model.Phone);
            content = content.Replace("{{OrderDate}}", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            content = content.Replace("{{Address}}", model.Address);
            content = content.Replace("{{Total}}", Total(user.UserId).ToString("N0"));

            new MailHelper().SendMail(model.Email, "Đơn hàng mới từ TunaClothes", content);
            Session[cartKey] = null;
            return Redirect("/hoan-thanh");
        }
        #endregion

        #region VN Pay
        public ActionResult PaymentVnPay()
        {
            var name = Request.Form["name"]; 
            var email = Request.Form["email"]; 
            var phone = Request.Form["address"];
            var address = Request.Form["address"];

            //Thanh toán thành công
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            var order = new Order();
            order.OrderDate = DateTime.Now;
            order.CustomerId = user.UserId;
            order.Name = name;
            order.Email = email;
            order.Phone = phone;
            order.DeliveryAddress = address;
            order.Status = (int)OrderStatus.PENDING;
            order.PaymentMethod = (int)PaymentMethods.VNPAY;

            var id = _orderService.Insert(order);
            var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
            var cart = (List<CartItem>)Session[cartKey];
            foreach (var item in cart)
            {
                var orderDetail = new OrderDetail();
                orderDetail.ProductId = item.Product.Id;
                orderDetail.OrderId = id;
                orderDetail.SizeId = item.Size.Id;
                orderDetail.Price = item.Product.PromotionPrice ?? item.Product.Price;
                orderDetail.Quantity = item.Quantity;
                orderDetail.TotalQuantity = TotalQuantity(user.UserId);
                orderDetail.TotalPrice = Total(user.UserId);

                var stock = _productSizeService.GetProductSizeByProductIdAndSizeId(item.Product.Id, item.Size.Id);
                stock.Stock -= orderDetail.Quantity;
                _productSizeService.Update(stock);

                _orderDetailService.Insert(orderDetail);
            }

            string url = ConfigurationManager.AppSettings["Url"];
            string returnUrl = ConfigurationManager.AppSettings["ReturnUrl"];
            string tmnCode = ConfigurationManager.AppSettings["TmnCode"];
            string hashSecret = ConfigurationManager.AppSettings["HashSecret"];
            string amount = (Total(user.UserId) * 100).ToString();
            VnPayLibrary pay = new VnPayLibrary();

            pay.AddRequestData("vnp_Version", VnPayLibrary.VERSION); //Phiên bản api mà merchant kết nối. Phiên bản hiện tại là 2.0.0
            pay.AddRequestData("vnp_Command", "pay"); //Mã API sử dụng, mã cho giao dịch thanh toán là 'pay'
            pay.AddRequestData("vnp_TmnCode", tmnCode); //Mã website của merchant trên hệ thống của VNPAY (khi đăng ký tài khoản sẽ có trong mail VNPAY gửi về)
            pay.AddRequestData("vnp_Amount", amount); //số tiền cần thanh toán, công thức: số tiền * 100 - ví dụ 10.000 (mười nghìn đồng) --> 1000000
            pay.AddRequestData("vnp_BankCode", "VNBANK"); //Mã Ngân hàng thanh toán (tham khảo: https://sandbox.vnpayment.vn/apis/danh-sach-ngan-hang/), có thể để trống, người dùng có thể chọn trên cổng thanh toán VNPAY
            pay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss")); //ngày thanh toán theo định dạng yyyyMMddHHmmss
            pay.AddRequestData("vnp_CurrCode", "VND"); //Đơn vị tiền tệ sử dụng thanh toán. Hiện tại chỉ hỗ trợ VND
            pay.AddRequestData("vnp_IpAddr", Utils.GetIpAddress()); //Địa chỉ IP của khách hàng thực hiện giao dịch
            pay.AddRequestData("vnp_Locale", "vn"); //Ngôn ngữ giao diện hiển thị - Tiếng Việt (vn), Tiếng Anh (en)
            pay.AddRequestData("vnp_OrderInfo", "Thanh toán đơn hàng"); //Thông tin mô tả nội dung thanh toán
            pay.AddRequestData("vnp_OrderType", "other"); //topup: Nạp tiền điện thoại - billpayment: Thanh toán hóa đơn - fashion: Thời trang - other: Thanh toán trực tuyến
            pay.AddRequestData("vnp_ReturnUrl", returnUrl); //URL thông báo kết quả giao dịch khi Khách hàng kết thúc thanh toán
            pay.AddRequestData("vnp_TxnRef", order.Id.ToString()); //mã hóa đơn
            
            string paymentUrl = pay.CreateRequestUrl(url, hashSecret);

            return Redirect(paymentUrl);
        }

        public ActionResult PaymentConfirm()
        {
            if (Request.QueryString.Count > 0)
            {
                string hashSecret = ConfigurationManager.AppSettings["HashSecret"]; //Chuỗi bí mật
                var vnpayData = Request.QueryString;
                VnPayLibrary pay = new VnPayLibrary();

                //lấy toàn bộ dữ liệu được trả về
                foreach (string s in vnpayData)
                {
                    if (!string.IsNullOrEmpty(s) && s.StartsWith("vnp_") || s.StartsWith("vnp_Inv_"))
                    {
                        pay.AddResponseData(s, vnpayData[s]);

                    }
                }

                long orderId = Convert.ToInt64(pay.GetResponseData("vnp_TxnRef")); //mã hóa đơn
                long vnpayTranId = Convert.ToInt64(pay.GetResponseData("vnp_TransactionNo")); //mã giao dịch tại hệ thống VNPAY
                string vnp_ResponseCode = pay.GetResponseData("vnp_ResponseCode"); //response code: 00 - thành công, khác 00 - xem thêm https://sandbox.vnpayment.vn/apis/docs/bang-ma-loi/
                string vnp_SecureHash = Request.QueryString["vnp_SecureHash"]; //hash của dữ liệu trả về

                bool checkSignature = pay.ValidateSignature(vnp_SecureHash, hashSecret); //check chữ ký đúng hay không?

                if (checkSignature)
                {
                    if (vnp_ResponseCode == "00")
                    {
                        var user = (UserLogin)Session[CommonConstants.USER_SESSION];
                        if (user != null)
                        {
                            var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
                            Session[cartKey] = null;
                        }
                        return Redirect("/hoan-thanh");
                    }
                    else
                    {
                        var order = _orderService.GetOrderById(orderId);
                        var orderDetail = _orderDetailService.GetOrderDetailByOrderId(order.Id);
                        foreach (var item in orderDetail)
                        {
                            _orderDetailService.Delete(item);
                        }
                        _orderService.Delete(order.Id);
                        //Thanh toán không thành công. Mã lỗi: vnp_ResponseCode
                        TempData["PaymentFailure"] = "Có lỗi xảy ra trong quá trình xử lý hóa đơn " + orderId + " | Mã giao dịch: " + vnpayTranId + " | Mã lỗi: " + vnp_ResponseCode;
                        return RedirectToAction("OrderFailure");
                    }
                }
                else
                {
                    TempData["PaymentFailure"] = "Có lỗi xảy ra trong quá trình xử lý";
                    return Redirect("/that-bai");
                }
            }

            return View();
        }
        #endregion

        public ActionResult OrderSuccess()
        {
            return View();
        }

        public ActionResult OrderFailure()
        {
            ViewBag.Message = TempData["PaymentFailure"];
            return View();
        }

        // Action để test và debug giỏ hàng
        public ActionResult TestCart()
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (user == null)
            {
                return Content("Chưa đăng nhập");
            }

            var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
            var cart = Session[cartKey];
            var list = new List<CartItem>();
            if (cart != null)
            {
                list = (List<CartItem>)cart;
            }

            var result = $"UserId: {user.UserId}<br/>";
            result += $"CartKey: {cartKey}<br/>";
            result += $"Cart exists: {cart != null}<br/>";
            result += $"Items count: {list?.Count ?? 0}<br/>";
            result += $"SubTotal: {SubTotal(user.UserId)}<br/>";
            result += $"Promotion: {Promotion(user.UserId)}<br/>";
            result += $"Total: {Total(user.UserId)}<br/><br/>";

            if (list != null && list.Count > 0)
            {
                result += "Cart Items:<br/>";
                foreach (var item in list)
                {
                    result += $"Product: {item.Product?.Name}, Price: {item.Product?.Price}, PromotionPrice: {item.Product?.PromotionPrice}, Quantity: {item.Quantity}<br/>";
                }
            }

            return Content(result, "text/html");
        }

        // Action để kiểm tra trạng thái giỏ hàng
        public JsonResult GetCartStatus()
        {
            var user = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (user == null)
            {
                return Json(new { status = false, message = "Chưa đăng nhập" }, JsonRequestBehavior.AllowGet);
            }

            var cartKey = CommonConstants.CART_SESSION + "_" + user.UserId;
            var cart = Session[cartKey];
            var list = new List<CartItem>();
            if (cart != null)
            {
                list = (List<CartItem>)cart;
            }

            var subtotal = SubTotal(user.UserId);
            var promotion = Promotion(user.UserId);
            var total = Total(user.UserId);

            // Debug: Log chi tiết
            System.Diagnostics.Debug.WriteLine($"GetCartStatus - UserId: {user.UserId}, CartCount: {list.Count}, SubTotal: {subtotal}, Promotion: {promotion}, Total: {total}");

            return Json(new { 
                status = true, 
                itemCount = list.Count,
                subtotal = subtotal,
                promotion = promotion,
                total = total,
                cartItems = list.Select(item => new {
                    productName = item.Product?.Name,
                    productPrice = item.Product?.Price,
                    productPromotionPrice = item.Product?.PromotionPrice,
                    productPromotion = item.Product?.Promotion,
                    quantity = item.Quantity
                }).ToList()
            }, JsonRequestBehavior.AllowGet);
        }

        [ChildActionOnly]
        public PartialViewResult CartModel()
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
            
            // Đảm bảo list không null và force clear nếu không có user
            if (list == null)
            {
                list = new List<CartItem>();
            }
            
            if (user == null)
            {
                list.Clear();
            }
            
            return PartialView(list);
        }

        private decimal SubTotal(long userId)
        {
            decimal subtotal = 0;
            var cartKey = CommonConstants.CART_SESSION + "_" + userId;
            List<CartItem> cart = Session[cartKey] as List<CartItem>;
            if (cart != null && cart.Count > 0)
            {
                // Tính tổng giá gốc của tất cả sản phẩm
                foreach (var item in cart)
                {
                    if (item.Product != null && item.Product.Price.HasValue)
                    {
                        subtotal += item.Quantity * item.Product.Price.Value;
                    }
                }
            }
            return subtotal;
        }

        private decimal Promotion(long userId)
        {
            decimal promotion = 0;
            var cartKey = CommonConstants.CART_SESSION + "_" + userId;
            List<CartItem> cart = Session[cartKey] as List<CartItem>;
            if (cart != null && cart.Count > 0)
            {
                foreach (var item in cart)
                {
                    if (item.Product != null && item.Product.Price.HasValue)
                    {
                        // Nếu có giá khuyến mãi, tính số tiền được giảm
                        if (item.Product.PromotionPrice.HasValue && item.Product.PromotionPrice.Value < item.Product.Price.Value)
                        {
                            promotion += item.Quantity * (item.Product.Price.Value - item.Product.PromotionPrice.Value);
                        }
                        // Nếu có phần trăm khuyến mãi, tính theo phần trăm
                        else if (item.Product.Promotion.HasValue && item.Product.Promotion.Value > 0)
                        {
                            promotion += item.Quantity * item.Product.Price.Value * item.Product.Promotion.Value / 100;
                        }
                    }
                }
            }
            return promotion;
        }

        private int TotalQuantity(long userId)
        {
            int total = 0;
            var cartKey = CommonConstants.CART_SESSION + "_" + userId;
            List<CartItem> cart = Session[cartKey] as List<CartItem>;
            if (cart != null)
            {
                total = cart.Sum(n => n.Quantity);
            }
            return total;
        }

        private decimal Total(long userId)
        {
            decimal total = 0;
            var cartKey = CommonConstants.CART_SESSION + "_" + userId;
            List<CartItem> cart = Session[cartKey] as List<CartItem>;
            if (cart != null)
            {
                foreach (var item in cart)
                {
                    decimal itemPrice = item.Product.Price.Value;

                    if (item.Product.PromotionPrice != null)
                    {
                        itemPrice = item.Product.PromotionPrice.Value;
                    }

                    total += item.Quantity * itemPrice;
                }
            }
            return total;
        }
    }
}