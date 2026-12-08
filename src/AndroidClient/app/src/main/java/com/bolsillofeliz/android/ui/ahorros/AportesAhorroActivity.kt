package com.bolsillofeliz.android.ui.ahorros

import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.repository.MetasAhorroRepository
import com.bolsillofeliz.android.ui.comun.*
import com.bolsillofeliz.android.utils.*

class AportesAhorroActivity :
    ListadoActivity<AporteAhorroDto>() {

    private val repository =
        MetasAhorroRepository()

    private val idMeta: Int
        get() = intent.getIntExtra("idMeta", 0)

    private var meta: MetaAhorroDto? = null

    private var cuentas =
        emptyList<CuentaDto>()

    private var monedas =
        emptyList<MonedaDto>()

    override val titulo = "Aportes de ahorro"

    override val subtitulo =
        "Historial de aportes de la meta."

    override val textoNuevo = "+ Nuevo aporte"

    override suspend fun consultar():
            List<AporteAhorroDto> {

        meta = repository.obtenerMeta(idMeta)

        cuentas = repository.obtenerCuentas()

        monedas = repository.obtenerMonedas()

        binding.txtSubtitulo.text =
            meta?.nombre.orEmpty()

        return repository.obtenerAportesMeta(
            idMeta
        )
    }

    override suspend fun guardar(
        registro: AporteAhorroDto
    ) {

        repository.guardarAporte(registro)
    }

    override suspend fun eliminar(
        registro: AporteAhorroDto
    ) {

        repository.eliminarAporte(
            registro.idAporteAhorro
        )
    }

    override fun representar(
        registro: AporteAhorroDto
    ): RegistroVisual {

        val cuenta = cuentas.find {

            it.idCuenta == registro.idCuenta
        }

        val moneda = monedas.find {

            it.idMoneda == meta?.idMoneda
        }

        return RegistroVisual(
            titulo = "Aporte de ahorro",
            subtitulo =
                FechaHelper.formatear(registro.fecha),
            valor = FormatoMoneda.formatear(
                registro.monto,
                moneda?.simbolo.orEmpty()
            ),
            detalle = listOfNotNull(
                "Cuenta: ${cuenta?.nombre ?: "Sin cuenta"}",
                registro.nota
            ).joinToString("\n")
        )
    }

    override fun mostrarFormulario(
        registro: AporteAhorroDto?
    ) {

        val metaActual = meta ?: return

        val formulario = FormularioHelper(this)

        val opciones = listOf(
            Opcion<Int?>(null, "Sin cuenta")
        ) + cuentas.filter {

            it.idMoneda == metaActual.idMoneda

        }.map {

            Opcion<Int?>(
                it.idCuenta,
                it.nombre
            )
        }

        val cuenta = formulario.selector(
            "Cuenta",
            opciones,
            opciones.find {
                it.valor == registro?.idCuenta
            }
        )

        val monto = formulario.campoMonto(
            "Monto del aporte",
            registro?.monto
        )

        val fecha = formulario.fecha(
            registro?.fecha ?: FechaHelper.hoy()
        )

        val nota = formulario.campo(
            "Nota",
            registro?.nota.orEmpty()
        )

        abrirFormulario(
            if (registro == null) {
                "Nuevo aporte"
            } else {
                "Editar aporte"
            },
            formulario
        ) {

            AporteAhorroDto(
                idAporteAhorro =
                    registro?.idAporteAhorro ?: 0,
                idMetaAhorro = idMeta,
                idCuenta = cuenta.idSeleccionado(),
                monto =
                    Validaciones.monto(monto.valor()),
                fecha = fecha(),
                nota = nota.valorOpcional()
            )
        }
    }
}