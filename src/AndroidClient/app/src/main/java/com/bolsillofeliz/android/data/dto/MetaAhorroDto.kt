package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class MetaAhorroDto(
    val idMetaAhorro: Int = 0,
    val idUsuario: Int = 0,
    val idMoneda: Int = 0,
    val nombre: String = "",
    val montoObjetivo: BigDecimal = BigDecimal.ZERO,
    val fechaInicio: String = "",
    val fechaObjetivo: String? = null,
    val descripcion: String? = null,
    val estado: Boolean = true
)