

(function () {

    $(document).ready(function () {

        if (Modernizr.framing) {
            $(".dd-header").remove();
            

            var content = $(".dd-content");
            content.css({ marginTop: '0px' });

            content.addClass("remove-sideMenu-space");
            $(".dd-menu").remove();

            $("body").css({ paddingTop: '0px', marginTop: '0' });

            //remove-sideMenu-space
        }
    });

})();


