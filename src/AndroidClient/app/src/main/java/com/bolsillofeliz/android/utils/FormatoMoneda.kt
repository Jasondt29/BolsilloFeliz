package com.bolsillofeliz.android.utils

import java.math.BigDecimal
import java.text.NumberFormat
import java.util.Locale

object FormatoMoneda {

    fun formatear(
        monto: BigDecimal,
        simbolo: String = ""
    ): String {

        val formato = NumberFormat.getNumberInstance(
            Locale.forLanguageTag("es-DO")
        )

        formato.minimumFractionDigits = 2
        formato.maximumFractionDigits = 2

        return "$simbolo ${formato.format(monto)}".trim()
    }
}