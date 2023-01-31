// See https://aka.ms/new-console-template for more information

using EntityFLib;

ChampionEntity darius = new ChampionEntity { Name = "Darius", Bio = "Super Fort" };
ChampionEntity crud = new ChampionEntity { Name = "Crud", Bio = "Stylé" };
ChampionEntity jean = new ChampionEntity { Name = "Jean", Bio = "Bof" };

using (var context = new LoLContext())
{
    var champions = context.champions;
    //Suppression des éléments de la table champions
    foreach(var champion in champions)
    {
        Console.WriteLine($"Suppression de {champion.Name}");
        context.Remove(champion);
    }
    Console.WriteLine("Suppression terminée.");
    context.SaveChanges();

    //Ajout d'éléments dans la table champions
    //context.AddRange(darius,crud,jean);
    context.Add(darius);
    context.Add(crud);
    context.Add(jean);
    context.SaveChanges();

    // Lit le premier champion de la base dont le nom commence est égal à "Jean"
    Console.WriteLine("Recherche de Jean :");
    var jeanChampion = context.champions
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
    var championsU = context.champions
        .Where(c => c.Name.Contains("u"));

    foreach(var champU in championsU)
    {
        Console.WriteLine($"{champU.Name} (id={champU.Id}) {champU.Bio}");
    }
    
}

Console.WriteLine("Script finit.");
