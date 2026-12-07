package com.bolsillofeliz.android.session

import com.bolsillofeliz.android.data.dto.LoginRespuestaDto
import com.bolsillofeliz.android.data.dto.UsuarioDto

object SessionManager {

    @Volatile
    private var sesion: LoginRespuestaDto? = null

    fun guardarSesion(respuesta: LoginRespuestaDto) {
        sesion = respuesta
    }

    fun obtenerToken(): String? {
        return sesion?.token
    }

    fun obtenerUsuario(): UsuarioDto? {
        return sesion?.usuario
    }

    fun obtenerIdUsuario(): Int {
        return sesion?.usuario?.idUsuario ?: 0
    }

    fun obtenerNombre(): String {
        return sesion?.usuario?.nombres.orEmpty()
    }

    fun obtenerNombreCompleto(): String {

        val usuario = sesion?.usuario ?: return ""

        return "${usuario.nombres} ${usuario.apellidos}"
    }

    fun obtenerEmail(): String {
        return sesion?.usuario?.email.orEmpty()
    }

    fun obtenerRol(): Int {
        return sesion?.usuario?.idRol ?: 0
    }

    fun sesionIniciada(): Boolean {
        return !obtenerToken().isNullOrBlank()
    }

    fun cerrarSesion() {
        sesion = null
    }
}