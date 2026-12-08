package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.utils.RespuestaApi

class TransaccionesRepository {

    private val api = ApiClient.api

    suspend fun obtenerTransacciones(
        idCuenta: Int? = null,
        idCategoria: Int? = null
    ): List<TransaccionDto> {

        return RespuestaApi.obtener(
            api.obtenerTransacciones(
                idCuenta,
                idCategoria
            )
        ).sortedByDescending { it.fecha }
    }

    suspend fun obtenerTransaccion(
        id: Int
    ): TransaccionDto {

        return RespuestaApi.obtener(
            api.obtenerTransaccion(id)
        )
    }

    suspend fun obtenerCuentas(): List<CuentaDto> {

        return RespuestaApi.obtener(
            api.obtenerCuentas()
        )
    }

    suspend fun obtenerCategorias(): List<CategoriaDto> {

        return RespuestaApi.obtener(
            api.obtenerCategorias()
        )
    }

    suspend fun obtenerMonedas(): List<MonedaDto> {

        return RespuestaApi.obtener(
            api.obtenerMonedas()
        )
    }

    suspend fun guardarTransaccion(
        transaccion: TransaccionDto
    ) {

        require(
            transaccion.tipo in listOf("Ingreso", "Gasto")
        ) {
            "Este formulario solo permite ingresos y gastos."
        }

        require(transaccion.nombre.isNotBlank()) {
            "Introduce el nombre de la transacción."
        }

        require(
            transaccion.monto >= java.math.BigDecimal("0.01")
        ) {
            "El monto debe ser mayor que cero."
        }

        if (transaccion.idTransaccion != 0) {

            val existente = obtenerTransaccion(
                transaccion.idTransaccion
            )

            require(
                existente.tipo in listOf("Ingreso", "Gasto")
            ) {
                "Esta transacción debe editarse desde su módulo."
            }
        }

        val respuesta =
            if (transaccion.idTransaccion == 0) {

                api.registrarTransaccion(transaccion)

            } else {

                api.actualizarTransaccion(
                    transaccion.idTransaccion,
                    transaccion
                )
            }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarTransaccion(id: Int) {

        val transaccion = obtenerTransaccion(id)

        require(
            transaccion.tipo in listOf("Ingreso", "Gasto")
        ) {
            "Este movimiento debe eliminarse desde su módulo."
        }

        RespuestaApi.verificar(
            api.eliminarTransaccion(id)
        )
    }
}