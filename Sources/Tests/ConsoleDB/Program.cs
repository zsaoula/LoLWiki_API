// See https://aka.ms/new-console-template for more information

using EntityFLib;

ChampionEntity darius = new ChampionEntity { Name = "Darius", Bio = "Super Fort" };
ChampionEntity crud = new ChampionEntity { Name = "Crud", Bio = "Stylé" };
ChampionEntity jean = new ChampionEntity { Name = "Jean", Bio = "Bof" };

SkinEntity skin1 = new SkinEntity { Name = "Garo", Description = "Stylé", Price = 10.2F, Champion = darius };

using (var context = new LoLContext())
{
    var skins = context.skins;
    var champions = context.champions;
    //Suppression des éléments de la table champions
    foreach(var champion in champions)
    {
        Console.WriteLine($"Suppression de {champion.Name}");
        champions.Remove(champion);
    }
    Console.WriteLine("Suppression terminée.");
    context.SaveChanges();

    foreach (var skin in skins)
    {
        Console.WriteLine($"Suppression de {skin.Name}");
        skins.Remove(skin);
    }
    Console.WriteLine("Suppression terminée.");
    context.SaveChanges();

    //Ajout d'éléments dans la table champions
    //context.AddRange(darius,crud,jean);
    
    champions.Add(crud);
    champions.Add(jean);
    context.SaveChanges();

    darius.Skins.Add(skin1);
    champions.Add(darius);
    context.SaveChanges();

    // Lit le premier champion de la base dont le nom commence est égal à "Jean"
    Console.WriteLine("Recherche de Jean :");
    var jeanChampion = champions
        .Where(j => j.Name.Equals("Jean"))
        .First();
    if (jeanChampion != null)
    {
        Console.WriteLine($"{jeanChampion.Name} (id={jeanChampion.Id}) {jeanChampion.Bio}");
        // Met à jour le nom de Jean en Chris
        Console.WriteLine("Mise à jour de Jean");
        jeanChampion.Name = "Chris";
        context.SaveChanges();
        Console.WriteLine($"Nouveau Jean : {jeanChampion.Name} (id={jeanChampion.Id}) {jeanChampion.Bio}");
    }
    else
    {
        Console.WriteLine("Il n'existe pas de champion nommé Jean}");
    }
    
    

    // récupère les champions qui ont u dans leur nom
    Console.WriteLine("Recherches des champions qui ont U dans leur nom : ");
    var championsU = champions
        .Where(c => c.Name.Contains("u"));

    foreach(var champU in championsU)
    {
        Console.WriteLine($"{champU.Name} (id={champU.Id}) {champU.Bio}");
    }

    champions.Remove(jean);
    champions.Remove(crud);
    champions.Remove(darius);


}

Console.WriteLine("Script finit.");
