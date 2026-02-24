using System;
using System.Collections.Generic;

namespace UserManagementApp.Interfaces
{
   
    // Contrat générique pour les opérations CRUD.
    
    /// <typeparam name="T">Type de l'entité.</typeparam>
    public interface IRepository<T>
    {
        
        // Ajoute une entité.
        
        void Add(T entity);

        
        // Retourne toutes les entités.
       
        List<T> GetAll();

        
        // Recherche une entité par son identifiant.
        
        T GetById(int id);

        
        // Met à jour une entité.
        
        bool Update(T entity);

        
        // Supprime une entité par son identifiant.
        
        bool Delete(int id);
    }
}