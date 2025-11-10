using Microsoft.EntityFrameworkCore;
using CodigoSeguro.Data;
using CodigoSeguro.Models;
using CodigoSeguro.Services;

namespace CodigoSeguro.Repositories
{
    /// <summary>
    /// Repositorio con consultas parametrizadas para prevenir SQL Injection
    /// </summary>
    public class UserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Inserta un nuevo usuario usando consultas parametrizadas
        /// </summary>
        public async Task<User> CreateUserAsync(string username, string email)
        {
            // Las consultas parametrizadas de Entity Framework protegen contra SQL Injection
            var user = new User
            {
                Username = username,
                Email = email,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        /// <summary>
        /// Obtiene un usuario por ID usando consultas parametrizadas
        /// </summary>
        public async Task<User?> GetUserByIdAsync(int userId)
        {
            // Entity Framework usa automáticamente consultas parametrizadas
            return await _context.Users
                .FirstOrDefaultAsync(u => u.UserID == userId);
        }

        /// <summary>
        /// Obtiene un usuario por email usando consultas parametrizadas
        /// </summary>
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            // Las consultas LINQ son convertidas a consultas parametrizadas SQL
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        /// <summary>
        /// Obtiene un usuario por username usando consultas parametrizadas
        /// </summary>
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        /// <summary>
        /// Obtiene todos los usuarios (con paginación para seguridad)
        /// </summary>
        public async Task<List<User>> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10)
        {
            return await _context.Users
                .OrderBy(u => u.UserID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <summary>
        /// Actualiza un usuario usando consultas parametrizadas
        /// </summary>
        public async Task<bool> UpdateUserAsync(int userId, string username, string email)
        {
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null)
            {
                return false;
            }

            user.Username = username;
            user.Email = email;

            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Elimina un usuario usando consultas parametrizadas
        /// </summary>
        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null)
            {
                return false;
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Verifica si existe un email (para evitar duplicados)
        /// </summary>
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        /// <summary>
        /// Ejemplo de consulta SQL parametrizada manual (cuando sea necesario)
        /// </summary>
        public async Task<User?> GetUserByEmailRawSqlAsync(string email)
        {
            // FromSqlInterpolated requiere el string interpolado directamente (no en variable)
            // Esto asegura que los parámetros sean parametrizados automáticamente
            return await _context.Users
                .FromSqlInterpolated($"SELECT * FROM Users WHERE Email = {email}")
                .FirstOrDefaultAsync();
        }
    }
}
