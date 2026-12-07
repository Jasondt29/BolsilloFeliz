package com.bolsillofeliz.android.ui.notificaciones

import android.view.View
import android.widget.AdapterView
import android.widget.ArrayAdapter
import android.widget.Toast
import androidx.lifecycle.lifecycleScope
import com.bolsillofeliz.android.R
import com.bolsillofeliz.android.data.dto.NotificacionDto
import com.bolsillofeliz.android.data.repository.NotificacionesRepository
import com.bolsillofeliz.android.ui.comun.ListadoActivity
import com.bolsillofeliz.android.ui.comun.RegistroVisual
import com.bolsillofeliz.android.utils.FechaHelper
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.launch

class NotificacionesActivity :
    ListadoActivity<NotificacionDto>() {

    private val repository =
        NotificacionesRepository()

    override val titulo = "Notificaciones"

    override val subtitulo =
        "Consulta tus avisos y recordatorios."

    override val textoNuevo = ""

    override suspend fun consultar():
            List<NotificacionDto> {

        val lista =
            repository.obtenerNotificaciones()

        val pendientes = lista.count {
            !it.leida
        }

        binding.txtSubtitulo.text =
            "Tienes $pendientes notificaciones sin leer."

        return lista
    }

    override fun configurarExtras() {

        binding.btnNuevo.visibility = View.GONE

        binding.spFiltro.visibility = View.VISIBLE

        val opciones = listOf(
            "Todas las notificaciones",
            "Sin leer",
            "Leídas"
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
        lista: List<NotificacionDto>
    ): List<NotificacionDto> {

        return when (
            binding.spFiltro.selectedItemPosition
        ) {

            1 -> lista.filter {
                !it.leida
            }

            2 -> lista.filter {
                it.leida
            }

            else -> lista
        }
    }

    override suspend fun guardar(
        registro: NotificacionDto
    ) {

        repository.marcarComoLeida(
            registro.idNotificacion
        )
    }

    override suspend fun eliminar(
        registro: NotificacionDto
    ) {

        repository.eliminarNotificacion(
            registro.idNotificacion
        )
    }

    override fun representar(
        registro: NotificacionDto
    ): RegistroVisual {

        return RegistroVisual(
            titulo = registro.titulo,
            subtitulo = registro.tipo,
            valor =
                if (registro.leida) {
                    "Leída"
                } else {
                    "Sin leer"
                },
            detalle =
                "${registro.mensaje}\n\n" +
                        FechaHelper.formatear(
                            registro.fecha
                        ),
            colorValor =
                if (registro.leida) {
                    R.color.bf_text_secondary
                } else {
                    R.color.bf_green_dark
                },
            permiteEditar = false,
            permiteEliminar = true,
            textoAccion =
                if (!registro.leida) {
                    "Marcar como leída"
                } else {
                    null
                },
            accion =
                if (!registro.leida) {
                    {
                        marcarLeida(registro)
                    }
                } else {
                    null
                }
        )
    }

    override fun mostrarFormulario(
        registro: NotificacionDto?
    ) {
        // No se crean notificaciones manualmente.
    }

    private fun marcarLeida(
        registro: NotificacionDto
    ) {

        if (ocupado) return

        lifecycleScope.launch {

            mostrarCarga(true)

            binding.txtError.visibility = View.GONE

            try {

                guardar(registro)

                registros = consultar()

                aplicarFiltro()

                Toast.makeText(
                    this@NotificacionesActivity,
                    "Notificación leída.",
                    Toast.LENGTH_SHORT
                ).show()

            } catch (e: CancellationException) {

                throw e

            } catch (e: Exception) {

                mostrarError(e)

            } finally {

                mostrarCarga(false)
            }
        }
    }
}