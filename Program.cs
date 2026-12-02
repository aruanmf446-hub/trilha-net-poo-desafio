using DesafioPOO.Models;

Smartphone nokia = new Nokia("0001", "Nokia", "000000000000001", 64);
Smartphone iphone = new Iphone("0002", "iPhone", "000000000000002", 128);

nokia.Ligar();
nokia.InstalarAplicativo("Agenda");

iphone.ReceberLigacao();
iphone.InstalarAplicativo("Agenda");
