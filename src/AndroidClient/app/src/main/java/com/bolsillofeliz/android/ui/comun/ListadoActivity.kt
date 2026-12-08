package com.bolsillofeliz.android.ui.comun

import android.os.Bundle
import android.view.View
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.lifecycle.lifecycleScope
import androidx.recyclerview.widget.LinearLayoutManager
import com.bolsillofeliz.android.R
import com.bolsillofeliz.android.databinding.ActivityListadoBinding
import com.bolsillofeliz.android.navigation.Navegacion
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.utils.InsetsHelper
import com.google.android.material.dialog.MaterialAlertDialogBuilder
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.launch

abstract class ListadoActivity<T> : AppCompatActivity() {

    protected lateinit var binding: ActivityListadoBinding

    private lateinit var adapter: RegistroAdapter<T>

    protected var registros: List<T> = emptyList()

    protected var ocupado = false

    protected abstract val titulo: String

    protected abstract val subtitulo: String

    protected abstract val textoNuevo: String

    protected abstract suspend fun consultar(): List<T>

    protected abstract suspend fun guardar(registro: T)

    protected abstract suspend fun eliminar(registro: T)

    protected abstract fun representar(
        registro: T
    ): RegistroVisual

    protected abstract fun mostrarFormulario(
        registro: T?
    )

    protected open fun configurarExtras() {}

    protected open fun filtrar(
        lista: List<T>
    ): List<T> = lista

    override fun onCreate(savedInstanceState: Bundle?) {

        super.onCreate(savedInstanceState)

        if (!Navegacion.verificarSesion(this)) {
            return
        }

        enableEdgeToEdge()

        binding = ActivityListadoBinding.inflate(
            layoutInflater
        )

        setContentView(binding.root)

        InsetsHelper.aplicar(this, binding.root)

        binding.toolbar.title = titulo

        binding.txtTitulo.text = titulo

        binding.txtSubtitulo.text = subtitulo

        binding.btnNuevo.text = textoNuevo

        binding.toolbar.setNavigationOnClickListener {

            finish()
        }

        binding.toolbar.menu.add("Actualizar")
            .setIcon(R.drawable.ic_actualizar)
            .setShowAsAction(
                android.view.MenuItem.SHOW_AS_ACTION_ALWAYS
            )

        binding.toolbar.setOnMenuItemClickListener {

            cargar()

            true
        }

        adapter = RegistroAdapter(
            representar = { representar(it) },
            alEditar = {
                if (!ocupado) mostrarFormulario(it)
            },
            alEliminar = {
                if (!ocupado) confirmarEliminar(it)
            }
        )

        binding.rvRegistros.layoutManager =
            LinearLayoutManager(this)

        binding.rvRegistros.adapter = adapter

        binding.btnNuevo.setOnClickListener {

            if (!ocupado) mostrarFormulario(null)
        }

        configurarExtras()

        cargar()
    }

    override fun onResume() {

        super.onResume()

        if (!isFinishing) {

            Navegacion.verificarSesion(this)
        }
    }

    protected fun cargar() {

        if (ocupado) return

        lifecycleScope.launch {

            mostrarCarga(true)

            binding.txtError.visibility = View.GONE

            try {

                actualizarListado()

            } catch (e: CancellationException) {

                throw e

            } catch (e: Exception) {

                mostrarError(e)

            } finally {

                mostrarCarga(false)
            }
        }
    }

    private suspend fun actualizarListado() {

        registros = consultar()

        aplicarFiltro()
    }

    protected fun aplicarFiltro() {

        val lista = filtrar(registros)

        adapter.actualizar(lista)

        binding.txtVacio.visibility =
            if (lista.isEmpty()) {
                View.VISIBLE
            } else {
                View.GONE
            }
    }

    protected fun abrirFormulario(
        tituloFormulario: String,
        formulario: FormularioHelper,
        obtenerRegistro: () -> T
    ) {

        val dialogo = MaterialAlertDialogBuilder(this)
            .setTitle(tituloFormulario)
            .setView(formulario.vista)
            .setNegativeButton("Cancelar", null)
            .setPositiveButton("Guardar", null)
            .create()

        dialogo.setOnShowListener {

            val botonGuardar = dialogo.getButton(
                android.content.DialogInterface.BUTTON_POSITIVE
            )

            val botonCancelar = dialogo.getButton(
                android.content.DialogInterface.BUTTON_NEGATIVE
            )

            botonGuardar.setOnClickListener {

                if (ocupado) return@setOnClickListener

                val registro = try {

                    obtenerRegistro()

                } catch (e: Exception) {

                    Toast.makeText(
                        this,
                        e.message ?: "Revisa los datos.",
                        Toast.LENGTH_LONG
                    ).show()

                    return@setOnClickListener
                }

                lifecycleScope.launch {

                    mostrarCarga(true)

                    botonGuardar.isEnabled = false
                    botonCancelar.isEnabled = false

                    dialogo.setCancelable(false)

                    try {

                        guardar(registro)

                        dialogo.dismiss()

                        Toast.makeText(
                            this@ListadoActivity,
                            "Registro guardado correctamente.",
                            Toast.LENGTH_SHORT
                        ).show()

                        actualizarListado()

                    } catch (e: CancellationException) {

                        throw e

                    } catch (e: Exception) {

                        if (!SessionManager.sesionIniciada()) {

                            dialogo.dismiss()

                            Navegacion.irLogin(
                                this@ListadoActivity
                            )

                        } else if (dialogo.isShowing) {

                            Toast.makeText(
                                this@ListadoActivity,
                                e.message ?: "No se pudo guardar.",
                                Toast.LENGTH_LONG
                            ).show()

                        } else {

                            mostrarError(e)
                        }

                    } finally {

                        mostrarCarga(false)

                        botonGuardar.isEnabled = true
                        botonCancelar.isEnabled = true

                        dialogo.setCancelable(true)
                    }
                }
            }
        }

        dialogo.show()
    }

    private fun confirmarEliminar(registro: T) {

        MaterialAlertDialogBuilder(this)
            .setTitle("Eliminar registro")
            .setMessage(
                "¿Deseas eliminar ${
                    representar(registro).titulo
                }?"
            )
            .setNegativeButton("Cancelar", null)
            .setPositiveButton("Eliminar") { _, _ ->

                ejecutarEliminacion(registro)
            }
            .show()
    }

    private fun ejecutarEliminacion(registro: T) {

        if (ocupado) return

        lifecycleScope.launch {

            mostrarCarga(true)

            binding.txtError.visibility = View.GONE

            try {

                eliminar(registro)

                Toast.makeText(
                    this@ListadoActivity,
                    "Registro eliminado.",
                    Toast.LENGTH_SHORT
                ).show()

                actualizarListado()

            } catch (e: CancellationException) {

                throw e

            } catch (e: Exception) {

                mostrarError(e)

            } finally {

                mostrarCarga(false)
            }
        }
    }

    protected fun mostrarCarga(cargando: Boolean) {

        ocupado = cargando

        binding.progreso.visibility =
            if (cargando) View.VISIBLE else View.GONE

        binding.btnNuevo.isEnabled = !cargando
    }

    protected fun mostrarError(e: Exception) {

        if (!SessionManager.sesionIniciada()) {

            Navegacion.irLogin(this)

            return
        }

        binding.txtError.text =
            e.message ?: "Ocurrió un error."

        binding.txtError.visibility = View.VISIBLE
    }
}