package com.bolsillofeliz.android.utils

import android.app.DatePickerDialog
import android.content.Context
import java.time.LocalDate
import java.time.format.DateTimeFormatter

object FechaHelper {

    private val formatoVisible =
        DateTimeFormatter.ofPattern("dd/MM/yyyy")

    fun hoy(): String {

        return LocalDate.now().toString()
    }

    fun paraApi(fecha: String): String {

        return "${LocalDate.parse(fecha.take(10))}T00:00:00"
    }

    fun formatear(fecha: String): String {

        return try {

            LocalDate.parse(fecha.take(10))
                .format(formatoVisible)

        } catch (e: Exception) {

            fecha
        }
    }

    fun seleccionar(
        context: Context,
        fechaActual: String,
        alSeleccionar: (String) -> Unit
    ) {

        val fecha = try {

            LocalDate.parse(fechaActual.take(10))

        } catch (e: Exception) {

            LocalDate.now()
        }

        DatePickerDialog(
            context,
            { _, anio, mes, dia ->

                val seleccionada = LocalDate.of(
                    anio,
                    mes + 1,
                    dia
                )

                alSeleccionar(
                    seleccionada.toString()
                )
            },
            fecha.year,
            fecha.monthValue - 1,
            fecha.dayOfMonth
        ).show()
    }
}