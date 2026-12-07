package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class PrestamoDto(
    val idPrestamo: Int = 0,
    val idUsuario: Int = 0,
    val idEntidad: Int = 0,
    val idTransaccionDesembolso: Int? = null,
    val nombre: String = "",
    val montoOriginal: BigDecimal = BigDecimal.ZERO,
    val fechaPrestamo: String = "",
    val fechaVencimiento: String? = null,
    val cuotaMensual: BigDecimal? = null,
    val estado: String = "Activo",
    val descripcion: String? = null
)