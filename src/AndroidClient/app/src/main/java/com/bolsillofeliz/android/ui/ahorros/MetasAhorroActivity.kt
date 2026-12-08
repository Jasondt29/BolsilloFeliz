package com.bolsillofeliz.android.ui.ahorros

import android.content.Intent
import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.data.repository.MetasAhorroRepository
import com.bolsillofeliz.android.ui.comun.*
import com.bolsillofeliz.android.utils.*

class MetasAhorroActivity :
    ListadoActivity<MetaAhorroDto>() {

    private val repository =
        MetasAhorroRepository()

    private var monedas =
        emptyList<MonedaDto>()

    private var aportes =
        emptyList<AporteAhorroDto>()

    override val titulo = "Metas de ahorro"

    override val subtitulo =
        "Organiza tus objetivos financieros."

    override val textoNuevo = "+ Nueva meta"

    override suspend fun consultar():
            List<MetaAhorroDto> {

        monedas = repository.obtenerMonedas()

        aportes = repository.obtenerAportes()

        return repository.obtenerMetas()
    }

    override fun onResume() {

        super.onResume()

        if (!isFinishing) {
            cargar()
        }
    }

    override suspend fun guardar(
        registro: MetaAhorroDto
    ) {

        repository.guardarMeta(registro)
    }

    override suspend fun eliminar(
        registro: MetaAhorroDto
    ) {

        repository.eliminarMeta(
            registro.idMetaAhorro
        )
    }

    override fun representar(
        registro: MetaAhorroDto
    ): RegistroVisual {

        val ahorrado = aportes.filter {

            it.idMetaAhorro == registro.idMetaAhorro

        }.sumOf { it.monto }

        val moneda = monedas.find {

            it.idMoneda == registro.idMoneda
        }

        val simbolo = moneda?.simbolo.orEmpty()

        val pendiente =
            CalculosFinancieros.pendiente(
                registro.montoObjetivo,
                ahorrado
            )

        val detalle = buildString {

            appendLine(
                "Objetivo: ${
                    FormatoMoneda.formatear(
                        registro.montoObjetivo,
                        simbolo
                    )
                }"
            )

            appendLine(
                "Pendiente: ${
                    FormatoMoneda.formatear(
                        pendiente,
                        simbolo
                    )
                }"
            )

            appendLine(
                "Progreso: ${
                    CalculosFinancieros.formatearPorcentaje(
                        ahorrado,
                        registro.montoObjetivo
                    )
                }"
            )

            registro.fechaObjetivo?.let {

                appendLine(
                    "Fecha objetivo: ${
                        FechaHelper.formatear(it)
                    }"
                )
            }

            append(registro.descripcion.orEmpty())
        }

        return RegistroVisual(
            titulo = registro.nombre,
            subtitulo =
                if (registro.estado) "Activa"
                else "Inactiva",
            valor = FormatoMoneda.formatear(
                ahorrado,
                simbolo
            ),
            detalle = detalle,
            progreso =
                CalculosFinancieros.progreso(
                    ahorrado,
                    registro.montoObjetivo
                ),
            textoAccion = "Gestionar aportes",
            accion = {

                if (!ocupado) {

                    startActivity(
                        Intent(
                            this,
                            AportesAhorroActivity::class.java
                        ).putExtra(
                            "idMeta",
                            registro.idMetaAhorro
                        )
                    )
                }
            }
        )
    }

    override fun mostrarFormulario(
        registro: MetaAhorroDto?
    ) {

        val formulario = FormularioHelper(this)

        val nombre = formulario.campo(
            "Nombre",
            registro?.nombre.orEmpty(),
            maximo = 120
        )

        val opciones = monedas.filter {

            it.activa ||
                    it.idMoneda == registro?.idMoneda

        }.map {

            Opcion(
                it.idMoneda,
                "${it.codigo} - ${it.nombre}"
            )
        }

        val moneda = formulario.selector(
            "Moneda",
            opciones,
            opciones.find {
                it.valor == registro?.idMoneda
            }
        )

        val monto = formulario.campoMonto(
            "Monto objetivo",
            registro?.montoObjetivo
        )

        val inicio = formulario.fecha(
            registro?.fechaInicio
                ?: FechaHelper.hoy()
        )

        val objetivo = formulario.fechaOpcional(
            "Fecha objetivo",
            registro?.fechaObjetivo
        )

        val descripcion = formulario.campo(
            "Descripción",
            registro?.descripcion.orEmpty()
        )

        val estado = formulario.selectorEstado(
            registro?.estado ?: true
        )

        abrirFormulario(
            if (registro == null) {
                "Nueva meta"
            } else {
                "Editar meta"
            },
            formulario
        ) {

            val idMoneda = requireNotNull(
                moneda.idSeleccionado()
            ) {
                "Selecciona una moneda."
            }

            require(
                registro == null ||
                        registro.idMoneda == idMoneda ||
                        aportes.none {
                            it.idMetaAhorro ==
                                    registro.idMetaAhorro
                        }
            ) {
                "No puedes cambiar la moneda de una meta con aportes."
            }

            Validaciones.validarFechas(
                inicio(),
                objetivo()
            )

            MetaAhorroDto(
                idMetaAhorro =
                    registro?.idMetaAhorro ?: 0,
                idMoneda = idMoneda,
                nombre =
                    Validaciones.textoObligatorio(
                        nombre.valor(),
                        "Introduce el nombre."
                    ),
                montoObjetivo =
                    Validaciones.monto(monto.valor()),
                fechaInicio = inicio(),
                fechaObjetivo = objetivo(),
                descripcion =
                    descripcion.valorOpcional(),
                estado =
                    estado.booleanoSeleccionado()
            )
        }
    }
}