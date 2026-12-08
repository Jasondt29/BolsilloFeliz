package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.utils.RespuestaApi
import java.math.BigDecimal
import java.time.LocalDate

class PrestamosRepository {

    private val api = ApiClient.api

    suspend fun obtenerPrestamos():
        List<PrestamoDto> {

        return RespuestaApi.obtener(
            api.obtenerPrestamos()
        ).sortedByDescending { it.fechaPrestamo }
    }

    suspend fun obtenerPrestamo(
        id: Int
    ): PrestamoDto {

        return RespuestaApi.obtener(
            api.obtenerPrestamo(id)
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
        List<DetallesPrestamoDto> {

        return RespuestaApi.obtener(
            api.obtenerDetallesPrestamos()
        ).sortedByDescending { it.fechaPago }
    }

    suspend fun obtenerPagosPrestamo(
        idPrestamo: Int
    ): List<DetallesPrestamoDto> {

        return obtenerDetalles().filter {

            it.idPrestamo == idPrestamo
        }
    }

    suspend fun guardarPrestamo(
        prestamo: PrestamoDto
    ) {

        require(prestamo.nombre.isNotBlank()) {

            "Introduce el nombre del préstamo."
        }

        require(prestamo.idEntidad > 0) {

            "Selecciona una entidad."
        }

        require(
            prestamo.montoOriginal >= BigDecimal("0.01")
        ) {

            "El monto debe ser mayor que cero."
        }

        require(
            prestamo.cuotaMensual == null ||
                prestamo.cuotaMensual > BigDecimal.ZERO
        ) {

            "La cuota mensual debe ser mayor que cero."
        }

        val inicio = LocalDate.parse(
            prestamo.fechaPrestamo
        )

        prestamo.fechaVencimiento?.let {

            require(
                !LocalDate.parse(it).isBefore(inicio)
            ) {

                "La fecha de vencimiento no puede ser anterior al préstamo."
            }
        }

        val respuesta =
            if (prestamo.idPrestamo == 0) {

                api.registrarPrestamo(prestamo)

            } else {

                api.actualizarPrestamo(
                    prestamo.idPrestamo,
                    prestamo
                )
            }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarPrestamo(id: Int) {

        RespuestaApi.verificar(
            api.eliminarPrestamo(id)
        )
    }

    suspend fun guardarDetalle(
        detalle: DetallesPrestamoDto
    ) {

        require(detalle.idPrestamo > 0) {

            "Selecciona un préstamo."
        }

        require(detalle.idTransaccion > 0) {

            "El abono necesita una transacción asociada."
        }

        require(
            detalle.montoPagado >= BigDecimal("0.01")
        ) {

            "El monto pagado debe ser mayor que cero."
        }

        val respuesta =
            if (detalle.idDetallePrestamo == 0) {

                api.registrarDetallePrestamo(detalle)

            } else {

                api.actualizarDetallePrestamo(
                    detalle.idDetallePrestamo,
                    detalle
                )
            }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarDetalle(id: Int) {

        RespuestaApi.verificar(
            api.eliminarDetallePrestamo(id)
        )
    }
}