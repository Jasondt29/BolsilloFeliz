package com.bolsillofeliz.android.ui.comun

data class Opcion<T>(
    val valor: T,
    val texto: String
) {

    override fun toString(): String {
        return texto
    }
}