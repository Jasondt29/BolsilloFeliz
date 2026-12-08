package com.bolsillofeliz.android.utils

import java.math.BigDecimal
import java.math.RoundingMode

object CalculosFinancieros {

    fun porcentaje(
        actual: BigDecimal,
        objetivo: BigDecimal
    ): BigDecimal {

        if (objetivo <= BigDecimal.ZERO) {

            return BigDecimal.ZERO
        }

        return actual
            .multiply(BigDecimal("100"))
            .divide(
                objetivo,
                2,
                RoundingMode.HALF_UP
            )
    }

    fun pendiente(
        total: BigDecimal,
        pagado: BigDecimal
    ): BigDecimal {

        return total.subtract(pagado)
            .max(BigDecimal.ZERO)
    }

    fun progreso(
        actual: BigDecimal,
        objetivo: BigDecimal
    ): Int {

        return porcentaje(actual, objetivo)
            .coerceIn(
                BigDecimal.ZERO,
                BigDecimal("100")
            )
            .toInt()
    }

    fun formatearPorcentaje(
        actual: BigDecimal,
        objetivo: BigDecimal
    ): String {

        return porcentaje(actual, objetivo)
            .stripTrailingZeros()
            .toPlainString() + "%"
    }
}