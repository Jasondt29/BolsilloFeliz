package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.NotificacionDto
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.utils.RespuestaApi

class NotificacionesRepository {

    private val api = ApiClient.api

    suspend fun obtenerNotificaciones():
            List<NotificacionDto> {

        return RespuestaApi.obtener(
            api.obtenerNotificaciones()
        ).sortedWith(
            compareBy<NotificacionDto> { it.leida }
                .thenByDescending { it.fecha }
        )
    }

    suspend fun obtenerNotificacion(
        id: Int
    ): NotificacionDto {

        return RespuestaApi.obtener(
            api.obtenerNotificacion(id)
        )
    }

    suspend fun marcarComoLeida(id: Int) {

        val notificacion =
            obtenerNotificacion(id)

        if (notificacion.leida) return

        RespuestaApi.verificar(
            api.actualizarNotificacion(
                id,
                notificacion.copy(leida = true)
            )
        )
    }

    suspend fun eliminarNotificacion(id: Int) {

        RespuestaApi.verificar(
            api.eliminarNotificacion(id)
        )
    }
}