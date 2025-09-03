Enemy goomba = new();
goomba.Name = "Goomba";

Enemy orc = new();
orc.Name = "Orc";

Enemy orc2 = orc;
orc2.Name = "Orsch";

Console.WriteLine(orc.Name);

Console.ReadLine();