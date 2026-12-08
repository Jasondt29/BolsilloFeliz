package com.bolsillofeliz.android.data.dto

data class EntidadDto(
    val idEntidad: Int = 0,
    val idUsuario: Int = 0,
    val nombre: String = "",
    val tipoEntidad: String = "",
    val identificacion: String? = null,
    val telefono: String? = null,
    val email: String? = null,
    val direccion: String? = null
)