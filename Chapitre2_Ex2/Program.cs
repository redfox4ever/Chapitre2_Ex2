using Chapitre2_Ex2;

//Exemple Cadre
Cadre employee1 = new Cadre(10, "ahmed", "jdid", new DateOnly(1938, 6, 20), 1);
Console.WriteLine(employee1);

Cadre employee2 = new Cadre(20, "hedi", "mezni", new DateOnly(1948, 7, 20), 2);
Console.WriteLine(employee2);


//Exemple Patron 
Patron manager = new Patron(30, "adem", "chfih", new DateOnly(1946, 3, 25), 3000, 75);
Console.WriteLine(manager);
