package com.bolsillofeliz.android.ui.presupuestos

import com.bolsillofeliz.android.R
import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.repository.PresupuestosRepository
import com.bolsillofeliz.android.ui.comun.*
import com.bolsillofeliz.android.utils.*
import java.math.BigDecimal
import java.time.LocalDate

class PresupuestosActivity :
    ListadoActivity<PresupuestoDto>() {

    private val repository =
        PresupuestosRepository()

    private var categorias =
        emptyList<CategoriaDto>()

    private var cuentas =
        emptyList<CuentaDto>()

    private var monedas =
        emptyList<MonedaDto>()

    private var transacciones =
        emptyList<TransaccionDto>()

    override val titulo = "Presupuestos"

    override val subtitulo =
        "Controla tus límites de gastos."

    override val textoNuevo =
        "+ Nuevo presupuesto"

    override suspend fun consultar():
            List<PresupuestoDto> {

        categorias = repository.obtenerCategorias()

        cuentas = repository.obtenerCuentas()

        monedas = repository.obtenerMonedas()

        transacciones =
            repository.obtenerTransacciones()

        return repository.obtenerPresupuestos()
    }

    override suspend fun guardar(
        registro: PresupuestoDto
    ) {

        repository.guardarPresupuesto(registro)
    }

    override suspend fun eliminar(
        registro: PresupuestoDto
    ) {

        repository.eliminarPresupuesto(
            registro.idPresupuesto
        )
    }

    private fun movimientos(
        registro: PresupuestoDto
    ): List<TransaccionDto> {

        return transacciones.filter {

            val fecha = it.fecha.take(10)

            it.tipo == "Gasto" &&
                    it.estado == "Completada" &&
                    it.idCategoria == registro.idCategoria &&
                    fecha >= registro.fechaInicio &&
                    fecha <= registro.fechaFin &&
                    (
                            registro.idCuenta == null ||
                                    it.idCuenta == registro.idCuenta
                            )
        }
    }

    override fun representar(
        registro: PresupuestoDto
    ): RegistroVisual {

        val gastos = movimientos(registro)

        val cuenta = cuentas.find {
            it.idCuenta == registro.idCuenta
        }

        val categoria = categorias.find {
            it.idCategoria == registro.idCategoria
        }

        val moneda = monedas.find {
            it.idMoneda == cuenta?.idMoneda
        }

        val simbolo = moneda?.simbolo.orEmpty()

        val monedasGastos = gastos.map {

            cuentas.find { c ->
                c.idCuenta == it.idCuenta
            }?.idMoneda

        }.distinct()

        val comparable =
            registro.idCuenta != null ||
                    monedasGastos.size <= 1

        val consumido = gastos.sumOf {
            it.monto
        }

        val disponible =
            registro.monto.subtract(consumido)

        val detalle = buildString {

            appendLine(
                "Categoría: ${categoria?.nombre ?: "Sin categoría"}"
            )

            appendLine(
                "Cuenta: ${cuenta?.nombre ?: "Todas las cuentas"}"
            )

            if (comparable) {

                appendLine(
                    "Consumido: ${
                        FormatoMoneda.formatear(
                            consumido,
                            simbolo
                        )
                    }"
                )

                appendLine(
                    "Disponible: ${
                        FormatoMoneda.formatear(
                            disponible,
                            simbolo
                        )
                    }"
                )

                appendLine(
                    "Utilizado: ${
                        CalculosFinancieros.formatearPorcentaje(
                            consumido,
                            registro.monto
                        )
                    }"
                )

            } else {

                appendLine(
                    "Existen gastos en diferentes monedas."
                )
            }

            append(
                "${FechaHelper.formatear(registro.fechaInicio)} - " +
                        FechaHelper.formatear(registro.fechaFin)
            )

            registro.descripcion?.let {

                append("\n$it")
            }
        }

        return RegistroVisual(
            titulo = registro.nombre,
            subtitulo =
                if (registro.estado) "Activo"
                else "Inactivo",
            valor = FormatoMoneda.formatear(
                registro.monto,
                simbolo
            ),
            detalle = detalle,
            colorValor =
                if (comparable &&
                    consumido > registro.monto
                ) R.color.bf_error
                else R.color.bf_navy,
            progreso =
                if (comparable) {
                    CalculosFinancieros.progreso(
                        consumido,
                        registro.monto
                    )
                } else null
        )
    }

    override fun mostrarFormulario(
        registro: PresupuestoDto?
    ) {

        if (categorias.isEmpty()) {

            mostrarError(
                IllegalStateException(
                    "Primero registra una categoría de gasto."
                )
            )

            return
        }

        val formulario = FormularioHelper(this)

        val nombre = formulario.campo(
            "Nombre",
            registro?.nombre.orEmpty(),
            maximo = 120
        )

        val opcionesCategorias = categorias.map {

            Opcion(it.idCategoria, it.nombre)
        }

        val categoria = formulario.selector(
            "Categoría",
            opcionesCategorias,
            opcionesCategorias.find {
                it.valor == registro?.idCategoria
            }
        )

        val opcionesCuentas = listOf(
            Opcion<Int?>(null, "Todas las cuentas")
        ) + cuentas.map {

            Opcion<Int?>(it.idCuenta, it.nombre)
        }

        val cuenta = formulario.selector(
            "Cuenta",
            opcionesCuentas,
            opcionesCuentas.find {
                it.valor == registro?.idCuenta
            }
        )

        val monto = formulario.campoMonto(
            "Monto presupuestado",
            registro?.monto
        )

        val hoy = LocalDate.now()

        val inicio = formulario.fecha(
            registro?.fechaInicio
                ?: hoy.withDayOfMonth(1).toString()
        )

        val fin = formulario.fecha(
            registro?.fechaFin
                ?: hoy.withDayOfMonth(
                    hoy.lengthOfMonth()
                ).toString()
        )

        val estado = formulario.selectorEstado(
            registro?.estado ?: true
        )

        val descripcion = formulario.campo(
            "Descripción",
            registro?.descripcion.orEmpty()
        )

        abrirFormulario(
            if (registro == null) {
                "Nuevo presupuesto"
            } else {
                "Editar presupuesto"
            },
            formulario
        ) {

            Validaciones.validarFechas(
                inicio(),
                fin()
            )

            PresupuestoDto(
                idPresupuesto =
                    registro?.idPresupuesto ?: 0,
                idCategoria =
                    requireNotNull(
                        categoria.idSeleccionado()
                    ) {
                        "Selecciona una categoría."
                    },
                idCuenta = cuenta.idSeleccionado(),
                nombre = Validaciones.textoObligatorio(
                    nombre.valor(),
                    "Introduce el nombre."
                ),
                monto = Validaciones.monto(
                    monto.valor()
                ),
                fechaInicio = inicio(),
                fechaFin = fin(),
                descripcion =
                    descripcion.valorOpcional(),
                estado =
                    estado.booleanoSeleccionado()
            )
        }
    }
}