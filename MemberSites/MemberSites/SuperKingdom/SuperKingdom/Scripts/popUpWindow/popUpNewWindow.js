function popUpNewWindow(defaultUrl, titlePopUp, heightPopUp, widthPopup) {
    //Pending for investigate izzit really needed or not
    //var pathname = window.location.pathname;
    //var pathInSplit = pathname.split("/");
    //var lastElement = pathInSplit.length - 1;
    //if (pathInSplit[lastElement] == "" && defaultUrl.indexOf("..") != -1) {
    //    defaultUrl = defaultUrl.split("..").join("");
    //}

    var intHeightLength;
    var intWidthLength;

    if (heightPopUp == null)
        intHeightLength = screen.availHeight / 2;
    else
        intHeightLength = heightPopUp;

    if (widthPopup == null)
        intWidthLength = screen.availWidth / 2;
    else
        intWidthLength = widthPopup;

    window.open(defaultUrl, titlePopUp, "height=" + intHeightLength + ", width=" + intWidthLength + ",resizable=yes,scrollbars=yes,toolbar=no,menubar=no,directories=no,location=no,status=yes,top=0");
}