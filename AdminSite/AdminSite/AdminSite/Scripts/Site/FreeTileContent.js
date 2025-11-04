(function ($, Modernizr, Sys) {
    var o = {

        key: "content-freetile",

        implementedKey: "content-freetile-implemented",


        install: function () {
            var me = this;
            $(document).ready(function () {
                me.implement();

                if (Sys && Sys.Application)
                    Sys.Application.add_load(function () { me.implement(); });
            });
        },

        implement: function () {
            var me = this;
            var query = "[data-" + me.key + "]"
            var targets = $(query);
            
            targets.each(function () {
                var t = $(this);
                t.freetile({
                    containerAnimate:false
                });
            });
        }

    };
    
    o.install();
})(jQuery, Modernizr, Sys);