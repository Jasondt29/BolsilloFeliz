package com.bolsillofeliz.android.data.dto

data class ErrorDto(
    val codigo: String? = null,
    val mensaje: String? = null,
    val title: String? = null,
    val errors: Map<String, List<String>>? = null
)