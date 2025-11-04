
/// <reference path="~/Scripts/jquery.colorbox-min.js" />
/// <reference path="~/Scripts/jquery.colorbox.js" />
/// <reference path="~/Scripts/jquery.blockUI.js" />


document.iconnectix = document.iconnectix || {};

(function ($, Modernizr) {
    
    var q = {
        BlockQ: {

            Current: null,
            In: function (opt) {
                var callback = arguments.length > 1 ? arguments[1] : null;

                if (Modernizr.framing) {
                    parent.document.iconnectix.BlockQ.In(opt, callback);
                    return;
                }

                var item = { Opt: opt, Next: null, Last: function () { return this.Next == null ? this : this.Next.Last(); }, Callback: callback };
                if (this.Current)
                    this.Current.Last().Next = item;
                else {
                    this.Current = item;
                    this.Prompt(this.Current.Opt);
                }
            },
            Out: function () {

                if (Modernizr.framing) {
                    parent.document.iconnectix.BlockQ.Out();
                    return;
                }

                if (this.Current) {

                    this.Close();

                    if (this.Current.Callback)
                        setTimeout(this.Current.Callback, 0);

                    if (this.Current.Next) {
                        this.Current = this.Current.Next;
                        this.Prompt(this.Current.Opt);
                    } else {
                        this.Current = null;
                    }
                }
            },
            Prompt: function (opt) {
                var defaults = { timeout: 4460 * 1000, baseZ: 10000 };

                var o = $.extend(defaults, opt);
                if (Modernizr.framing)
                    parent.$.blockUI(o);
                else
                    $.blockUI(o);
            },
            Close: function () {
                if (Modernizr.framing)
                    parent.$.unblockUI();
                else
                    $.unblockUI();
            },
            BlockUIOptions: {
                width: "100%", border: '0px solid white', top: '35%', left: "0%", cursor: null, 
            }

        }

        

        , Progress: {
            Instance: null,
            Fired: false,
            Show: function () {
                var msg = arguments.length > 0 ? arguments[0] : this.Message;
                var timeout = arguments.length > 1 ? arguments[1] : this.Timeout;
                var callback = arguments.length > 2 ? arguments[2] : this.Callback;
                this.Instance = setTimeout(function () {
                    var m = $("<div class='blockQ'>\
                                    <div class='bq-progress'><span>&nbsp;</span> " + msg + "</div>\
                               </div>");
                    var o = { message: m, css: { border: '0px solid white', width: "30%", left: "35%" }, centerY: true, centerX: true, /*timeout: 10 * 1000*/ };
                    document.iconnectix.BlockQ.In(o, callback);
                    document.iconnectix.Progress.Fired = true;
                }, timeout);
            },
            Hide: function () {

                if (this.Instance) {
                    clearTimeout(this.Instance);
                    if (document.iconnectix.Progress.Fired) {
                        document.iconnectix.BlockQ.Out();
                        document.iconnectix.Progress.Fired = false;
                    }
                    this.Instance = null;
                }
            },
            Reset: function () {
                this.Message = "Processing...";
                this.Disabled = true;
                this.Timeout = 1 * 1000;
                this.Callback = null;
            },
            Message: "Processing...",
            Disabled: true,
            Timeout: 1 * 1000,
            Callback: null
        }

        , Confirm: {
            Caller: new Array(),

            Show: function (msg, title, trueCallback, falseCallback) {
                var c = { TrueCallBack: trueCallback, FalseCallback: falseCallback };
                var id = 0;
                if (!Modernizr.framing) {
                    this.Caller.push(c);
                    id = this.Caller.length - 1;
                }
                else {
                    parent.document.iconnectix.Confirm.Caller.push(c);
                    id = parent.document.iconnectix.Confirm.Caller.length - 1;
                }

                var m = $(
                  "<div class='blockQ'>\
                     <div class='bq-banner'><div>" + title + "</div></div>\
                     <div class='bq-body'>" + msg + "</div>\
                     <div class='bq-action'>\
                         <input type='button' class='btn btn-primary' value='OK' onclick='document.iconnectix.Confirm.GetCaller(" + id + ").TrueCallBack();document.iconnectix.BlockQ.Out();'/>\
                         <input type='button' class='btn' value='Cancel' onclick='document.iconnectix.Confirm.GetCaller(" + id + ").FalseCallback();document.iconnectix.BlockQ.Out();'/>\
                     </div>\
                   </div>");
                document.iconnectix.BlockQ.In({ message: m, css: document.iconnectix.BlockQ.BlockUIOptions, centerY: true, centerX: true });
            },

            GetCaller: function (id) {
                return ((!Modernizr.framing) ? this.Caller : parent.document.iconnectix.Confirm.Caller)[id];
            }

        }
        , Alert: {
            Show: function (msg, title) {
                var callback = arguments.length > 2 ? arguments[2] : null;
                var m = $("<div class='blockQ'>\
                    <div class='bq-banner'><div>" + title + "</div></div>\
                    <div class='bq-body'>" + msg + "</div>\
                    <div class='bq-action'><input type='button' class='btn btn-warning' value='OK' onclick='document.iconnectix.BlockQ.Out();'/></div>\
                    </div>  ");

                document.iconnectix.BlockQ.In({ message: m, css: document.iconnectix.BlockQ.BlockUIOptions, centerY: true, centerX: true }, callback);
            }
        }
        , Success: {
            Show: function (msg, title) {
                var callback = arguments.length > 2 ? arguments[2] : null;
                var m = $(
                  "<div class='blockQ'>\
                     <div class='bq-banner'><div>" + title + "</div></div>\
                     <div class='bq-body'>" + msg + "</div>\
                     <div class='bq-action'><input type='button' class='btn btn-primary' value='OK' onclick='document.iconnectix.BlockQ.Out();'/></div>\
                   </div>");
                document.iconnectix.BlockQ.In({ message: m, css: document.iconnectix.BlockQ.BlockUIOptions, centerY: true, centerX: true }, callback);
            }
        }
        , Error: {
            Show: function (msg, title) {
                var callback = arguments.length > 2 ? arguments[2] : null;
                var m = $(
                 "<div class='blockQ bq-error'>\
                     <div class='bq-banner'><div>" + title + "</div></div>\
                     <div class='bq-body'>" + msg + "</div>\
                     <div class='bq-action'><input type='button' class='btn btn-danger' value='OK' onclick='document.iconnectix.BlockQ.Out();'/></div>\
                  </div>");
                document.iconnectix.BlockQ.In({ message: m, css: document.iconnectix.BlockQ.BlockUIOptions, centerY: true, centerX: true }, callback);
            }
        }
        , Fail: {
            Show: function (msg, title) {
                var callback = arguments.length > 2 ? arguments[2] : null;
                var m = $(
                   "<div class='blockQ bq-error'>\
                     <div class='bq-banner'><div>" + title + "</div></div>\
                     <div class='bq-body'>" + msg + "</div>\
                     <div class='bq-action'><input type='button' class='btn btn-danger' value='OK' onclick='document.iconnectix.BlockQ.Out();'/></div>\
                   </div>");
                document.iconnectix.BlockQ.In({ message: m, css: document.iconnectix.BlockQ.BlockUIOptions, centerY: true, centerX: true }, callback);
            }
        }
        , install: function () {

            $(document).ready(function () {

                if (!Sys || !Sys.WebForms || !Sys.WebForms.PageRequestManager) return;

                Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(function () {
                    if (!document.iconnectix.Progress.Disabled) {
                        document.iconnectix.Progress.Show();
                        document.iconnectix.Progress.Reset();
                    }
                });

                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
                    document.iconnectix.Progress.Hide();
                });

            });
        }
    };

    for (var p in q) {
        if(p!='install' && p!='blockOption')
            document.iconnectix[p] = q[p];
    }
    
    if (typeof define === "function" && define.amd) {
        define([], function () {
            return q;
        });
    }
    
    q.install();

})(jQuery, Modernizr);

