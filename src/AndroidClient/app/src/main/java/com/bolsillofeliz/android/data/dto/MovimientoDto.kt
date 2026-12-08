package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class MovimientoDto(
    val idTransaccion: Int,
    val nombre: String,
    val tipo: String,
    val monto: BigDecimal,
    val fecha: String,
    val estado: String,
    val cuenta: String?,
    val esIngreso: Boolean
)