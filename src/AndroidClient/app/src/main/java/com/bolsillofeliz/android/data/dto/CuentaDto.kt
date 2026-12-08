package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class CuentaDto(
    val idCuenta: Int = 0,
    val idUsuario: Int = 0,
    val idMoneda: Int = 0,
    val nombre: String = "",
    val tipo: String = "Efectivo",
    val saldoInicial: BigDecimal = BigDecimal.ZERO,
    val descripcion: String? = null
)