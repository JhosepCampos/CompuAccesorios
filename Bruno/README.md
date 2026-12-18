# COMPUACCESORIOS - Colección completa de pruebas Bruno

Esta colección OpenCollection YAML se construyó tomando como base la colección que compartiste (`COMPUACCESORIO_DSW.zip`) y contrastando rutas, verbos HTTP, DTOs, filtros y acciones con el código fuente original `CompuAccesorios-main.zip`.

## Configuración preservada
- Entorno: `Local`
- Variable base: `baseURL`
- HTTPS: `https://localhost:7199`
- Variables de correo y contraseña existentes en tu colección: conservadas en el entorno local.
- Token antifalsificación: ahora se obtiene automáticamente al ejecutar `01 - Obtener formulario Login`.

## Importar en Bruno
1. Descomprime el archivo ZIP.
2. En Bruno, selecciona **Open Collection**.
3. Abre la carpeta `COMPUACCESORIO_DSW_COMPLETO` que contiene `opencollection.yml`.
4. Selecciona el entorno `Local`.
5. Verifica que `baseURL` sea `https://localhost:7199`.

## Uso del token y cookies
- Ejecuta `01 - Obtener formulario Login` antes de cada POST MVC que tenga `__RequestVerificationToken`.
- El script `after-response` extrae el input hidden y ejecuta `bru.setVar("antiForgeryToken", valor)`.
- No limpies las cookies entre el GET del formulario y el POST correspondiente: el token debe corresponder a la cookie de la misma sesión.
- Para cambiar de usuario/rol o probar acceso sin sesión, usa el Cookie Manager de Bruno para limpiar la cookie de sesión y vuelve a ejecutar el GET de Login.
- La aplicación es ASP.NET Core MVC: muchos POST devuelven redirecciones y HTML, no JSON. Se dejaron `followRedirects: true`, por lo que el estado final puede ser 200 aunque la respuesta inicial haya sido 302.

## Orden recomendado
1. `01 - Autenticación y sesiones`: GET Login, administrador, vendedor, cliente y casos negativos.
2. `11 - Seguridad y permisos`: limpiar cookies antes de cada prueba sin sesión; después probar roles no autorizados.
3. `02 - Usuarios y roles`.
4. `03 - Productos`.
5. `04 - Categorías y marcas`.
6. `05 - Inventario`.
7. `06 - Carrito y pedidos`.
8. `07 - Gestión de pedidos`.
9. `08 - Ventas por mostrador`.
10. `09 - Reportes`.
11. `10 - Chat SignalR`.
12. `12 - Casos negativos`.

## Variables adicionales
Las variables `userId`, `roleId`, `categoryId`, `brandId`, `productId`, `orderId` y `saleId` contienen IDs de ejemplo. Cámbialos por IDs existentes en tu base de datos. Las variables con sufijo `ToDeactivate`, `ToDeliver` o `ToCancel` deben apuntar a registros exclusivos de prueba.

## Operaciones que modifican datos
Las solicitudes de creación, desactivación, entrada de inventario, confirmación de pedido, entrega/cancelación y ventas pueden modificar la base de datos. Ejecuta únicamente con datos de prueba y revisa el Body/variables antes de enviar. No uses datos productivos.

## Alcance y limitaciones
- Las rutas y nombres de parámetros se basan en los controladores del proyecto original.
- Las respuestas de validación se revisan también por HTML/TempData, no solo por status HTTP.
- `ChatHub` está mapeado en `/chatHub`. La solicitud de negociación es preliminar; para probar `EnviarMensaje`, `RecibirMensaje`, `Escribiendo` y `CargarHistorial` se necesita un cliente SignalR/WebSocket.
- La colección se ha preparado, pero no se ha ejecutado en tu PC ni contra tu SQL Server; requiere que el proyecto esté levantado, SQL Server accesible y las variables/IDs correspondan a tus datos reales.
- Las solicitudes GET de seguridad deben ejecutarse sin cookies para comprobar redirecciones. La colección no puede garantizar un estado no autenticado si el Cookie Manager conserva una sesión previa.
