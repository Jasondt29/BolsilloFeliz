package com.bolsillofeliz.android.data.dto

data class CategoriaDto(
    val idCategoria: Int = 0,
    val idUsuario: Int = 0,
    val nombre: String = "",
    val tipo: Boolean = false,
    val descripcion: String? = null
)