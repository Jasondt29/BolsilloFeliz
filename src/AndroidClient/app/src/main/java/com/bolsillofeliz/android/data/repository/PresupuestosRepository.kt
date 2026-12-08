package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.utils.RespuestaApi
import java.math.BigDecimal
import java.time.LocalDate

class PresupuestosRepository {

    private val api = ApiClient.api

    suspend fun obtenerPresupuestos():
        List<PresupuestoDto> {

        return RespuestaApi.obtener(
            api.obtenerPresupuestos()
        ).sortedByDescending { it.fechaInicio }
    }

    suspend fun obtenerPresupuesto(
        id: Int
    ): PresupuestoDto {

        return RespuestaApi.obtener(
            api.obtenerPresupuesto(id)
        )
    }

    suspend fun obtenerCategorias():
        List<CategoriaDto> {

        return RespuestaApi.obtener(
            api.obtenerCategorias()
        ).filter { !it.tipo }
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

    suspend fun guardarPresupuesto(
        presupuesto: PresupuestoDto
    ) {

        require(presupuesto.nombre.isNotBlank()) {

            "Introduce el nombre del presupuesto."
        }

        require(presupuesto.idCategoria > 0) {

            "Selecciona una categoría."
        }

        require(
            presupuesto.monto >= BigDecimal("0.01")
        ) {

            "El monto debe ser mayor que cero."
        }

        val inicio = LocalDate.parse(
            presupuesto.fechaInicio
        )

        val fin = LocalDate.parse(
            presupuesto.fechaFin
        )

        require(!fin.isBefore(inicio)) {

            "La fecha final no puede ser anterior a la inicial."
        }

        val respuesta =
            if (presupuesto.idPresupuesto == 0) {

                api.registrarPresupuesto(presupuesto)

            } else {

                api.actualizarPresupuesto(
                    presupuesto.idPresupuesto,
                    presupuesto
                )
            }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarPresupuesto(id: Int) {

        RespuestaApi.verificar(
            api.eliminarPresupuesto(id)
        )
    }
}