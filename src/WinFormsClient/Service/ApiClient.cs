using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using WinFormsClient.Helpers;

namespace WinFormsClient.Services
{
    public static class ApiClient
    {
        private const string ApiUrl =
            "https://finanzaspersonales-gffmfchmgvdhewe7.chilecentral-01.azurewebsites.net/";

        private static readonly HttpClient _http = new()
        {
            BaseAddress = new Uri(ApiUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };

        // Preparar la petición y agregar el token JWT
        private static HttpRequestMessage CrearPeticion(
            HttpMethod metodo,
            string ruta,
            bool requiereToken)
        {
            var peticion = new HttpRequestMessage(metodo, ruta);

            peticion.Headers.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            if (requiereToken)
            {
                if (!SesionUsuario.EstaAutenticado)
                {
                    peticion.Dispose();

                    throw new InvalidOperationException(
                        "Debes iniciar sesión.");
                }

                peticion.Headers.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SesionUsuario.Token);
            }

            return peticion;
        }

        // GET: Consultar información
        public static async Task<T> GetAsync<T>(
            string ruta,
            bool requiereToken = true)
        {
            using var peticion = CrearPeticion(
                HttpMethod.Get, ruta, requiereToken);

            using var respuesta = await _http.SendAsync(peticion);

            await ValidarRespuesta(respuesta, requiereToken);

            return await LeerRespuesta<T>(respuesta);
        }

        // POST: Crear información y recibir una respuesta
        public static async Task<T> PostAsync<T>(
            string ruta,
            object datos,
            bool requiereToken = true)
        {
            using var peticion = CrearPeticion(
                HttpMethod.Post, ruta, requiereToken);

            peticion.Content = JsonContent.Create(datos);

            using var respuesta = await _http.SendAsync(peticion);

            await ValidarRespuesta(respuesta, requiereToken);

            return await LeerRespuesta<T>(respuesta);
        }

        // POST: Crear información sin necesitar una respuesta
        public static async Task PostAsync(
            string ruta,
            object datos,
            bool requiereToken = true)
        {
            using var peticion = CrearPeticion(
                HttpMethod.Post, ruta, requiereToken);

            peticion.Content = JsonContent.Create(datos);

            using var respuesta = await _http.SendAsync(peticion);

            await ValidarRespuesta(respuesta, requiereToken);
        }

        // PUT: Actualizar información
        public static async Task PutAsync(
            string ruta,
            object datos,
            bool requiereToken = true)
        {
            using var peticion = CrearPeticion(
                HttpMethod.Put, ruta, requiereToken);

            peticion.Content = JsonContent.Create(datos);

            using var respuesta = await _http.SendAsync(peticion);

            await ValidarRespuesta(respuesta, requiereToken);
        }

        // DELETE: Eliminar información
        public static async Task DeleteAsync(
            string ruta,
            bool requiereToken = true)
        {
            using var peticion = CrearPeticion(
                HttpMethod.Delete, ruta, requiereToken);

            using var respuesta = await _http.SendAsync(peticion);

            await ValidarRespuesta(respuesta, requiereToken);
        }

        // Convertir la respuesta JSON al DTO correspondiente
        private static async Task<T> LeerRespuesta<T>(
            HttpResponseMessage respuesta)
        {
            var resultado =
                await respuesta.Content.ReadFromJsonAsync<T>();

            if (resultado is null)
            {
                throw new InvalidOperationException(
                    "La API no devolvió información.");
            }

            return resultado;
        }

        // Validar las respuestas y errores de la API
        private static async Task ValidarRespuesta(
            HttpResponseMessage respuesta,
            bool requiereToken)
        {
            if (respuesta.IsSuccessStatusCode)
                return;

            if (respuesta.StatusCode == HttpStatusCode.Unauthorized
                && requiereToken)
            {
                SesionUsuario.CerrarSesion();

                throw new UnauthorizedAccessException(
                    "Tu sesión no es válida o ha expirado. " +
                    "Inicia sesión nuevamente.");
            }

            string contenido =
                await respuesta.Content.ReadAsStringAsync();

            string mensaje = respuesta.StatusCode switch
            {
                HttpStatusCode.BadRequest =>
                    "Los datos ingresados no son válidos.",

                HttpStatusCode.Unauthorized =>
                    "Credenciales incorrectas.",

                HttpStatusCode.Forbidden =>
                    "No tienes permisos para realizar esta operación.",

                HttpStatusCode.NotFound =>
                    "No se encontró el registro solicitado.",

                HttpStatusCode.Conflict =>
                    "Existe un conflicto con los datos ingresados.",

                HttpStatusCode.InternalServerError =>
                    "Ocurrió un error interno en el servidor.",

                _ => $"Error de la API ({(int)respuesta.StatusCode})."
            };

            if (!string.IsNullOrWhiteSpace(contenido))
            {
                try
                {
                    using var json = JsonDocument.Parse(contenido);

                    var raiz = json.RootElement;

                    if (raiz.ValueKind == JsonValueKind.Object)
                    {
                        if (raiz.TryGetProperty("mensaje", out var error))
                        {
                            mensaje = error.ToString();
                        }
                        else if (raiz.TryGetProperty("message", out var message))
                        {
                            mensaje = message.ToString();
                        }
                        else if (raiz.TryGetProperty("errors", out var errores))
                        {
                            mensaje = errores.ToString();
                        }
                        else if (raiz.TryGetProperty("title", out var titulo))
                        {
                            mensaje = titulo.ToString();
                        }
                    }
                    else if (raiz.ValueKind == JsonValueKind.String)
                    {
                        mensaje = raiz.GetString() ?? mensaje;
                    }
                }
                catch (JsonException)
                {
                    // Mantener el mensaje correspondiente al código HTTP.
                }
            }

            throw new HttpRequestException(
                mensaje,
                null,
                respuesta.StatusCode);
        }

        // Comprobar si la API está respondiendo
        public static async Task<bool> ProbarConexionAsync()
        {
            using var respuesta =
                await _http.GetAsync("api/Categorias");

            return respuesta.IsSuccessStatusCode
                || respuesta.StatusCode == HttpStatusCode.Unauthorized
                || respuesta.StatusCode == HttpStatusCode.Forbidden;
        }
    }
}