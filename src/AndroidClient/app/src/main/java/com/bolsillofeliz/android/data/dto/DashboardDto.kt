package com.bolsillofeliz.android.data.dto

data class DashboardDto(
    val saldos: List<SaldoCuentaDto> = emptyList(),
    val proximas: List<MovimientoDto> = emptyList(),
    val ultimas: List<MovimientoDto> = emptyList(),
    val semanas: List<ResumenSemanalDto> = emptyList()
)