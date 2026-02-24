using gestion_utilisateurs.Controller;
using gestion_utilisateurs.Model;

namespace gestion_utilisateurs
{
    public class Program
    {
        public static void Main(string[] args)
        {
            HashSet<User> users = new HashSet<User>()
            {
                new User(12, "PXBX", "PHBW", "pantewills1@gmail.com", "God123", new DateTime(2022, 12, 11), new DateTime(2025, 02, 23), null)
            };
            UserController userController = new UserController(users);

            Console.WriteLine("Bienvenue dans notre prototype de gestion des utilisateurs \n");

            var want_next = true;

            while (want_next)
            {
                AfficherMenu();
                Console.WriteLine("\nEntrez l'action à effectuer: ");
                var choix = Convert.ToInt32(Console.ReadLine());

                switch (choix)
                {
                    case 1:
                        try
                        {
                            Console.WriteLine(" \n Création du nouvel utilisateur \n");
                            long id;
                            string name, surname, email, mdp;

                            do
                            {
                                Console.WriteLine("ID de l'utilisateur: ");
                                id = Convert.ToInt64(Console.ReadLine());
                            } while (id == 0);

                            do
                            {
                                Console.WriteLine("Nom du user: ");
                                name = Console.ReadLine();
                            } while (string.IsNullOrEmpty(name));

                            do
                            {
                                Console.WriteLine("Prénom du user: ");
                                surname = Console.ReadLine();
                            } while (string.IsNullOrEmpty(surname));

                            do
                            {
                                Console.WriteLine("Email du user: ");
                                email = Console.ReadLine();
                            } while (string.IsNullOrEmpty(email));

                            do
                            {
                                Console.WriteLine("Mot de passe du user: ");
                                mdp = Console.ReadLine();
                            } while (string.IsNullOrEmpty(mdp));

                            userController.CreateUser(id, name, surname, email, mdp);
                            Console.WriteLine("Utilisateur créé avec succès !");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case 2:
                        try
                        {
                            Console.WriteLine("\n Suppression d'un utilisateur \n");
                            ListeDesUsers(userController);
                            long Id;
                            do
                            {
                                Console.WriteLine("Entrez l'ID du user à supprimer");
                                Id = Convert.ToInt64(Console.ReadLine());
                            } while (Id == 0);

                            Console.WriteLine("Voulez-vous vraiment supprimer le user de ID " + Id + " ? [Y/N] (N)");
                            var choiceToDelete = Console.ReadLine();
                            if (choiceToDelete?.ToUpper() == "Y")
                            {
                                userController.DeleteUser(Id);
                                Console.WriteLine("Utilisateur supprimé avec succès !");
                            }
                            else
                            {
                                Console.WriteLine("Suppression annulée.");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case 3:
                        try
                        {
                            Console.WriteLine("\nRecherche d'un utilisateur par son ID \n");
                            long ID;
                            do
                            {
                                Console.WriteLine("Entrez l'ID du user que vous recherchez: ");
                                ID = Convert.ToInt64(Console.ReadLine());
                            } while (ID == 0);

                            User? userGetted = userController.GetUserById(ID);

                            if (userGetted != null)
                            {
                                Console.WriteLine($"\n Utilisateur {userGetted.Id}: {userGetted.Name} {userGetted.Surname}, email {userGetted.Email}, enregistré le {userGetted.Created.Date} à {userGetted.Created.TimeOfDay}. ");
                            }
                            else
                            {
                                Console.WriteLine("Aucun utilisateur trouvé avec l'ID " + ID);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case 4:
                        try
                        {
                            Console.WriteLine("\n Recherche d'un utilisateur par son email \n");
                            string email;
                            do
                            {
                                Console.WriteLine("Entrez l'email du user que vous recherchez: ");
                                email = Console.ReadLine();
                            } while (string.IsNullOrEmpty(email));

                            User? userGetted = userController.GetUserByEmail(email);

                            if (userGetted != null)
                            {
                                Console.WriteLine($"\n Utilisateur {userGetted.Id}: {userGetted.Name} {userGetted.Surname}, email {userGetted.Email}, enregistré le {userGetted.Created.Date} à {userGetted.Created.TimeOfDay}. ");
                            }
                            else
                            {
                                Console.WriteLine("Aucun utilisateur trouvé avec l'email " + email);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case 5:
                        try
                        {
                            Console.WriteLine("Voir tous les utilisateurs");
                            ListeDesUsers(userController);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case 6:
                        try
                        {
                            Console.WriteLine("\n Modifier un utilisateur \n");
                            ListeDesUsers(userController);
                            long id;
                            do
                            {
                                Console.WriteLine("\n Entrez l'ID du user à modifier");
                                id = Convert.ToInt64(Console.ReadLine());
                            } while (id == 0);

                            User? userRecup = userController.GetUserById(id);

                            if (userRecup != null)
                            {
                                Console.Write($"Nom du user: {userRecup.Name}. Entrez un nouveau nom ou appuyez sur Entrer pour confirmer: ");
                                string nomEntree = Console.ReadLine();
                                Console.Write($"Prénom du user: {userRecup.Surname}. Entrez un nouveau prénom ou appuyez sur Entrer pour confirmer: ");
                                string prenomEntree = Console.ReadLine();
                                Console.Write($"Email du user: {userRecup.Email}. Entrez un nouvel email ou appuyez sur Entrer pour confirmer: ");
                                string emailEntree = Console.ReadLine();
                                Console.Write($"Mot de passe du user: {userRecup.Password}. Entrez un nouveau mot de passe ou appuyez sur Entrer pour confirmer: ");
                                string mdpEntree = Console.ReadLine();

                                if (!string.IsNullOrEmpty(nomEntree)) userRecup.Name = nomEntree;
                                if (!string.IsNullOrEmpty(prenomEntree)) userRecup.Surname = prenomEntree;
                                if (!string.IsNullOrEmpty(emailEntree)) userRecup.Email = emailEntree;
                                if (!string.IsNullOrEmpty(mdpEntree)) userRecup.Password = mdpEntree;

                                userController.UpdateUser(userRecup);
                                Console.WriteLine("Utilisateur modifié avec succès !");
                            }
                            else
                            {
                                Console.WriteLine("User inexistant avec l'ID saisi");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case 7:
                        Console.WriteLine("Good bye!");
                        want_next = false;
                        break;

                    default:
                        Console.WriteLine("Action inconnue");
                        break;
                }
            }
        }

        static void AfficherMenu()
        {
            Console.WriteLine("\n--- Menu ---");
            Console.WriteLine("1. Créer un nouvel utilisateur");
            Console.WriteLine("2. Supprimer un utilisateur");
            Console.WriteLine("3. Rechercher un utilisateur par son ID");
            Console.WriteLine("4. Rechercher un utilisateur par son email");
            Console.WriteLine("5. Voir tous les utilisateurs");
            Console.WriteLine("6. Modifier un utilisateur");
            Console.WriteLine("7. Quitter");
        }

        static void ListeDesUsers(UserController userController)
        {
            HashSet<User> users = userController.GetUsers();

            foreach (User user in users)
            {
                Console.WriteLine($"\n Utilisateur {user.Id}: {user.Name} {user.Surname}, email {user.Email}, enregistré le {user.Created.Date} à {user.Created.TimeOfDay}. ");
            }
        }
    }
}
