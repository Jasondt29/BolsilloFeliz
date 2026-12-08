package com.bolsillofeliz.android.views

import android.content.Context
import android.graphics.Canvas
import android.graphics.Paint
import android.graphics.RectF
import android.util.AttributeSet
import android.view.View
import androidx.core.content.ContextCompat
import com.bolsillofeliz.android.R
import com.bolsillofeliz.android.data.dto.ResumenSemanalDto
import java.text.DecimalFormat

class GraficoSemanalView @JvmOverloads constructor(
    context: Context,
    attrs: AttributeSet? = null,
    defStyleAttr: Int = 0
) : View(context, attrs, defStyleAttr) {

    private var semanas: List<ResumenSemanalDto> =
        emptyList()

    private val pintura = Paint(
        Paint.ANTI_ALIAS_FLAG
    )

    private val formato = DecimalFormat("#,##0.##")

    private val colorIngresos = ContextCompat.getColor(
        context,
        R.color.bf_green
    )

    private val colorGastos = ContextCompat.getColor(
        context,
        R.color.bf_pink
    )

    private val colorTexto = ContextCompat.getColor(
        context,
        R.color.bf_text_secondary
    )

    private val colorLinea = ContextCompat.getColor(
        context,
        R.color.bf_border
    )

    fun actualizarDatos(
        datos: List<ResumenSemanalDto>
    ) {

        semanas = datos.sortedBy { it.inicio }
            .takeLast(8)

        contentDescription = if (semanas.isEmpty()) {
            "No hay movimientos semanales."
        } else {
            semanas.joinToString(". ") {
                "Semana ${it.inicio.take(10)}, " +
                        "ingresos ${it.ingresos}, " +
                        "gastos ${it.gastos}"
            }
        }

        invalidate()
    }

    override fun onDraw(canvas: Canvas) {

        super.onDraw(canvas)

        if (semanas.isEmpty()) {

            pintura.color = colorTexto
            pintura.textSize = sp(14f)
            pintura.textAlign = Paint.Align.CENTER

            canvas.drawText(
                "No hay movimientos semanales",
                width / 2f,
                height / 2f,
                pintura
            )

            return
        }

        val maximo = semanas.maxOf {

            maxOf(
                it.ingresos.abs().toDouble(),
                it.gastos.abs().toDouble()
            )
        }.coerceAtLeast(1.0)

        val izquierda = dp(58f)
        val derecha = width - dp(8f)
        val superior = dp(20f)
        val inferior = height - dp(35f)

        val alto = inferior - superior
        val ancho = derecha - izquierda

        if (alto <= 0f || ancho <= 0f) {
            return
        }

        pintura.textSize = sp(10f)
        pintura.strokeWidth = dp(1f)

        // Líneas horizontales y valores.

        for (i in 0..4) {

            val y = inferior - alto * i / 4f
            val valor = maximo * i / 4.0

            pintura.color = colorLinea

            canvas.drawLine(
                izquierda,
                y,
                derecha,
                y,
                pintura
            )

            pintura.color = colorTexto
            pintura.textAlign = Paint.Align.RIGHT

            canvas.drawText(
                formato.format(valor),
                izquierda - dp(5f),
                y + dp(4f),
                pintura
            )
        }

        val espacio = ancho / semanas.size
        val anchoBarra = espacio * 0.30f

        semanas.forEachIndexed { indice, semana ->

            val centro = izquierda +
                    espacio * indice + espacio / 2f

            val altoIngreso = (
                    semana.ingresos.abs().toDouble() /
                            maximo * alto
                    ).toFloat()

            val altoGasto = (
                    semana.gastos.abs().toDouble() /
                            maximo * alto
                    ).toFloat()

            // Barra de ingresos.

            pintura.color = colorIngresos

            canvas.drawRoundRect(
                RectF(
                    centro - anchoBarra - dp(1f),
                    inferior - altoIngreso,
                    centro - dp(1f),
                    inferior
                ),
                dp(3f),
                dp(3f),
                pintura
            )

            // Barra de gastos.

            pintura.color = colorGastos

            canvas.drawRoundRect(
                RectF(
                    centro + dp(1f),
                    inferior - altoGasto,
                    centro + anchoBarra + dp(1f),
                    inferior
                ),
                dp(3f),
                dp(3f),
                pintura
            )

            // Fecha de la semana.

            pintura.color = colorTexto
            pintura.textAlign = Paint.Align.CENTER
            pintura.textSize = sp(9f)

            canvas.drawText(
                formatearFecha(semana.inicio),
                centro,
                inferior + dp(18f),
                pintura
            )
        }
    }

    private fun formatearFecha(
        fecha: String
    ): String {

        val partes = fecha.take(10).split("-")

        return if (partes.size == 3) {

            "${partes[2]}/${partes[1]}"

        } else {

            fecha.take(5)
        }
    }

    private fun dp(valor: Float): Float {

        return valor *
                resources.displayMetrics.density
    }

    private fun sp(valor: Float): Float {

        return android.util.TypedValue.applyDimension(
            android.util.TypedValue.COMPLEX_UNIT_SP,
            valor,
            resources.displayMetrics
        )
    }
}