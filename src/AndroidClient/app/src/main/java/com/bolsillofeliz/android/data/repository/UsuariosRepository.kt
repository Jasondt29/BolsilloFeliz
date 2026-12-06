package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.utils.ApiErrorHandler
import retrofit2.Response

class UsuariosRepository {

    private val api = ApiClient.api

    // =====================================
    // INICIAR SESION
    // =====================================

    suspend fun iniciarSesion(
        email: String,
        password: String
    ): UsuarioDto {

        val respuesta = api.iniciarSesion(
            LoginDto(
                email = email.trim(),
                password = password
            )
        )

        val resultado = obtenerResultado(respuesta)

        if (resultado.token.isBlank()) {
            throw IllegalStateException(
                "No se recibió el token de autenticación."
            )
        }

        SessionManager.guardarSesion(resultado)

        return resultado.usuario
    }

    // =====================================
    // REGISTRAR USUARIO
    // =====================================

    suspend fun registrarUsuario(
        nombres: String,
        apellidos: String,
        email: String,
        password: String
    ): UsuarioDto {

        val usuario = UsuarioDto(
            nombres = nombres.trim(),
            apellidos = apellidos.trim(),
            email = email.trim(),
            password = password
        )

        return obtenerResultado(
            api.registrarUsuario(usuario)
        )
    }

    // =====================================
    // OBTENER USUARIO
    // =====================================

    suspend fun obtenerUsuario(): UsuarioDto {

        val idUsuario = obtenerIdAutenticado()

        return obtenerResultado(
            api.obtenerUsuario(idUsuario)
        )
    }

    // =====================================
    // ACTUALIZAR USUARIO
    // =====================================

    suspend fun actualizarUsuario(
        usuario: UsuarioDto
    ): UsuarioDto {

        val idUsuario = obtenerIdAutenticado()

        val actualizado = obtenerResultado(
            api.actualizarUsuario(
                idUsuario,
                usuario.copy(
                    idUsuario = idUsuario,
                    password = null
                )
            )
        )

        val token = SessionManager.obtenerToken()

        if (!token.isNullOrBlank()) {

            SessionManager.guardarSesion(
                LoginRespuestaDto(
                    token = token,
                    usuario = actualizado
                )
            )
        }

        return actualizado
    }

    // =====================================
    // CAMBIAR CONTRASENA
    // =====================================

    suspend fun cambiarPassword(
        passwordActual: String,
        passwordNueva: String
    ) {

        val idUsuario = obtenerIdAutenticado()

        val respuesta = api.cambiarPassword(
            idUsuario,
            CambiarPasswordDto(
                passwordActual = passwordActual,
                passwordNueva = passwordNueva
            )
        )

        verificarRespuesta(respuesta)
    }

    // =====================================
    // DESACTIVAR USUARIO
    // =====================================

    suspend fun desactivarUsuario() {

        val idUsuario = obtenerIdAutenticado()

        val respuesta = api.desactivarUsuario(
            idUsuario
        )

        verificarRespuesta(respuesta)

        SessionManager.cerrarSesion()
    }

    // =====================================
    // CERRAR SESION
    // =====================================

    fun cerrarSesion() {
        SessionManager.cerrarSesion()
    }

    // =====================================
    // VALIDAR SESION
    // =====================================

    private fun obtenerIdAutenticado(): Int {

        val idUsuario = SessionManager.obtenerIdUsuario()

        if (!SessionManager.sesionIniciada() ||
            idUsuario <= 0
        ) {
            throw IllegalStateException(
                "Debes iniciar sesión."
            )
        }

        return idUsuario
    }

    // =====================================
    // MANEJO DE RESPUESTAS
    // =====================================

    private fun verificarRespuesta(
        respuesta: Response<*>
    ) {

        if (!respuesta.isSuccessful) {
            throw IllegalStateException(
                ApiErrorHandler.obtenerMensaje(respuesta)
            )
        }
    }

    private fun <T> obtenerResultado(
        respuesta: Response<T>
    ): T {

        verificarRespuesta(respuesta)

        return respuesta.body()
            ?: throw IllegalStateException(
                "El servidor no devolvió información."
            )
    }
}