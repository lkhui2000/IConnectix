(function ($, Modernizr, Sys) {
    var o = {

        key: "multiselectdropdown",

        implementedKey : "multiselectdropdownimplemented",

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

                var defaultOptions = {
                    disableIfEmpty: true,
                    maxHeight: 300,
                    //buttonWidth: '100%',

                    nonSelectedText:'Please Select',

                    //includeSelectAllOption: true,
                    //selectAllText: "Select All",
                    
                    nSelectedText: 'Selected',
                    allSelectedText:'All Selected'
                }

                var optionString = "({" + t.data(me.key) + "})";
                var options = {};
                try {
                    options = eval(optionString);
                    $.extend(options, defaultOptions);
                }
                catch (e) {
                }

                t.multiselect(options);

                t.data(me.implementedKey, true);
            });
        }
    }
    o.install();

})(jQuery, Modernizr, Sys);