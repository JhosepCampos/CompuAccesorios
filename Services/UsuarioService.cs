using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Models.Entities;
using CompuAccesorios.Repositories;

namespace CompuAccesorios.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IRolRepository _rolRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository, IRolRepository rolRepository)
        {
            _usuarioRepository = usuarioRepository;
            _rolRepository = rolRepository;
        }

        public async Task<UsuarioDto> GuardarAsync(UsuarioDto dto)
        {
            string nombre = dto.Nombre?.Trim() ?? string.Empty;
            string correo = dto.Correo?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(correo))
            {
                throw new ArgumentException("El nombre y el correo electrónico son obligatorios.");
            }

            if (dto.Id == null && string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new ArgumentException("La contraseña es obligatoria para nuevos usuarios.");
            }

            if (dto.Id.HasValue && await _usuarioRepository.FindByIdAsync(dto.Id.Value) == null)
            {
                throw new KeyNotFoundException($"Usuario no encontrado con ID: {dto.Id}");
            }

            var existente = await _usuarioRepository.FindByCorreoAsync(correo);
            if (existente != null && existente.Id != (dto.Id ?? 0L))
            {
                throw new InvalidOperationException($"El correo {correo} ya está registrado.");
            }

            if (dto.Rol == null || dto.Rol.Id == null)
            {
                throw new ArgumentException("Debe especificar un rol válido con su ID.");
            }

            var rol = await _rolRepository.FindByIdAsync(dto.Rol.Id.Value)
                ?? throw new KeyNotFoundException($"El rol con ID {dto.Rol.Id} no existe.");

            var entity = new UsuarioEntity
            {
                Id = dto.Id ?? 0L,
                Nombre = nombre,
                Correo = correo,
                Password = dto.Password ?? string.Empty,
                RolId = rol.Id,
                Rol = rol,
                Activo = dto.Activo
            };

            var guardado = await _usuarioRepository.SaveAsync(entity);
            return MapearDto(guardado);
        }

        public async Task<UsuarioDto> ObtenerPorIdAsync(long id)
        {
            var entity = await _usuarioRepository.FindByIdAsync(id)
                ?? throw new KeyNotFoundException($"Usuario no encontrado con ID: {id}");

            return MapearDto(entity);
        }

        public async Task<UsuarioDto> ObtenerPorCorreoAsync(string correo)
        {
            var entity = await _usuarioRepository.FindByCorreoAsync(correo)
                ?? throw new KeyNotFoundException($"Usuario no encontrado con correo: {correo}");

            return MapearDto(entity);
        }

        public async Task<List<UsuarioDto>> ListarTodosAsync()
        {
            var lista = await _usuarioRepository.FindAllAsync();
            return lista.Select(MapearDto).ToList();
        }

        public async Task DesactivarAsync(long id)
        {
            var entity = await _usuarioRepository.FindByIdAsync(id)
                ?? throw new KeyNotFoundException($"Usuario no encontrado con ID: {id}");

            entity.Activo = false;
            await _usuarioRepository.SaveAsync(entity);
        }

        public async Task<UsuarioDto> LoginAsync(string correo, string password)
        {
            var entity = await _usuarioRepository.FindByCorreoAsync(correo)
                ?? throw new UnauthorizedAccessException("Correo o contraseña incorrectos.");

            if (string.IsNullOrEmpty(entity.Password) || entity.Password != password)
            {
                throw new UnauthorizedAccessException("Correo o contraseña incorrectos.");
            }

            if (!entity.Activo)
            {
                throw new InvalidOperationException("Tu cuenta se encuentra desactivada.");
            }

            var dto = MapearDto(entity);
            dto.Password = null;
            return dto;
        }

        private static UsuarioDto MapearDto(UsuarioEntity entity)
        {
            return new UsuarioDto
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                Correo = entity.Correo,
                Password = entity.Password,
                Activo = entity.Activo,
                Rol = new RolDto
                {
                    Id = entity.Rol.Id,
                    Nombre = entity.Rol.Nombre
                }
            };
        }
    }
}
