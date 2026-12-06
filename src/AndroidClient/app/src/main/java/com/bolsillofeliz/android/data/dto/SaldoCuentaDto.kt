package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class SaldoCuentaDto(
    val idCuenta: Int,
    val nombre: String,
    val tipo: String,
    val codigoMoneda: String,
    val simboloMoneda: String,
    val saldo: BigDecimal
)