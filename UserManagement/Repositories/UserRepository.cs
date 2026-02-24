using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagementApp.Models;
using UserManagementApp.Interfaces;

namespace UserManagementApp.Repositories
{
     // Repository en mémoire pour la gestion des utilisateurs.
   
    public class UserRepository: IRepository<User>
    {
        private readonly List<User> _users = new List<User>();

      
        // Ajoute un nouvel utilisateur.
        
        public void Add(User user)
        {
            _users.Add(user);
        }

        // Retourne tous les utilisateurs.
     
        public List<User> GetAll()
        {
            return _users;
        }

        
        // Recherche un utilisateur par son identifiant.
        
        public User GetById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        
        // Modifier un utilisateur existant.
       
        public bool Update(User updatedUser)
        {
            var user = GetById(updatedUser.Id);
            if (user == null) return false;

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            return true;
        }

        
        // Supprime un utilisateur par son identifiant.
        
        public bool Delete(int id)
        {
            var user = GetById(id);
            if (user == null) return false;

            _users.Remove(user);
            return true;
        }
    }
}