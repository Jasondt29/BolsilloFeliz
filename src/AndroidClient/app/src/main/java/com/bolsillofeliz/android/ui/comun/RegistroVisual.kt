package com.bolsillofeliz.android.ui.comun

import com.bolsillofeliz.android.R

data class RegistroVisual(
    val titulo: String,
    val subtitulo: String = "",
    val valor: String = "",
    val detalle: String = "",
    val colorValor: Int = R.color.bf_green_dark,
    val permiteAcciones: Boolean = true,
    val progreso: Int? = null,
    val textoAccion: String? = null,
    val accion: (() -> Unit)? = null,
    val permiteEditar: Boolean = true,
    val permiteEliminar: Boolean = true
)