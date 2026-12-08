package com.bolsillofeliz.android.ui.comun

import android.content.Context
import android.text.InputFilter
import android.text.InputType
import android.widget.ArrayAdapter
import android.widget.LinearLayout
import android.widget.ScrollView
import android.widget.Spinner
import android.widget.TextView
import com.google.android.material.button.MaterialButton
import com.google.android.material.textfield.TextInputEditText
import com.google.android.material.textfield.TextInputLayout
import com.bolsillofeliz.android.utils.FechaHelper

class FormularioHelper(
    private val context: Context
) {

    private val contenedor = LinearLayout(context).apply {

        orientation = LinearLayout.VERTICAL

        setPadding(
            dp(24),
            dp(12),
            dp(24),
            dp(16)
        )
    }

    val vista = ScrollView(context).apply {

        isFillViewport = true

        addView(contenedor)
    }

    fun campo(
        etiqueta: String,
        valor: String = "",
        tipo: Int = InputType.TYPE_CLASS_TEXT,
        maximo: Int = 250
    ): TextInputEditText {

        val layout = TextInputLayout(context).apply {

            hint = etiqueta

            boxBackgroundMode =
                TextInputLayout.BOX_BACKGROUND_OUTLINE

            layoutParams = parametros()
        }

        val entrada = TextInputEditText(layout.context).apply {

            inputType = tipo

            filters = arrayOf(
                InputFilter.LengthFilter(maximo)
            )

            setText(valor)

            layoutParams = LinearLayout.LayoutParams(
                LinearLayout.LayoutParams.MATCH_PARENT,
                LinearLayout.LayoutParams.WRAP_CONTENT
            )
        }

        layout.addView(entrada)

        contenedor.addView(layout)

        return entrada
    }

    fun <T> selector(
        etiqueta: String,
        opciones: List<T>,
        seleccionado: T? = null
    ): Spinner {

        contenedor.addView(
            TextView(context).apply {

                text = etiqueta

                layoutParams = parametros()
            }
        )

        val spinner = Spinner(context)

        actualizarOpciones(
            spinner,
            opciones,
            seleccionado
        )

        contenedor.addView(
            spinner,
            LinearLayout.LayoutParams(
                LinearLayout.LayoutParams.MATCH_PARENT,
                dp(48)
            )
        )

        return spinner
    }

    fun <T> actualizarOpciones(
        spinner: Spinner,
        opciones: List<T>,
        seleccionado: T? = null
    ) {

        val adapter = ArrayAdapter(
            context,
            android.R.layout.simple_spinner_item,
            opciones
        )

        adapter.setDropDownViewResource(
            android.R.layout.simple_spinner_dropdown_item
        )

        spinner.adapter = adapter

        val indice = opciones.indexOf(seleccionado)

        if (indice >= 0) {

            spinner.setSelection(indice)
        }
    }

    fun fecha(
        valorInicial: String = FechaHelper.hoy()
    ): () -> String {

        var fechaSeleccionada =
            valorInicial.take(10)

        val boton = MaterialButton(context).apply {

            text = "Fecha: ${
                FechaHelper.formatear(fechaSeleccionada)
            }"

            isAllCaps = false

            layoutParams = parametros()
        }

        boton.setOnClickListener {

            FechaHelper.seleccionar(
                context,
                fechaSeleccionada
            ) { nuevaFecha ->

                fechaSeleccionada = nuevaFecha

                boton.text = "Fecha: ${
                    FechaHelper.formatear(nuevaFecha)
                }"
            }
        }

        contenedor.addView(boton)

        return { fechaSeleccionada }
    }

    private fun parametros():
            LinearLayout.LayoutParams {

        return LinearLayout.LayoutParams(
            LinearLayout.LayoutParams.MATCH_PARENT,
            LinearLayout.LayoutParams.WRAP_CONTENT
        ).apply {

            topMargin = dp(12)
        }
    }

    private fun dp(valor: Int): Int {

        return (
                valor * context.resources.displayMetrics.density
                ).toInt()
    }
}