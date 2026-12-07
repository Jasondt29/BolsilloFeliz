package com.bolsillofeliz.android.data.dto

data class MonedaDto(
    val idMoneda: Int = 0,
    val codigo: String = "",
    val nombre: String = "",
    val simbolo: String = "",
    val activa: Boolean = true
) {
    override fun toString(): String {
        return "$codigo - $nombre"
    }
}