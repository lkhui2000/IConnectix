(function ($, Modernizr, Sys) {
    var o = {

        key: "datetimepicker",

        implementedKey: "datetimepicker-implemented",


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
                if (t.data(me.implementedKey)) return;

                var o = t.data("datetimepicker");
                
                if (o) {
                    o = eval("({" + o + "})");
                }

                t.datetimepicker(o || {});
                t.data(me.implementedKey, true);
            });
        }

    };
    
    o.install();
})(jQuery, Modernizr, Sys);