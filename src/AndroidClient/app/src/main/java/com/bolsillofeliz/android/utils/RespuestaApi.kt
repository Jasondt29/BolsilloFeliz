package com.bolsillofeliz.android.utils

import retrofit2.Response

object RespuestaApi {

    fun verificar(respuesta: Response<*>) {

        if (!respuesta.isSuccessful) {

            throw IllegalStateException(
                ApiErrorHandler.obtenerMensaje(respuesta)
            )
        }
    }

    fun <T> obtener(
        respuesta: Response<T>
    ): T {

        verificar(respuesta)

        return respuesta.body()
            ?: throw IllegalStateException(
                "No se recibieron datos del servidor."
            )
    }
}