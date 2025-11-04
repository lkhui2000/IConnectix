



(function ($, dynamicdata) {
    var key = "filtersToggle";
    
    dynamicdata.filters = {
        itemClass: ".dd-filters",
        install: function () {
            
            var params = { width: 1680, height: 1050 };

            var filters = $(this.itemClass);
            
            if (filters.length == 0) return;

            var query = $.url().attr("query");
            
            filters.each(function () {
                var me = $(this);
                
                var implementedKey = "implementedFiltersToggle";
                var implemented = me.data(implementedKey);
                if (implemented) return;
                
                me.on('shown.bs.collapse', function () {
                    $.cookie(key, true, { expires: 1, path: document.location.pathname });
                });
                me.on('hidden.bs.collapse', function () {
                    $.cookie(key, false, { expires: 1, path: document.location.pathname });
                });
                
                me.data(implementedKey, true);
                if (query != "" || $.cookie(key) == 'true') {
                    me.addClass('in');
                }
                
            });
            
        },
        show: function () {
            var filters = $(this.itemClass);
            filters.collapse('show');
        },
        hide: function () {
            var filters = $(this.itemClass);
            filters.collapse('hide');
        }
        
    };
    
    $(document).ready(function () {
        
        dynamicdata.filters.install();
        
        if (Sys.Application) {
            Sys.Application.add_load(function () { dynamicdata.filters.install() });
        }
    });

    
    if ( typeof define === "function" && define.amd ) {
        define( "ddfilters", [], function() {
            return dynamicdata.filters;
        });
    }
    
    

})(jQuery, document.dynamicdata || (document.dynamicdata = {}));