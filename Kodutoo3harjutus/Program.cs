Raamat raamat = new Raamat();

raamat.Pealkiri = "Kevade";
raamat.Autor = "Oskar Luts";
raamat.LehekülgedeArv = 200;

Console.WriteLine("Pealkiri: " + raamat.Pealkiri);
Console.WriteLine("Autor: " + raamat.Autor);
Console.WriteLine("Lehekülgede arv: " + raamat.LehekülgedeArv);

//

Console.WriteLine("\nÜlesanne 2 - PangaKonto");

PangaKonto konto = new PangaKonto();

konto.Deposit(1500);
Console.WriteLine("Kontojääk: " + konto.Balance);

konto.Withdraw(500);
Console.WriteLine("Kontojääk: " + konto.Balance);

konto.Withdraw(1200);
konto.Withdraw(1000);
konto.Withdraw(100);

Console.WriteLine("Lõplik kontojääk: " + konto.Balance);

//

Console.WriteLine("\nÜlesanne 3 - Temperatuur");

Temperatuur temp = new Temperatuur();

temp.Celsius = 25;

Console.WriteLine("Celsius: " + temp.Celsius);
Console.WriteLine("Fahrenheit: " + temp.Fahrenheit);

temp.Celsius = -300;

Console.WriteLine("Celsius: " + temp.Celsius);

//

Console.WriteLine("\nÜlesanne 4 - Kalkulaator");

Kalkulaator kalk = new Kalkulaator();

Console.WriteLine("Kahe arvu korrutis: " + kalk.Korruta(4, 5));

Console.WriteLine("Kolme arvu korrutis: " + kalk.Korruta(4, 5, 2));

//

Console.WriteLine("\nÜlesanne 5 - Taimer");

Taimer taimer = new Taimer();

taimer.AegTais += () =>
{
    Console.WriteLine("Aeg täis!");
};

Console.WriteLine("Taimer alustas!");

taimer.Alusta(3);