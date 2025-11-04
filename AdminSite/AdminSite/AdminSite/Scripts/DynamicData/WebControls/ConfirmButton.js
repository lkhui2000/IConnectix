$(document.body).ready(function(){  

  $("#{ClientID}").click(function(e){ 
	var cm = "{ConfirmMessage}";
	var title = "{Title}";
	with(document.iconnectix.Progress){
	  Message = "{WaitingMessage}";
	  Timeout = new Number("{WaitingTimeout}");
	  Disabled = ("{WaitingDisabled}"=="true");
	};
	if(cm!=""){
	  e.preventDefault();
	  document.iconnectix.Confirm.Show(cm, title, function(){
		{PostBackScript};
	  }, function(){});
	}

  });

});


