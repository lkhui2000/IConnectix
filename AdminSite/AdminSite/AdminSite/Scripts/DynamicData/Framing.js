


document.iconnectix = document.iconnectix || {};

(function ($, m) {
    
    var framedactions  = {
        remove: function (target) {
            target.remove();
        },
        show: function (target) {
            target.show();
        },
        hide: function (target) {
            target.hide();
        }
    };

    var opositeActions = {
        remove: function (target) {
            
        },
        show: function(target){
            target.hide();
        },
        hide: function (target) {
            target.show();
        }
    }


    $(document).ready(function () {
        
        var frameds = $("[data-pageframed]");
        frameds.each(function () {
            var target = $(this);
            var action = target.data("pageframed");
            var f = framedactions[action];
            var o = opositeActions[action];
            
            if (f && m.framing) {
                f(target);
                return;
            }

            if (o && !m.framing){
                o(target);
            }

        });
    });

    
})(jQuery, Modernizr);