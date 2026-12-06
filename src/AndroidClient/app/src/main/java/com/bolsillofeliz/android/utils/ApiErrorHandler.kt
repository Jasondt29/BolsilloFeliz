package com.bolsillofeliz.android.utils

import com.bolsillofeliz.android.data.dto.ErrorDto
import com.google.gson.Gson
import retrofit2.Response

object ApiErrorHandler {

    fun obtenerMensaje(response: Response<*>): String {

        val contenido = response.errorBody()?.string()

        if (!contenido.isNullOrBlank()) {

            try {

                val error = Gson().fromJson(
                    contenido,
                    ErrorDto::class.java
                )

                val validaciones = error.errors
                    ?.values
                    ?.flatten()
                    ?.joinToString("\n")

                if (!validaciones.isNullOrBlank()) {
                    return validaciones
                }

                if (!error.mensaje.isNullOrBlank()) {
                    return error.mensaje
                }

                if (!error.title.isNullOrBlank()) {
                    return error.title
                }

            } catch (_: Exception) {
                // Utilizar mensaje predeterminado
            }
        }

        return when (response.code()) {

            400 -> "Los datos proporcionados no son válidos."

            401 -> "Credenciales incorrectas o sesión expirada."

            403 -> "No tienes permisos para realizar esta acción."

            404 -> "No se encontró el registro solicitado."

            409 -> "Existe un conflicto con los datos registrados."

            500 -> "Ocurrió un error en el servidor."

            else -> "Error de comunicación: ${response.code()}"
        }
    }
}