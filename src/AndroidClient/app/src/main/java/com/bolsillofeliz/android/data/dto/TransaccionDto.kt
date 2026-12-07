package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class TransaccionDto(
    val idTransaccion: Int = 0,
    val idUsuario: Int = 0,
    val idCuenta: Int? = null,
    val idCategoria: Int? = null,
    val nombre: String = "",
    val monto: BigDecimal = BigDecimal.ZERO,
    val tipo: String = "Gasto",
    val fecha: String = "",
    val descripcion: String? = null,
    val estado: String = "Completada"
)