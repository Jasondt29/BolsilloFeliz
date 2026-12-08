package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class PresupuestoDto(
    val idPresupuesto: Int = 0,
    val idUsuario: Int = 0,
    val idCategoria: Int = 0,
    val idCuenta: Int? = null,
    val nombre: String = "",
    val monto: BigDecimal = BigDecimal.ZERO,
    val fechaInicio: String = "",
    val fechaFin: String = "",
    val descripcion: String? = null,
    val estado: Boolean = true
)