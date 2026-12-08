package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.EntidadDto
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.utils.RespuestaApi

class EntidadesRepository {

    private val api = ApiClient.api

    suspend fun obtenerEntidades(): List<EntidadDto> {

        return RespuestaApi.obtener(
            api.obtenerEntidades()
        )
    }

    suspend fun obtenerEntidad(id: Int): EntidadDto {

        return RespuestaApi.obtener(
            api.obtenerEntidad(id)
        )
    }

    suspend fun guardarEntidad(entidad: EntidadDto) {

        val respuesta = if (entidad.idEntidad == 0) {

            api.registrarEntidad(entidad)

        } else {

            api.actualizarEntidad(
                entidad.idEntidad,
                entidad
            )
        }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarEntidad(id: Int) {

        RespuestaApi.verificar(
            api.eliminarEntidad(id)
        )
    }
}