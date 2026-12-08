package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.utils.RespuestaApi
import java.math.BigDecimal

class TransferenciasRepository {

    private val api = ApiClient.api

    suspend fun obtenerTransferencias():
            List<TransferenciaCompletaDto> {

        return RespuestaApi.obtener(
            api.obtenerTransferencias()
        ).sortedByDescending { it.fecha }
    }

    suspend fun obtenerCuentas(): List<CuentaDto> {

        return RespuestaApi.obtener(
            api.obtenerCuentas()
        )
    }

    suspend fun obtenerMonedas(): List<MonedaDto> {

        return RespuestaApi.obtener(
            api.obtenerMonedas()
        )
    }

    suspend fun guardarTransferencia(
        transferencia: TransferenciaCompletaDto
    ) {

        require(
            transferencia.idCuentaOrigen > 0 &&
                    transferencia.idCuentaDestino > 0
        ) {
            "Selecciona las cuentas."
        }

        require(
            transferencia.idCuentaOrigen !=
                    transferencia.idCuentaDestino
        ) {
            "Las cuentas deben ser diferentes."
        }

        require(
            transferencia.monto >= BigDecimal("0.01")
        ) {
            "El monto debe ser mayor que cero."
        }

        val cuentas = obtenerCuentas()

        val origen = cuentas.find {
            it.idCuenta == transferencia.idCuentaOrigen
        } ?: throw IllegalStateException(
            "No existe la cuenta de origen."
        )

        val destino = cuentas.find {
            it.idCuenta == transferencia.idCuentaDestino
        } ?: throw IllegalStateException(
            "No existe la cuenta de destino."
        )

        require(origen.idMoneda == destino.idMoneda) {
            "Las dos cuentas deben tener la misma moneda."
        }

        val respuesta =
            if (transferencia.idTransferencia == 0) {

                api.registrarTransferencia(
                    transferencia
                )

            } else {

                api.actualizarTransferencia(
                    transferencia.idTransferencia,
                    transferencia
                )
            }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarTransferencia(id: Int) {

        RespuestaApi.verificar(
            api.eliminarTransferencia(id)
        )
    }
}