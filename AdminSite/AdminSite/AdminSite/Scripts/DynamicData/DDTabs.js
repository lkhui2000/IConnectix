(function ($, Modernizr, Sys) {
    var o = {

        activeTab: "",

        queryDefaultActive: ".dd-tabs .dd-tabHeaders a[data-toggle=tab]:first",

        querySpecificActive: ".dd-tabs .dd-tabHeaders a[href=#qqqqq]",

        queryImplementedTabClass: ".dd-tabs",

        implementedKey: "content-freetile-implemented",

        //activeTab : ".dd-tabs .dd-tabHeaders .active",

        install: function () {
            var me = this;

            $(document).ready(function () {
                
                me.init();


                if (Sys && Sys.Application)
                    Sys.Application.add_load(function () { me.check(); });

            });

            
        },

        implementCustoms: function(){
            var me = this;
            var news = $(me.queryImplementedTabClass + ' a[data-toggle="tab"]:not(.implementedTab)');

            news.on('shown.bs.tab', function (e) {
                //e.target // newly activated tab
                //e.relatedTarget // previous active tab
                me.activeTab = $.url(e.target).attr("anchor");
            });
            news.addClass("implementedTab");

        },

        init: function () {
            
            if (!this.isImplemented()) return;

            var me = this;
            me.implementCustoms();

            var anchor = $.url().attr("anchor");
            me.setActiveTab(anchor);
        },

        setActiveTab: function(name){
            
            if (name == null || name == "") {
                var defaultTab = $(this.queryDefaultActive);
                this.activeTab = defaultTab.attr("href").substr(1);
                defaultTab.tab("show");
                return;
            }
            
            var specific = $(this.querySpecificActive.replace("qqqqq", name));
            specific.tab("show");
        },

        gottabs: null,

        isImplemented: function () {
            var me = this;
            if (this.gottabs == null)
                this.gottabs = $(me.queryImplementedTabClass).length > 0;
            return this.gottabs;
        },

        check: function () {
           
            if (!this.isImplemented()) return;

            this.implementCustoms();

            this.setActiveTab(this.activeTab);
        }

    };

    o.install();
})(jQuery, Modernizr, Sys);