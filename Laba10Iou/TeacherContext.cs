using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Laba10Iou
{
    public class TeacherContext : DbContext
    {
        private static TeacherContext? _context;

        public TeacherContext()
        {
            // Автоматически создает БД при запуске
            Database.EnsureCreated();
        }

        public DbSet<Teacher> Teachers { get; set; } = null!;

        // Singleton (чтобы везде был один контекст)
        public static TeacherContext GetContext()
        {
            if (_context == null) _context = new TeacherContext();
            return _context;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Строка подключения к локальной базе
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=TeacherLabDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
