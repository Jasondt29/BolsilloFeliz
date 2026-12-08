package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.utils.RespuestaApi
import java.math.BigDecimal
import java.time.LocalDate

class MetasAhorroRepository {

    private val api = ApiClient.api

    suspend fun obtenerMetas():
        List<MetaAhorroDto> {

        return RespuestaApi.obtener(
            api.obtenerMetasAhorro()
        ).sortedByDescending { it.fechaInicio }
    }

    suspend fun obtenerMeta(
        id: Int
    ): MetaAhorroDto {

        return RespuestaApi.obtener(
            api.obtenerMetaAhorro(id)
        )
    }

    suspend fun obtenerMonedas():
        List<MonedaDto> {

        return RespuestaApi.obtener(
            api.obtenerMonedas()
        )
    }

    suspend fun obtenerCuentas():
        List<CuentaDto> {

        return RespuestaApi.obtener(
            api.obtenerCuentas()
        )
    }

    suspend fun obtenerAportes():
        List<AporteAhorroDto> {

        return RespuestaApi.obtener(
            api.obtenerAportesAhorro()
        ).sortedByDescending { it.fecha }
    }

    suspend fun obtenerAportesMeta(
        idMeta: Int
    ): List<AporteAhorroDto> {

        return obtenerAportes().filter {

            it.idMetaAhorro == idMeta
        }
    }

    suspend fun guardarMeta(
        meta: MetaAhorroDto
    ) {

        require(meta.nombre.isNotBlank()) {

            "Introduce el nombre de la meta."
        }

        require(meta.idMoneda > 0) {

            "Selecciona una moneda."
        }

        require(
            meta.montoObjetivo >= BigDecimal("0.01")
        ) {

            "El monto objetivo debe ser mayor que cero."
        }

        val inicio = LocalDate.parse(
            meta.fechaInicio
        )

        meta.fechaObjetivo?.let {

            require(
                !LocalDate.parse(it).isBefore(inicio)
            ) {

                "La fecha objetivo no puede ser anterior a la inicial."
            }
        }

        val respuesta =
            if (meta.idMetaAhorro == 0) {

                api.registrarMetaAhorro(meta)

            } else {

                api.actualizarMetaAhorro(
                    meta.idMetaAhorro,
                    meta
                )
            }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarMeta(id: Int) {

        RespuestaApi.verificar(
            api.eliminarMetaAhorro(id)
        )
    }

    suspend fun guardarAporte(
        aporte: AporteAhorroDto
    ) {

        require(aporte.idMetaAhorro > 0) {

            "Selecciona una meta de ahorro."
        }

        require(
            aporte.monto >= BigDecimal("0.01")
        ) {

            "El monto del aporte debe ser mayor que cero."
        }

        val meta = obtenerMeta(
            aporte.idMetaAhorro
        )

        aporte.idCuenta?.let { idCuenta ->

            val cuenta = obtenerCuentas().find {

                it.idCuenta == idCuenta
            }

            require(cuenta != null) {

                "La cuenta seleccionada no existe."
            }

            require(
                cuenta.idMoneda == meta.idMoneda
            ) {

                "La cuenta y la meta deben tener la misma moneda."
            }
        }

        LocalDate.parse(aporte.fecha)

        val respuesta =
            if (aporte.idAporteAhorro == 0) {

                api.registrarAporteAhorro(aporte)

            } else {

                api.actualizarAporteAhorro(
                    aporte.idAporteAhorro,
                    aporte
                )
            }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarAporte(id: Int) {

        RespuestaApi.verificar(
            api.eliminarAporteAhorro(id)
        )
    }
}