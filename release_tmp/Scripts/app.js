function carregaComboComJson(json, idDoCombo)
{
    var obj = JSON.parse(json)
    var combousuario = document.getElementById(idDoCombo);
    $.each(obj, function (index, value)
    {
        var elem = document.createElement('option')
        elem.value = value.ID;
        elem.text = value.NOME;
        combousuario.add(elem, combousuario.options[index]);
        console.log(elem.text);
    });
}


function lerArquivoJson(file, callback) {
    var rawFile = new XMLHttpRequest();
    rawFile.overrideMimeType("application/json");
    rawFile.open("GET", file, true);
    rawFile.onreadystatechange = function() {
        if (rawFile.readyState === 4 && rawFile.status == "200") {
           console.log(rawFile.responseText);
		   callback(rawFile.responseText);
        }
    }
    rawFile.send(null);
}