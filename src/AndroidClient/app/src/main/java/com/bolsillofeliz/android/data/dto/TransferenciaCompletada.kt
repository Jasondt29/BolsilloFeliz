package com.bolsillofeliz.android.data.dto

import java.math.BigDecimal

data class TransferenciaCompletaDto(
    val idTransferencia: Int = 0,
    val idTransaccion: Int = 0,
    val idUsuario: Int = 0,
    val idCuentaOrigen: Int = 0,
    val idCuentaDestino: Int = 0,
    val monto: BigDecimal = BigDecimal.ZERO,
    val fecha: String = "",
    val descripcion: String? = null,
    val estado: String = "Completada"
)