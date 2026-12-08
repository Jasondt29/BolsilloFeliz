package com.bolsillofeliz.android.ui.comun

import android.text.InputType
import android.widget.Spinner
import com.bolsillofeliz.android.utils.FechaHelper
import com.google.android.material.textfield.TextInputEditText
import java.math.BigDecimal

fun TextInputEditText.valor(): String =
    text.toString().trim()

fun TextInputEditText.valorOpcional(): String? =
    valor().ifBlank { null }

fun Spinner.idSeleccionado(): Int? =
    (selectedItem as? Opcion<*>)?.valor as? Int

fun Spinner.booleanoSeleccionado(): Boolean =
    (selectedItem as? Opcion<*>)?.valor as? Boolean
        ?: true

fun FormularioHelper.campoMonto(
    etiqueta: String,
    monto: BigDecimal? = null
): TextInputEditText {

    return campo(
        etiqueta = etiqueta,
        valor = monto?.toPlainString().orEmpty(),
        tipo = InputType.TYPE_CLASS_NUMBER or
                InputType.TYPE_NUMBER_FLAG_DECIMAL,
        maximo = 18
    )
}

fun FormularioHelper.selectorEstado(
    activo: Boolean = true
): Spinner {

    val opciones = listOf(
        Opcion(true, "Activo"),
        Opcion(false, "Inactivo")
    )

    return selector(
        etiqueta = "Estado",
        opciones = opciones,
        seleccionado = opciones.find {
            it.valor == activo
        }
    )
}

fun FormularioHelper.fechaOpcional(
    etiqueta: String,
    valorInicial: String? = null
): () -> String? {

    val opciones = listOf(
        Opcion(false, "Sin fecha"),
        Opcion(true, "Establecer fecha")
    )

    val selector = selector(
        etiqueta = etiqueta,
        opciones = opciones,
        seleccionado = opciones.find {
            it.valor == (valorInicial != null)
        }
    )

    val obtenerFecha = fecha(
        valorInicial ?: FechaHelper.hoy()
    )

    return {

        if (selector.booleanoSeleccionado()) {
            obtenerFecha()
        } else {
            null
        }
    }
}