
document.iconnectix = document.iconnectix || {};

requirejs.config({
    paths: {
        //'text': '../Scripts/text',
        //'plugins': '../Scripts/durandal/plugins',
        //'transitions': '../Scripts/durandal/transitions',
        //'app': 'app'
    },
    urlArgs: "v=1.0.0"
});


define(['environment', 'overlay', 'blockQ'], function (e, o, b) {
    
    $(document).ready(function () {
        o.install();
        b.install();
    });

});



