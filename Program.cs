namespace VideoGamesCollection;
/*
    CONSIGNES
    Créer deux tableaux :
        1. gameTitles
        2. minutesPlayed
        
        Le premier tableau stocke 5 noms de jeux vidéos
        Le deuxième tableau stocke un nombre entier de minutes passées pour chaque jeu
        
    Grâce au principe des tableaux parallèles, afficher chaque jeu avec sa durée passée dessus
*/
class Program
{
    static void Main(string[] args)
    {
        string[] jeuxVideos = { "Uncharted 4", "Cuphead", "Fortnite", "GTA 6", "Wii Sport Resort" };
        int[] heuresPassées = { 80, 8, 600, 20, 1000 };

        for (int i = 0; i < jeuxVideos.Length; i++)
        {
            Console.WriteLine(jeuxVideos[i] + " - " + heuresPassées[i].ToString() + " heures."); 
        }
    }
}