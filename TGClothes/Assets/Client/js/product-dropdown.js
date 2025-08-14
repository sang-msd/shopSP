$(document).ready(function() {
    // Xử lý hover vào menu sản phẩm
    $('.main-menu a[href*="san-pham"], .main-menu a[href*="product"]').hover(
        function() {
            var $this = $(this);
            var $dropdown = $this.siblings('.product-dropdown');
            
            // Đóng tất cả dropdown khác
            $('.product-dropdown').removeClass('show');
            $('.main-menu a').removeClass('active');
            
            // Hiển thị dropdown hiện tại
            if ($dropdown.length === 0) {
                // Tạo dropdown nếu chưa có
                $dropdown = createProductDropdown();
                $this.after($dropdown);
            }
            
            $dropdown.addClass('show');
            $this.addClass('active');
            
            // Thêm class has-dropdown nếu chưa có
            if (!$this.hasClass('has-dropdown')) {
                $this.addClass('has-dropdown');
            }
        },
        function() {
            // Không đóng dropdown ngay khi rời chuột khỏi menu item
            // Để cho phép hover vào dropdown
        }
    );
    
    // Hover vào dropdown để giữ nó mở
    $(document).on('mouseenter', '.product-dropdown', function() {
        // Giữ dropdown mở khi hover vào nó
    }).on('mouseleave', '.product-dropdown', function() {
        // Đóng dropdown khi rời chuột khỏi dropdown
        $('.product-dropdown').removeClass('show');
        $('.main-menu a').removeClass('active');
    });
    
    // Đóng dropdown khi click bên ngoài
    $(document).click(function(e) {
        if (!$(e.target).closest('.main-menu li').length) {
            $('.product-dropdown').removeClass('show');
            $('.main-menu a').removeClass('active');
        }
    });
    
    // Hover effect cho dropdown items
    $(document).on('mouseenter', '.dropdown-item', function() {
        $(this).addClass('hover');
    }).on('mouseleave', '.dropdown-item', function() {
        $(this).removeClass('hover');
    });
    
    // Xử lý responsive
    function handleResponsiveDropdown() {
        if ($(window).width() <= 768) {
            $('.product-dropdown').addClass('mobile');
        } else {
            $('.product-dropdown').removeClass('mobile');
        }   
    }
    
    $(window).resize(handleResponsiveDropdown);
    handleResponsiveDropdown();
    
    // Tạo dropdown menu
    function createProductDropdown() {
        var dropdown = $('<div class="product-dropdown">' +
            '<div class="dropdown-column">' +
                '<a href="/san-pham/vest" class="dropdown-item">VEST</a>' +
                '<a href="/san-pham/quan-au" class="dropdown-item">QUẦN ÂU</a>' +
                '<a href="/san-pham/ao-so-mi" class="dropdown-item">ÁO SƠ MI</a>' +
            '</div>' +
            '<div class="dropdown-column">' +
                '<a href="/san-pham/polo" class="dropdown-item">POLO</a>' +
                '<a href="/san-pham/giay" class="dropdown-item">GIÀY</a>' +
                '<a href="/san-pham/ca-vat" class="dropdown-item">CÀ VẠT</a>' +
            '</div>' +
            '<div class="dropdown-column">' +
                '<a href="/san-pham/thac-lung" class="dropdown-item">THẮT LƯNG</a>' +
                '<a href="/san-pham/phu-kien" class="dropdown-item">PHỤ KIỆN</a>' +
                '<a href="/san-pham/quan-ngan" class="dropdown-item">QUẦN NGẮN</a>' +
            '</div>' +
        '</div>');
        
        return dropdown;
    }
    
    // Animation cho dropdown items
    function animateDropdownItems() {
        $('.dropdown-item').each(function(index) {
            $(this).css({
                'animation-delay': (index * 0.1) + 's'
            });
        });
    }
    
    // Gọi animation khi dropdown hiển thị
    $(document).on('show', '.product-dropdown', function() {
        animateDropdownItems();
    });
    
    // Xử lý ESC key để đóng dropdown
    $(document).keydown(function(e) {
        if (e.keyCode === 27) { // ESC key
            $('.product-dropdown').removeClass('show');
            $('.main-menu a').removeClass('active');
        }
    });
    
    // Smooth scroll cho dropdown items
    $('.dropdown-item').click(function(e) {
        e.preventDefault();
        var href = $(this).attr('href');
        
        // Thêm loading effect
        $(this).addClass('loading');
        
        setTimeout(function() {
            window.location.href = href;
        }, 300);
    });
    
    // Thêm loading state cho dropdown items
    $('.dropdown-item').on('click', function() {
        var $this = $(this);
        $this.addClass('loading');
        
        setTimeout(function() {
            $this.removeClass('loading');
        }, 1000);
    });
    
    // Hover effect cho main menu
    $('.main-menu a.has-dropdown').hover(
        function() {
            $(this).addClass('hover');
        },
        function() {
            $(this).removeClass('hover');
        }
    );
    
    // Touch support cho mobile
    if ('ontouchstart' in window) {
        $('.main-menu a.has-dropdown').on('touchstart', function(e) {
            e.preventDefault();
            $(this).click();
        });
    }
    
    // Thêm class cho menu items có dropdown
    $('.main-menu a[href*="san-pham"], .main-menu a[href*="product"]').addClass('has-dropdown');
    
    // Xử lý click vào dropdown items
    $(document).on('click', '.dropdown-item', function(e) {
        e.stopPropagation();
        
        var href = $(this).attr('href');
        var text = $(this).text();
        
        // Thêm hiệu ứng click
        $(this).addClass('clicked');
        
        setTimeout(function() {
            window.location.href = href;
        }, 200);
    });
    
    // Thêm hiệu ứng ripple cho dropdown items
    $(document).on('click', '.dropdown-item', function(e) {
        var $this = $(this);
        var $ripple = $('<span class="ripple"></span>');
        
        var rect = this.getBoundingClientRect();
        var size = Math.max(rect.width, rect.height);
        var x = e.clientX - rect.left - size / 2;
        var y = e.clientY - rect.top - size / 2;
        
        $ripple.css({
            width: size,
            height: size,
            left: x,
            top: y
        });
        
        $this.append($ripple);
        
        setTimeout(function() {
            $ripple.remove();
        }, 600);
    });
}); 