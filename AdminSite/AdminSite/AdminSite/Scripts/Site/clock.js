
(function ($, moment) {
    $.fn.clock = function (format, locale, timezoneOffset, updateInterval) {

        
        var defaultOpt = {
            format: "YYYY-MM-DD hh:mm:ssA",
            timezoneOffset: 480,
            updateInterval: 1000,
            locale: 'en-US'
        };
        var opt = $.extend(defaultOpt, { format: format, timezoneOffset: timezoneOffset, updateInterval: updateInterval, locale:locale })

        var target = this;

        function updateClock() {
            moment.locale(opt.locale);
            var result = moment().utcOffset(opt.timezoneOffset);
            target.text(result.format(opt.format));
        }
        updateClock();

        setInterval(updateClock, opt.updateInterval);

    };
    
})(jQuery, moment)