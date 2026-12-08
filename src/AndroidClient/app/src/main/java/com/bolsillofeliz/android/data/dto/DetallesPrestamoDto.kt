package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class DetallesPrestamoDto(
    val idDetallePrestamo: Int = 0,
    val idUsuario: Int = 0,
    val idPrestamo: Int = 0,
    val idTransaccion: Int = 0,
    val montoPagado: BigDecimal = BigDecimal.ZERO,
    val fechaPago: String = "",
    val descripcion: String? = null
)