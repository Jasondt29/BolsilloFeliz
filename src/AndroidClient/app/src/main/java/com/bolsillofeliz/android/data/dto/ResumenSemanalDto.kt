package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class ResumenSemanalDto(
    val inicio: String,
    val ingresos: BigDecimal,
    val gastos: BigDecimal
)