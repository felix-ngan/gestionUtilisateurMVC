using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagementApp.Controllers;
using UserManagementApp.Repositories;

namespace UserManagementApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var repository = new UserRepository();
            var controller = new UserController(repository);

            bool running = true;

            while (running)
            {
                Console.WriteLine("GESTION DES UTILISATEURS ");
                Console.WriteLine("1. Ajouter");
                Console.WriteLine("2. Lister");
                Console.WriteLine("3. Modifier");
                Console.WriteLine("4. Supprimer");
                Console.WriteLine("0. Quitter");
                Console.Write("Choix : ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Id: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("Nom: ");
                        string name = Console.ReadLine();

                        Console.Write("Email: ");
                        string email = Console.ReadLine();

                        controller.CreateUser(id, name, email);
                        break;

                    case "2":
                        var users = controller.GetUsers();
                        foreach (var user in users)
                            Console.WriteLine(user);
                        break;

                    case "3":
                        Console.Write("Id à modifier: ");
                        id = int.Parse(Console.ReadLine());

                        Console.Write("Nouveau nom: ");
                        name = Console.ReadLine();

                        Console.Write("Nouvel email: ");
                        email = Console.ReadLine();

                        Console.WriteLine(
                            controller.UpdateUser(id, name, email)
                            ? " Modifié"
                            : " Introuvable");
                        break;

                    case "4":
                        Console.Write("Id à supprimer: ");
                        id = int.Parse(Console.ReadLine());

                        Console.WriteLine(
                            controller.DeleteUser(id)
                            ? " Supprimé"
                            : " Introuvable");
                        break;

                    case "0":
                        running = false;
                        break;
                }
            }
        }
    }
}