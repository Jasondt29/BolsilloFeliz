package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.utils.RespuestaApi
import java.math.BigDecimal
import java.time.LocalDate

class DeudasRepository {

    private val api = ApiClient.api

    suspend fun obtenerDeudas():
        List<DeudaDto> {

        return RespuestaApi.obtener(
            api.obtenerDeudas()
        ).sortedByDescending { it.fechaDeuda }
    }

    suspend fun obtenerDeuda(
        id: Int
    ): DeudaDto {

        return RespuestaApi.obtener(
            api.obtenerDeuda(id)
        )
    }

    suspend fun obtenerEntidades():
        List<EntidadDto> {

        return RespuestaApi.obtener(
            api.obtenerEntidades()
        )
    }

    suspend fun obtenerCuentas():
        List<CuentaDto> {

        return RespuestaApi.obtener(
            api.obtenerCuentas()
        )
    }

    suspend fun obtenerMonedas():
        List<MonedaDto> {

        return RespuestaApi.obtener(
            api.obtenerMonedas()
        )
    }

    suspend fun obtenerTransacciones():
        List<TransaccionDto> {

        return RespuestaApi.obtener(
            api.obtenerTransacciones()
        )
    }

    suspend fun obtenerDetalles():
        List<DetallesDeudaDto> {

        return RespuestaApi.obtener(
            api.obtenerDetallesDeudas()
        ).sortedByDescending { it.fechaPago }
    }

    suspend fun obtenerPagosDeuda(
        idDeuda: Int
    ): List<DetallesDeudaDto> {

        return obtenerDetalles().filter {

            it.idDeuda == idDeuda
        }
    }

    suspend fun guardarDeuda(
        deuda: DeudaDto
    ) {

        require(deuda.nombre.isNotBlank()) {

            "Introduce el nombre de la deuda."
        }

        require(deuda.idEntidad > 0) {

            "Selecciona una entidad."
        }

        require(
            deuda.montoOriginal >= BigDecimal("0.01")
        ) {

            "El monto debe ser mayor que cero."
        }

        require(
            deuda.cuotaMensual == null ||
                deuda.cuotaMensual > BigDecimal.ZERO
        ) {

            "La cuota mensual debe ser mayor que cero."
        }

        val inicio = LocalDate.parse(
            deuda.fechaDeuda
        )

        deuda.fechaVencimiento?.let {

            require(
                !LocalDate.parse(it).isBefore(inicio)
            ) {

                "La fecha de vencimiento no puede ser anterior a la deuda."
            }
        }

        val respuesta =
            if (deuda.idDeuda == 0) {

                api.registrarDeuda(deuda)

            } else {

                api.actualizarDeuda(
                    deuda.idDeuda,
                    deuda
                )
            }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarDeuda(id: Int) {

        RespuestaApi.verificar(
            api.eliminarDeuda(id)
        )
    }

    suspend fun guardarDetalle(
        detalle: DetallesDeudaDto
    ) {

        require(detalle.idDeuda > 0) {

            "Selecciona una deuda."
        }

        require(detalle.idTransaccion > 0) {

            "El pago necesita una transacción asociada."
        }

        require(
            detalle.montoPagado >= BigDecimal("0.01")
        ) {

            "El monto pagado debe ser mayor que cero."
        }

        val respuesta =
            if (detalle.idDetalleDeuda == 0) {

                api.registrarDetalleDeuda(detalle)

            } else {

                api.actualizarDetalleDeuda(
                    detalle.idDetalleDeuda,
                    detalle
                )
            }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarDetalle(id: Int) {

        RespuestaApi.verificar(
            api.eliminarDetalleDeuda(id)
        )
    }
}