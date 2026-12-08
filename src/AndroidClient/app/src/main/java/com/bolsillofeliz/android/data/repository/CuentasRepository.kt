package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.CuentaDto
import com.bolsillofeliz.android.data.dto.MonedaDto
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.utils.RespuestaApi

class CuentasRepository {

    private val api = ApiClient.api

    suspend fun obtenerCuentas(): List<CuentaDto> {

        return RespuestaApi.obtener(
            api.obtenerCuentas()
        )
    }

    suspend fun obtenerCuenta(id: Int): CuentaDto {

        return RespuestaApi.obtener(
            api.obtenerCuenta(id)
        )
    }

    suspend fun obtenerMonedas(): List<MonedaDto> {

        return RespuestaApi.obtener(
            api.obtenerMonedas()
        )
    }

    suspend fun guardarCuenta(cuenta: CuentaDto) {

        val respuesta = if (cuenta.idCuenta == 0) {

            api.registrarCuenta(cuenta)

        } else {

            api.actualizarCuenta(
                cuenta.idCuenta,
                cuenta
            )
        }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarCuenta(id: Int) {

        RespuestaApi.verificar(
            api.eliminarCuenta(id)
        )
    }
}