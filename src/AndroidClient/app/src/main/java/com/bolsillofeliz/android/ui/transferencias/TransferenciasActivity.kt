package com.bolsillofeliz.android.ui.transferencias

import android.text.InputType
import android.view.View
import android.widget.AdapterView
import android.widget.ArrayAdapter
import android.widget.Toast
import com.bolsillofeliz.android.R
import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.repository.TransferenciasRepository
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.ui.comun.*
import com.bolsillofeliz.android.utils.EstadosMovimiento
import com.bolsillofeliz.android.utils.FechaHelper
import com.bolsillofeliz.android.utils.FormatoMoneda
import java.math.BigDecimal

class TransferenciasActivity :
    ListadoActivity<TransferenciaCompletaDto>() {

    private val repository =
        TransferenciasRepository()

    private var cuentas: List<CuentaDto> =
        emptyList()

    private var monedas: List<MonedaDto> =
        emptyList()

    override val titulo = "Transferencias"

    override val subtitulo =
        "Mueve dinero entre tus cuentas."

    override val textoNuevo =
        "+ Nueva transferencia"

    override suspend fun consultar():
            List<TransferenciaCompletaDto> {

        cuentas = repository.obtenerCuentas()

        monedas = repository.obtenerMonedas()

        return repository.obtenerTransferencias()
    }

    override suspend fun guardar(
        registro: TransferenciaCompletaDto
    ) {

        repository.guardarTransferencia(registro)
    }

    override suspend fun eliminar(
        registro: TransferenciaCompletaDto
    ) {

        repository.eliminarTransferencia(
            registro.idTransferencia
        )
    }

    override fun configurarExtras() {

        binding.spFiltro.visibility = View.VISIBLE

        val opciones = listOf(
            "Todas las transferencias",
            "Completadas",
            "Pendientes",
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
        lista: List<TransferenciaCompletaDto>
    ): List<TransferenciaCompletaDto> {

        return when (
            binding.spFiltro.selectedItemPosition
        ) {

            1 -> lista.filter {
                it.estado == "Completada"
            }

            2 -> lista.filter {
                it.estado == "Pendiente"
            }

            3 -> lista.filter {
                it.estado == "Anulada"
            }

            else -> lista
        }
    }

    override fun representar(
        registro: TransferenciaCompletaDto
    ): RegistroVisual {

        val origen = cuentas.find {

            it.idCuenta == registro.idCuentaOrigen
        }

        val destino = cuentas.find {

            it.idCuenta == registro.idCuentaDestino
        }

        val moneda = monedas.find {

            it.idMoneda == origen?.idMoneda
        }

        val detalles = listOfNotNull(

            "Fecha: ${
                FechaHelper.formatear(registro.fecha)
            }",

            registro.descripcion
                ?.takeIf { it.isNotBlank() }

        ).joinToString("\n")

        return RegistroVisual(
            titulo =
                "${origen?.nombre ?: "Origen"} → " +
                        "${destino?.nombre ?: "Destino"}",
            subtitulo = registro.estado,
            valor = FormatoMoneda.formatear(
                registro.monto,
                moneda?.simbolo.orEmpty()
            ),
            detalle = detalles,
            colorValor = R.color.bf_navy
        )
    }

    override fun mostrarFormulario(
        registro: TransferenciaCompletaDto?
    ) {

        val cuentasCompatibles = cuentas.filter { cuenta ->

            cuentas.any {

                it.idCuenta != cuenta.idCuenta &&
                        it.idMoneda == cuenta.idMoneda
            }
        }

        if (cuentasCompatibles.size < 2) {

            Toast.makeText(
                this,
                "Necesitas dos cuentas de la misma moneda.",
                Toast.LENGTH_LONG
            ).show()

            return
        }

        val formulario = FormularioHelper(this)

        fun crearOpcion(
            cuenta: CuentaDto
        ): Opcion<Int> {

            val moneda = monedas.find {

                it.idMoneda == cuenta.idMoneda
            }

            return Opcion(
                cuenta.idCuenta,
                "${cuenta.nombre} (${moneda?.codigo.orEmpty()})"
            )
        }

        val opcionesOrigen =
            cuentasCompatibles.map {

                crearOpcion(it)
            }

        val origen = formulario.selector(
            etiqueta = "Cuenta de origen",
            opciones = opcionesOrigen,
            seleccionado = opcionesOrigen.find {

                it.valor == registro?.idCuentaOrigen
            }
        )

        val destino = formulario.selector(
            etiqueta = "Cuenta de destino",
            opciones = emptyList<Opcion<Int>>()
        )

        fun cargarDestinos(
            idOrigen: Int?,
            idDestino: Int?
        ) {

            val cuentaOrigen = cuentas.find {

                it.idCuenta == idOrigen
            }

            val opciones = cuentas.filter {

                it.idCuenta != idOrigen &&
                        it.idMoneda == cuentaOrigen?.idMoneda

            }.map {

                crearOpcion(it)
            }

            formulario.actualizarOpciones(
                destino,
                opciones,
                opciones.find {
                    it.valor == idDestino
                }
            )
        }

        val idOrigenInicial =
            (origen.selectedItem as? Opcion<*>)
                ?.valor as? Int

        cargarDestinos(
            idOrigenInicial,
            registro?.idCuentaDestino
        )

        var origenAnterior = idOrigenInicial

        origen.onItemSelectedListener =
            object : AdapterView.OnItemSelectedListener {

                override fun onItemSelected(
                    parent: AdapterView<*>?,
                    view: View?,
                    position: Int,
                    id: Long
                ) {

                    val idSeleccionado =
                        opcionesOrigen[position].valor

                    if (idSeleccionado != origenAnterior) {

                        cargarDestinos(
                            idSeleccionado,
                            null
                        )

                        origenAnterior = idSeleccionado
                    }
                }

                override fun onNothingSelected(
                    parent: AdapterView<*>?
                ) {}
            }

        val monto = formulario.campo(
            etiqueta = "Monto",
            valor = registro?.monto
                ?.toPlainString().orEmpty(),
            tipo = InputType.TYPE_CLASS_NUMBER or
                    InputType.TYPE_NUMBER_FLAG_DECIMAL,
            maximo = 18
        )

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
                    "Nueva transferencia"
                } else {
                    "Editar transferencia"
                },
            formulario = formulario
        ) {

            val idOrigen =
                (origen.selectedItem as? Opcion<*>)
                    ?.valor as? Int

            val idDestino =
                (destino.selectedItem as? Opcion<*>)
                    ?.valor as? Int

            val montoValor =
                monto.text.toString()
                    .trim()
                    .replace(',', '.')
                    .toBigDecimalOrNull()

            require(
                idOrigen != null &&
                        idDestino != null
            ) {

                "Selecciona las dos cuentas."
            }

            require(idOrigen != idDestino) {

                "Las cuentas deben ser diferentes."
            }

            require(
                montoValor != null &&
                        montoValor >= BigDecimal("0.01") &&
                        montoValor <= BigDecimal("922337203685477")
            ) {

                "Introduce un monto válido."
            }

            TransferenciaCompletaDto(
                idTransferencia =
                    registro?.idTransferencia ?: 0,
                idTransaccion =
                    registro?.idTransaccion ?: 0,
                idUsuario =
                    SessionManager.obtenerIdUsuario(),
                idCuentaOrigen = idOrigen,
                idCuentaDestino = idDestino,
                monto = montoValor,
                fecha = FechaHelper.paraApi(fecha()),
                estado = estado.selectedItem.toString(),
                descripcion =
                    descripcion.text.toString()
                        .trim().ifBlank { null }
            )
        }
    }
}