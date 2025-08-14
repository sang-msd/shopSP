var common = {
    init: function () {
        common.registerEvent();
    },
    registerEvent: function () {
        $("#txtSearch").autocomplete({
            minLength: 1, // Thay đổi từ 0 thành 1
            source: function (request, response) {
                $.ajax({
                    url: "/Product/ListName",
                    dataType: "json",
                    data: {
                        term: request.term
                    },
                    success: function (res) {
                        if (res.status && res.data) {
                            response(res.data);
                        } else {
                            response([]);
                        }
                    },
                    error: function () {
                        response([]);
                    }
                });
            },
            focus: function (event, ui) {
                $("#txtSearch").val(ui.item.label);
                return false;
            },
            select: function (event, ui) {
                $("#txtSearch").val(ui.item.label);
                // Tự động submit form khi chọn từ gợi ý
                $(this).closest('form').submit();
                return false;
            }
        })
        .autocomplete("instance")._renderItem = function (ul, item) {
            $(ul).css({
                "max-height": "200px",
                "overflow": "auto"
            });
            return $("<li class='p-all-8'>")
                .append("<div class='stext-106'>" + item.label + "</div>")
                .appendTo(ul);
        };
    }
}
common.init();