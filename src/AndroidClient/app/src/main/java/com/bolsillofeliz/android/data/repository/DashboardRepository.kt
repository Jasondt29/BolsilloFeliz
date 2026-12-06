package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.DashboardDto
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.utils.ApiErrorHandler

class DashboardRepository {

    private val api = ApiClient.api

    suspend fun obtenerDashboard(
        semanas: Int = 8
    ): DashboardDto {

        if (!SessionManager.sesionIniciada()) {
            throw IllegalStateException(
                "Debes iniciar sesión."
            )
        }

        val respuesta = api.obtenerDashboard(
            semanas.coerceIn(1, 26)
        )

        if (!respuesta.isSuccessful) {
            throw IllegalStateException(
                ApiErrorHandler.obtenerMensaje(respuesta)
            )
        }

        return respuesta.body()
            ?: throw IllegalStateException(
                "No se recibieron los datos del Dashboard."
            )
    }
}