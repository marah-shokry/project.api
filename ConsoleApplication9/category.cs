
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

    namespace Domain.Entities
    {
        public class Category
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
    }
    public interface ICategoryRepository
    {
        Task<Category> GetByIdAsync(int id);
        Task<IReadOnlyList<Category>> GetAllAsync();
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(Category category);
    }
}