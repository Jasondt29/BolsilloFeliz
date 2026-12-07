package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class AporteAhorroDto(
    val idAporteAhorro: Int = 0,
    val idUsuario: Int = 0,
    val idMetaAhorro: Int = 0,
    val idCuenta: Int? = null,
    val monto: BigDecimal = BigDecimal.ZERO,
    val fecha: String = "",
    val nota: String? = null
)