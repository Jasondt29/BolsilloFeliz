package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class DeudaDto(
    val idDeuda: Int = 0,
    val idUsuario: Int = 0,
    val idEntidad: Int = 0,
    val idTransaccionDesembolso: Int? = null,
    val nombre: String = "",
    val montoOriginal: BigDecimal = BigDecimal.ZERO,
    val fechaDeuda: String = "",
    val fechaVencimiento: String? = null,
    val cuotaMensual: BigDecimal? = null,
    val estado: String = "Activa",
    val descripcion: String? = null
)