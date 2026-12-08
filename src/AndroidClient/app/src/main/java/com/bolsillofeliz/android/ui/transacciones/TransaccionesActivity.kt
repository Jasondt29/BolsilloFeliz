package com.bolsillofeliz.android.ui.transacciones

import android.text.InputType
import android.view.View
import android.widget.AdapterView
import android.widget.ArrayAdapter
import android.widget.Toast
import com.bolsillofeliz.android.R
import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.repository.TransaccionesRepository
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.ui.comun.*
import com.bolsillofeliz.android.utils.EstadosMovimiento
import com.bolsillofeliz.android.utils.FechaHelper
import com.bolsillofeliz.android.utils.FormatoMoneda
import java.math.BigDecimal

class TransaccionesActivity :
    ListadoActivity<TransaccionDto>() {

    private val repository = TransaccionesRepository()

    private var cuentas: List<CuentaDto> = emptyList()

    private var categorias: List<CategoriaDto> = emptyList()

    private var monedas: List<MonedaDto> = emptyList()

    private val tipos = listOf(
        "Ingreso",
        "Gasto"
    )

    override val titulo = "Transacciones"

    override val subtitulo =
        "Controla tus ingresos y gastos."

    override val textoNuevo = "+ Nueva transacción"

    override suspend fun consultar():
            List<TransaccionDto> {

        cuentas = repository.obtenerCuentas()

        categorias = repository.obtenerCategorias()

        monedas = repository.obtenerMonedas()

        return repository.obtenerTransacciones()
    }

    override suspend fun guardar(
        registro: TransaccionDto
    ) {

        repository.guardarTransaccion(registro)
    }

    override suspend fun eliminar(
        registro: TransaccionDto
    ) {

        repository.eliminarTransaccion(
            registro.idTransaccion
        )
    }

    override fun configurarExtras() {

        binding.spFiltro.visibility = View.VISIBLE

        val opciones = listOf(
            "Todas las transacciones",
            "Ingresos",
            "Gastos",
            "Pendientes",
            "Completadas",
            "Anuladas"
        )

        binding.spFiltro.adapter = ArrayAdapter(
            this,
            android.R.layout.simple_spinner_dropdown_item,
            opciones
        )

        binding.spFiltro.onItemSelectedListener =
            object : AdapterView.OnItemSelectedListener {

                override fun onItemSelected(
                    parent: AdapterView<*>?,
                    view: View?,
                    position: Int,
                    id: Long
                ) {

                    aplicarFiltro()
                }

                override fun onNothingSelected(
                    parent: AdapterView<*>?
                ) {}
            }
    }

    override fun filtrar(
        lista: List<TransaccionDto>
    ): List<TransaccionDto> {

        return when (
            binding.spFiltro.selectedItemPosition
        ) {

            1 -> lista.filter {
                it.tipo == "Ingreso"
            }

            2 -> lista.filter {
                it.tipo == "Gasto"
            }

            3 -> lista.filter {
                it.estado == "Pendiente"
            }

            4 -> lista.filter {
                it.estado == "Completada"
            }

            5 -> lista.filter {
                it.estado == "Anulada"
            }

            else -> lista
        }
    }

    override fun representar(
        registro: TransaccionDto
    ): RegistroVisual {

        val cuenta = cuentas.find {

            it.idCuenta == registro.idCuenta
        }

        val categoria = categorias.find {

            it.idCategoria == registro.idCategoria
        }

        val moneda = monedas.find {

            it.idMoneda == cuenta?.idMoneda
        }

        val esIngreso = registro.tipo == "Ingreso"

        val esGasto = registro.tipo == "Gasto"

        val signo = when {

            esIngreso -> "+ "

            esGasto -> "- "

            else -> ""
        }

        val color = when {

            esIngreso -> R.color.bf_green_dark

            esGasto -> R.color.bf_error

            else -> R.color.bf_navy
        }

        val detalles = listOfNotNull(

            "Fecha: ${
                FechaHelper.formatear(registro.fecha)
            }",

            cuenta?.nombre?.let {
                "Cuenta: $it"
            },

            categoria?.nombre?.let {
                "Categoría: $it"
            },

            registro.descripcion
                ?.takeIf { it.isNotBlank() }

        ).joinToString("\n")

        return RegistroVisual(
            titulo = registro.nombre,
            subtitulo =
                "${registro.tipo} · ${registro.estado}",
            valor = signo + FormatoMoneda.formatear(
                registro.monto.abs(),
                moneda?.simbolo.orEmpty()
            ),
            detalle = detalles,
            colorValor = color,
            permiteAcciones = esIngreso || esGasto
        )
    }

    override fun mostrarFormulario(
        registro: TransaccionDto?
    ) {

        if (
            registro != null &&
            registro.tipo !in tipos
        ) {

            Toast.makeText(
                this,
                "Edita este movimiento desde su módulo.",
                Toast.LENGTH_LONG
            ).show()

            return
        }

        if (cuentas.isEmpty()) {

            Toast.makeText(
                this,
                "Primero debes registrar una cuenta.",
                Toast.LENGTH_LONG
            ).show()

            return
        }

        val formulario = FormularioHelper(this)

        val nombre = formulario.campo(
            etiqueta = "Nombre",
            valor = registro?.nombre.orEmpty(),
            maximo = 120
        )

        val tipo = formulario.selector(
            etiqueta = "Tipo de transacción",
            opciones = tipos,
            seleccionado = registro?.tipo ?: "Gasto"
        )

        val monto = formulario.campo(
            etiqueta = "Monto",
            valor = registro?.monto
                ?.toPlainString().orEmpty(),
            tipo = InputType.TYPE_CLASS_NUMBER or
                    InputType.TYPE_NUMBER_FLAG_DECIMAL,
            maximo = 18
        )

        val opcionesCuentas = cuentas.map { cuenta ->

            val moneda = monedas.find {

                it.idMoneda == cuenta.idMoneda
            }

            Opcion(
                cuenta.idCuenta,
                "${cuenta.nombre} (${moneda?.codigo.orEmpty()})"
            )
        }

        val cuenta = formulario.selector(
            etiqueta = "Cuenta",
            opciones = opcionesCuentas,
            seleccionado = opcionesCuentas.find {
                it.valor == registro?.idCuenta
            }
        )

        val categoria = formulario.selector(
            etiqueta = "Categoría",
            opciones = emptyList<Opcion<Int?>>()
        )

        fun cargarCategorias(
            tipoSeleccionado: String,
            idSeleccionado: Int?
        ) {

            val opciones = listOf(
                Opcion<Int?>(null, "Sin categoría")
            ) + categorias.filter {

                it.tipo == (
                        tipoSeleccionado == "Ingreso"
                        )

            }.map {

                Opcion<Int?>(
                    it.idCategoria,
                    it.nombre
                )
            }

            formulario.actualizarOpciones(
                categoria,
                opciones,
                opciones.find {
                    it.valor == idSeleccionado
                }
            )
        }

        cargarCategorias(
            registro?.tipo ?: "Gasto",
            registro?.idCategoria
        )

        var tipoAnterior =
            registro?.tipo ?: "Gasto"

        tipo.onItemSelectedListener =
            object : AdapterView.OnItemSelectedListener {

                override fun onItemSelected(
                    parent: AdapterView<*>?,
                    view: View?,
                    position: Int,
                    id: Long
                ) {

                    val seleccionado =
                        tipos[position]

                    if (seleccionado != tipoAnterior) {

                        cargarCategorias(
                            seleccionado,
                            null
                        )

                        tipoAnterior = seleccionado
                    }
                }

                override fun onNothingSelected(
                    parent: AdapterView<*>?
                ) {}
            }

        val fecha = formulario.fecha(
            registro?.fecha ?: FechaHelper.hoy()
        )

        val estado = formulario.selector(
            etiqueta = "Estado",
            opciones = EstadosMovimiento.lista,
            seleccionado = registro?.estado
                ?: EstadosMovimiento.COMPLETADA
        )

        val descripcion = formulario.campo(
            etiqueta = "Descripción",
            valor = registro?.descripcion.orEmpty(),
            tipo = InputType.TYPE_CLASS_TEXT or
                    InputType.TYPE_TEXT_FLAG_MULTI_LINE,
            maximo = 250
        )

        abrirFormulario(
            tituloFormulario =
                if (registro == null) {
                    "Nueva transacción"
                } else {
                    "Editar transacción"
                },
            formulario = formulario
        ) {

            val nombreValor =
                nombre.text.toString().trim()

            val montoValor =
                monto.text.toString()
                    .trim()
                    .replace(',', '.')
                    .toBigDecimalOrNull()

            require(nombreValor.isNotBlank()) {

                "Introduce el nombre."
            }

            require(
                montoValor != null &&
                        montoValor >= BigDecimal("0.01") &&
                        montoValor <= BigDecimal("922337203685477")
            ) {

                "Introduce un monto válido."
            }

            val idCuenta =
                (cuenta.selectedItem as? Opcion<*>)
                    ?.valor as? Int

            val idCategoria =
                (categoria.selectedItem as? Opcion<*>)
                    ?.valor as? Int

            require(idCuenta != null) {

                "Selecciona una cuenta."
            }

            val tipoValor =
                tipo.selectedItem.toString()

            require(
                idCategoria == null ||
                        categorias.any {
                            it.idCategoria == idCategoria &&
                                    it.tipo == (tipoValor == "Ingreso")
                        }
            ) {

                "Selecciona una categoría válida."
            }

            TransaccionDto(
                idTransaccion =
                    registro?.idTransaccion ?: 0,
                idUsuario =
                    SessionManager.obtenerIdUsuario(),
                idCuenta = idCuenta,
                idCategoria = idCategoria,
                nombre = nombreValor,
                monto = montoValor,
                tipo = tipoValor,
                fecha = FechaHelper.paraApi(fecha()),
                estado = estado.selectedItem.toString(),
                descripcion =
                    descripcion.text.toString()
                        .trim().ifBlank { null }
            )
        }
    }
}