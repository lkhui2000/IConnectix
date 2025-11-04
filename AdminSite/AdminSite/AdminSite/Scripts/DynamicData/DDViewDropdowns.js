
(function ($, Modernizr, dynamicdata) {
    'use strict';
    var className = ".dd-viewDropdowns";
    var quickView = ".quickview";

    dynamicdata.viewDropdowns = {
        install: function () {
            if (Modernizr.framing)
            {
                $(className).each(function () {
                    $(this).find(quickView).hide();
                });
            }
        }
    };


    $(document).ready(function () {

        dynamicdata.viewDropdowns.install();

        if (Sys.Application) {
            Sys.Application.add_load(function () { dynamicdata.viewDropdowns.install() });
        }
    });


})(jQuery, Modernizr, document.dynamicdata || (document.dynamicdata = {}));