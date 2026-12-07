package com.bolsillofeliz.android.data.dto

data class NotificacionDto(
    val idNotificacion: Int = 0,
    val idUsuario: Int = 0,
    val titulo: String = "",
    val mensaje: String = "",
    val tipo: String = "",
    val fecha: String = "",
    val leida: Boolean = false
)