using Humanizer;

namespace ZombieParty.Utility
{
    public class AppConstants
    {
        //Notification messages
        public const string Success = "Success";

        public const string Error = "Error";


        //Images
        public static string ImagePath = @"images/";
        public static string ImagePathZombies = ImagePath + @"zombies/"; //Le symbole + permet de concaténer, c'est-à-dire de coller deux chaînes de caractères ensemble.
        public static string ImagePathZombiesCtrl = @"images/zombies/"; // Utilisé dans les contrôleurs et Le @ devant une chaîne C# permet notamment d'écrire des chemins contenant des antislashs sans devoir les doubler.
        public static string ImageGeneric = @"GenericZombie.png"; //Si l'utilisateur crée un zombie sans sélectionner d'image, on veut quand même afficher quelque chose. On utilise donc GenericZombie.png comme image par défaut.

    }
    //.
}
