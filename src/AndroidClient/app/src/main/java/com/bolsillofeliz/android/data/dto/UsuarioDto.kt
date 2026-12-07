package com.bolsillofeliz.android.data.dto

data class UsuarioDto(
    val idUsuario: Int = 0,
    val idRol: Int = 0,
    val nombres: String,
    val apellidos: String,
    val email: String,
    val password: String? = null,
    val fechaRegistro: String? = null,
    val estado: Boolean = true
)