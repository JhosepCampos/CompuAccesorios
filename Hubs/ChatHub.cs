using CompuAccesorios.Models.Dtos;
using CompuAccesorios.Services;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace CompuAccesorios.Hubs
{
    public class ChatHub : Hub
    {       
        private static readonly ConcurrentDictionary<int, int> _usuariosConectados = new();
        private readonly IMensajeChatService _mensajeChatService;

        public ChatHub(IMensajeChatService mensajeChatService)
        {
            _mensajeChatService = mensajeChatService;
        }

        public async Task EnviarMensaje(string mensaje)
        {
            var session = Context.GetHttpContext()?.Session;
            var usuarioId = session?.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                throw new HubException("Debes iniciar sesión para enviar mensajes.");
            }

            if (string.IsNullOrWhiteSpace(mensaje)) return;

            string usuario = session?.GetString("UsuarioNombre") ?? "Usuario";
            string textoLimpio = mensaje.Trim();

            await _mensajeChatService.GuardarAsync(new MensajeChatDto
            {
                UsuarioId = usuarioId.Value,
                UsuarioNombre = usuario,
                Mensaje = textoLimpio
            });

            await Clients.All.SendAsync("RecibirMensaje", usuario, textoLimpio);
        }

        public async Task Escribiendo()
        {
            var session = Context.GetHttpContext()?.Session;
            if (session?.GetInt32("UsuarioId") == null) return;

            string usuario = session?.GetString("UsuarioNombre") ?? "Usuario";
            await Clients.Others.SendAsync("MostrarEscribiendo", usuario);
        }

        public override async Task OnConnectedAsync()
        {
            var session = Context.GetHttpContext()?.Session;
            var usuarioId = session?.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                Context.Abort();
                return;
            }

            string usuario = session?.GetString("UsuarioNombre") ?? "Un usuario";
            
            var historial = await _mensajeChatService.ListarUltimosAsync();
            await Clients.Caller.SendAsync("CargarHistorial", historial);
            
            int pestanas = _usuariosConectados.AddOrUpdate(usuarioId.Value, 1, (_, actual) => actual + 1);
            
            await Clients.All.SendAsync("ActualizarConteo", _usuariosConectados.Count);
            
            if (pestanas == 1)
            {
                await Clients.Others.SendAsync("RecibirMensaje", "Sistema",
                    $"{usuario} se ha conectado al chat.");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? ex)
        {
            var session = Context.GetHttpContext()?.Session;
            var usuarioId = session?.GetInt32("UsuarioId");

            if (usuarioId != null)
            {               
                if (_usuariosConectados.TryGetValue(usuarioId.Value, out int actual))
                {
                    if (actual <= 1)
                        _usuariosConectados.TryRemove(usuarioId.Value, out _);
                    else
                        _usuariosConectados.TryUpdate(usuarioId.Value, actual - 1, actual);
                }

                await Clients.All.SendAsync("ActualizarConteo", _usuariosConectados.Count);
            }

            await base.OnDisconnectedAsync(ex);
        }
    }
}
