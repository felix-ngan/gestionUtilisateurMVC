using System.Collections.Generic;
using UserManagementApp.Models;
using UserManagementApp.Repositories;

namespace UserManagementApp.Controllers
{
   
    // Contrôleur responsable des opérations CRUD sur les utilisateurs.
    
    public class UserController
    {
        private readonly UserRepository _repository;

        public UserController(UserRepository repository)
        {
            _repository = repository;
        }

        
        // Crée un nouvel utilisateur.
        
        public void CreateUser(int id, string name, string email)
        {
            var user = new User(id, name, email);
            _repository.Add(user);
        }

        
        // Retourne la liste des utilisateurs.
        
        public List<User> GetUsers()
        {
            return _repository.GetAll();
        }

        
        // Modifie un utilisateur existant.
       
        public bool UpdateUser(int id, string name, string email)
        {
            var user = new User(id, name, email);
            return _repository.Update(user);
        }

        
        // Supprime un utilisateur.
        
        public bool DeleteUser(int id)
        {
            return _repository.Delete(id);
        }
    }
}