package com.bolsillofeliz.android.utils

import java.math.BigDecimal
import java.time.LocalDate

object Validaciones {

    private val montoMaximo =
        BigDecimal("922337203685477")

    fun textoObligatorio(
        valor: String,
        mensaje: String
    ): String {

        val texto = valor.trim()

        require(texto.isNotBlank()) {

            mensaje
        }

        return texto
    }

    fun monto(
        valor: String,
        mensaje: String = "Introduce un monto válido."
    ): BigDecimal {

        val numero = valor.trim()
            .replace(',', '.')
            .toBigDecimalOrNull()

        require(
            numero != null &&
                numero >= BigDecimal("0.01") &&
                numero <= montoMaximo
        ) {

            mensaje
        }

        return numero
    }

    fun montoOpcional(
        valor: String
    ): BigDecimal? {

        if (valor.isBlank()) {

            return null
        }

        return monto(valor)
    }

    fun validarFechas(
        inicio: String,
        fin: String?
    ) {

        val fechaInicio = LocalDate.parse(inicio)

        if (!fin.isNullOrBlank()) {

            val fechaFin = LocalDate.parse(fin)

            require(
                !fechaFin.isBefore(fechaInicio)
            ) {

                "La fecha final no puede ser anterior a la inicial."
            }
        }
    }
}