package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class DetallesDeudaDto(
    val idDetalleDeuda: Int = 0,
    val idUsuario: Int = 0,
    val idDeuda: Int = 0,
    val idTransaccion: Int = 0,
    val montoPagado: BigDecimal = BigDecimal.ZERO,
    val fechaPago: String = "",
    val descripcion: String? = null
)