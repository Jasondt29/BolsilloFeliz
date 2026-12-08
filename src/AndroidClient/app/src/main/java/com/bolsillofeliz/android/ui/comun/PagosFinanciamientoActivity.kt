package com.bolsillofeliz.android.ui.comun

import com.bolsillofeliz.android.data.dto.TransaccionDto
import com.bolsillofeliz.android.data.repository.FinanciamientoRepository
import com.bolsillofeliz.android.utils.*

class PagosFinanciamientoActivity :
    ListadoActivity<PagoFinanciamiento>() {

    private val esDeuda: Boolean
        get() = intent.getBooleanExtra(
            "esDeuda",
            true
        )

    private val idFinanciamiento: Int
        get() = intent.getIntExtra(
            "idFinanciamiento",
            0
        )

    private val repository by lazy {

        FinanciamientoRepository(esDeuda)
    }

    private var financiamiento:
            Financiamiento? = null

    private var todosPagos =
        emptyList<PagoFinanciamiento>()

    private var transacciones =
        emptyList<TransaccionDto>()

    override val titulo: String
        get() = if (esDeuda) {
            "Pagos de deuda"
        } else {
            "Abonos de préstamo"
        }

    override val subtitulo =
        "Historial de movimientos asociados."

    override val textoNuevo =
        "+ Asociar movimiento"

    override suspend fun consultar():
            List<PagoFinanciamiento> {

        financiamiento =
            repository.obtenerRegistros().find {

                it.id == idFinanciamiento
            }

        todosPagos = repository.obtenerPagos()

        transacciones =
            repository.obtenerTransacciones()

        binding.txtSubtitulo.text =
            financiamiento?.nombre.orEmpty()

        return todosPagos.filter {

            it.idFinanciamiento ==
                    idFinanciamiento
        }
    }

    override suspend fun guardar(
        registro: PagoFinanciamiento
    ) {

        repository.guardarPago(registro)
    }

    override suspend fun eliminar(
        registro: PagoFinanciamiento
    ) {

        repository.eliminarPago(registro.id)
    }

    override fun representar(
        registro: PagoFinanciamiento
    ): RegistroVisual {

        return RegistroVisual(
            titulo =
                if (esDeuda) "Pago de deuda"
                else "Abono recibido",
            subtitulo =
                FechaHelper.formatear(registro.fecha),
            valor = FormatoMoneda.formatear(
                registro.monto
            ),
            detalle = listOfNotNull(
                "Transacción #${registro.idTransaccion}",
                registro.descripcion
            ).joinToString("\n")
        )
    }

    override fun mostrarFormulario(
        registro: PagoFinanciamiento?
    ) {

        val actual = financiamiento ?: return

        val tipo = if (esDeuda) {

            "Pago de deuda"

        } else {

            "Abono de prestamo"
        }

        val utilizadas = todosPagos.filter {

            it.id != registro?.id

        }.map {

            it.idTransaccion

        }.toSet()

        val disponibles = transacciones.filter {

            it.tipo == tipo &&
                    it.estado == "Completada" &&
                    it.idTransaccion !in utilizadas
        }

        if (disponibles.isEmpty()) {

            mostrarError(
                IllegalStateException(
                    "No hay movimientos disponibles para asociar."
                )
            )

            return
        }

        val formulario = FormularioHelper(this)

        val opciones = disponibles.map {

            Opcion(
                it.idTransaccion,
                "${it.nombre} - ${
                    FormatoMoneda.formatear(it.monto)
                }"
            )
        }

        val transaccion = formulario.selector(
            "Transacción",
            opciones,
            opciones.find {

                it.valor == registro?.idTransaccion
            }
        )

        val descripcion = formulario.campo(
            "Descripción",
            registro?.descripcion.orEmpty()
        )

        abrirFormulario(
            if (registro == null) {
                "Asociar movimiento"
            } else {
                "Editar movimiento asociado"
            },
            formulario
        ) {

            val movimiento = requireNotNull(
                disponibles.find {

                    it.idTransaccion ==
                            transaccion.idSeleccionado()
                }
            ) {

                "Selecciona una transacción."
            }

            val otrosPagos = todosPagos.filter {

                it.idFinanciamiento ==
                        idFinanciamiento &&
                        it.id != registro?.id

            }.sumOf { it.monto }

            require(
                otrosPagos + movimiento.monto <=
                        actual.montoOriginal
            ) {

                "El pago supera el monto pendiente."
            }

            PagoFinanciamiento(
                id = registro?.id ?: 0,
                idFinanciamiento = idFinanciamiento,
                idTransaccion =
                    movimiento.idTransaccion,
                monto = movimiento.monto,
                fecha = movimiento.fecha,
                descripcion =
                    descripcion.valorOpcional()
            )
        }
    }
}