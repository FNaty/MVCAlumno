using Microsoft.AspNetCore.Identity;

namespace MVCAlumno.Models
{
    // Al heredar de IdentityUser, ya tiene: Id, UserName, Email, PasswordHash, etc.
    public class Usuario : IdentityUser
    {
        // ========== CAMPOS PERSONALIZADOS ==========

        // Nombre completo del usuario
        public string? NombreCompleto { get; set; }

        // Carrera que estudia o enseña
        public string? Carrera { get; set; }

        // Fecha en que se registró en el sistema
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Si la cuenta está activa o deshabilitada
        public bool EsActivo { get; set; } = true;

        // Última fecha de inicio de sesión
        public DateTime? UltimoAcceso { get; set; }

        // Foto de perfil (opcional)
        public string? FotoPerfilUrl { get; set; }

        // ========== PROPIEDADES DE NAVEGACIÓN (opcionales) ==========
        // Si quieres relacionar usuarios con alumnos o materias
        // public virtual Alumnos Alumno { get; set; }
        // public int? AlumnoId { get; set; }
    }
}