var cart = {
    init: function () {
        cart.regEvents();
    },
    regEvents: function () {
        $('#btnContinue').off('click').on('click', function () {
            window.location.href = "/san-pham";
        });

        $('#btnPayment').off('click').on('click', function () {
            window.location.href = "/thanh-toan";
        });

        $('#btnDeleteAll').off('click').on('click', function () {
            if (confirm("Bạn có chắc chắn muốn xóa toàn bộ sản phẩm?")) {
                $.ajax({
                    url: 'Cart/DeleteAll',
                    dataType: 'json',
                    type: 'POST',
                    success: function (res) {
                        if (res.status == true) {
                            window.location.href = "/gio-hang"
                        }
                    }
                });
            }
        });

        $('.btn-delete').off('click').on('click', function (e) {
            e.preventDefault();

            if (confirm("Bạn có chắc chắn muốn xóa sản phẩm này?")) {
                $.ajax({
                    url: 'Cart/Delete',
                    data: { productId: $(this).data('product-id'), sizeId: $(this).data('size-id') },
                    dataType: 'json',
                    type: 'POST',
                    success: function (res) {
                        if (res.status == true) {
                            window.location.href = "/gio-hang"
                        }
                    }
                });
            }
        });

        // Tự động cập nhật tổng tiền khi thay đổi số lượng
        $('.txtQuantity').off('change').on('change', function () {
            cart.updateCartItem($(this));
        });

        // Xử lý nút tăng/giảm số lượng
        $('.btn-num-product-up').off('click').on('click', function () {
            var input = $(this).siblings('.txtQuantity');
            var currentVal = parseInt(input.val());
            input.val(currentVal + 1);
            cart.updateCartItem(input);
        });

        $('.btn-num-product-down').off('click').on('click', function () {
            var input = $(this).siblings('.txtQuantity');
            var currentVal = parseInt(input.val());
            if (currentVal > 1) {
                input.val(currentVal - 1);
                cart.updateCartItem(input);
            }
        });
    },

    updateCartItem: function (input) {
        var productId = input.data('product-id');
        var sizeId = input.data('size-id');
        var quantity = input.val();
        var row = input.closest('tr');

        // Cập nhật tổng tiền cho sản phẩm này
        var promotionPriceElement = row.find('.column-3 .stext-105.cl3.text-danger');
        var price = 0;
        if (promotionPriceElement.length > 0) {
            price = parseInt(promotionPriceElement.text().replace(/[^\d]/g, ''));
        } else {
            price = parseInt(row.find('.column-3 .stext-105.cl3').first().text().replace(/[^\d]/g, ''));
        }
        
        var totalPrice = price * quantity;
        row.find('.column-5 .stext-105.cl3').text(totalPrice.toLocaleString('vi-VN'));

        // Cập nhật giỏ hàng trên server
        var cartList = [];
        $('.txtQuantity').each(function () {
            cartList.push({
                Quantity: $(this).val(),
                Product: {
                    Id: $(this).data('product-id')
                },
                Size: {
                    Id: $(this).data('size-id')
                }
            });
        });

        $.ajax({
            url: 'Cart/Update',
            data: { cartModel: JSON.stringify(cartList) },
            dataType: 'json',
            type: 'POST',
            success: function (res) {
                if (res.status == true) {
                    // Cập nhật tổng tiền giỏ hàng
                    cart.updateCartTotal();
                } else {
                    // Nếu có lỗi, reload trang
                    window.location.reload();
                }
            },
            error: function () {
                window.location.reload();
            }
        });
    },

    updateCartTotal: function () {
        // Tính tổng tiền gốc từ tất cả sản phẩm (giá gốc)
        var originalSubtotal = 0;
        var promotionSubtotal = 0;
        
        $('.txtQuantity').each(function () {
            var row = $(this).closest('tr');
            var quantity = parseInt($(this).val());
            
            // Lấy giá gốc (có thể bị gạch ngang)
            var originalPriceElement = row.find('.column-3 .stext-105.cl3.text-decoration-line-through');
            var originalPrice = 0;
            if (originalPriceElement.length > 0) {
                originalPrice = parseInt(originalPriceElement.text().replace(/[^\d]/g, ''));
            } else {
                originalPrice = parseInt(row.find('.column-3 .stext-105.cl3').first().text().replace(/[^\d]/g, ''));
            }
            
            // Lấy giá khuyến mãi (nếu có)
            var promotionPriceElement = row.find('.column-3 .stext-105.cl3.text-danger');
            var promotionPrice = 0;
            if (promotionPriceElement.length > 0) {
                promotionPrice = parseInt(promotionPriceElement.text().replace(/[^\d]/g, ''));
            } else {
                promotionPrice = originalPrice;
            }
            
            originalSubtotal += originalPrice * quantity;
            promotionSubtotal += promotionPrice * quantity;
        });

        // Tính giảm giá
        var promotion = originalSubtotal - promotionSubtotal;
        
        // Cập nhật giá trị đơn hàng (giá gốc)
        $('.bor10 .flex-w.flex-t.bor12.p-b-13 .size-208 .mtext-110.cl2').text(originalSubtotal.toLocaleString('vi-VN'));
        
        // Cập nhật giảm giá
        $('.bor10 .flex-w.flex-t.bor12.p-t-15.p-b-30 .size-208 .mtext-110.cl2.text-danger').text('-' + promotion.toLocaleString('vi-VN'));
        
        // Cập nhật phí giao hàng
        var shippingFee = promotionSubtotal > 1000000 ? 0 : 21000;
        var shippingElement = $('.bor10 .flex-w.flex-t.bor12.p-t-15.p-b-30').find('.size-208').eq(1).find('.mtext-110.cl2.text-danger, .stext-112.cl2');
        if (shippingFee > 0) {
            shippingElement.removeClass('stext-112 cl2').addClass('mtext-110 cl2 text-danger').text(shippingFee.toLocaleString('vi-VN'));
        } else {
            shippingElement.removeClass('mtext-110 cl2 text-danger').addClass('stext-112 cl2').text('Miễn phí');
        }
        
        // Cập nhật tổng cuối (sau khi trừ giảm giá)
        var finalTotal = promotionSubtotal;
        if (promotionSubtotal <= 1000000) {
            finalTotal += 21000; // Phí ship
        }
        
        $('.bor10 .flex-w.flex-t.p-t-27.p-b-33 .size-208 .mtext-110.cl2').text(finalTotal.toLocaleString('vi-VN'));
    }
}
cart.init();