

document.iconnectix = document.iconnectix || {};

(function ($, Modernizr) {

    var o = {

        implementOverlay: function () {

            // Disable framed overlay click
            if (Modernizr.framing) {
                $('a[Target^="overlay"]').each(function () {
                    var t = $(this);
                    t.attr("Target", "");
                });
                return;
            }


            // implement overlay click
            $('a[Target^="overlay"]').each(function () {
                var t = $(this);
                var str = t.attr("Target").replace("overlay~", "");

                var target = eval("(" + str + ")");

                var defaults = {
                    "iframe": true
                  , "previous": "<span class='fa fa-chevron-left'></span>"
                  , "next": "<span class='fa fa-chevron-right'></span>"
                  , "close": "<span class='fa fa-close'></span>"
                  , "width": "90%"
                  , "height": "50%"
                  , "initialWidth": "100"
                  , "initialHeight": "100"
                  , "current": "{current} - {total}"
                  , "reposition":true
                  , "fixed": (Modernizr.ios && Modernizr.ios == null)
                    //, "fixed": false
                    /*
                  , "title": function () {
                      return "<span id='miao'></span>";
                      //return document.getElementsByClassName("cboxIframe").contentDocument.title;
                  }*/
                  , "scrolling": true
                  , "onOpen": function () {
                      $('html, body').css('overflow', 'hidden');
                  }
                    //, "onClosed": false
                };

                var param = jQuery.extend(defaults, target);

                var f = param.onClosed;
                param.onClosed = function () {
                    $('html, body').css('overflow', 'visible');
                    if (f) f();
                }

                param.width = "100%";
                param.height = "85%";
                //param.rel = false;

                t.colorbox(param);

                t.attr("Target", "");

            });

        },

        close: function () {
            
            if (Modernizr.framing)
                parent.document.iconnectix.Overlay.close();
                //parent.$.fn.colorbox.close();
            else
                $.fn.colorbox.close();
        },

        resizeInstance: null,

        install: function () {
            var me = this;
            $(document).ready(function () {

                if (Modernizr.framing) {
                    parent.document.iconnectix.Overlay.setTitle(document.title);
                }

                me.implementOverlay();

                if (Sys.Application) {
                    Sys.Application.add_load(function () {
                        me.implementOverlay();
                    });
                }
                    

                $(window).resize(function () {
                    
                    if (this.resizeInstance)clearTimeout(this.resizeInstance);
                    me.resizeInstance = setTimeout(function () { $.fn.colorbox.resize({width:"100%", height:"85%"}); }, 500);

                });

            });
        },
        
        setTitle: function (title) {
            $("#cboxTitle").text(title);
        }
    };



    document.iconnectix.Overlay = o;

    if (typeof define === "function" && define.amd) {
        define([], function () {
            return o;
        });
    }

    o.install();

})(jQuery, Modernizr);









//







