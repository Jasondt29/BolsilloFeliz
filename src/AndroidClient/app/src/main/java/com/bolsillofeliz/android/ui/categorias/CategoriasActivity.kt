package com.bolsillofeliz.android.ui.categorias

import android.os.Bundle
import android.view.View
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.lifecycle.lifecycleScope
import androidx.recyclerview.widget.LinearLayoutManager
import com.bolsillofeliz.android.R
import com.bolsillofeliz.android.data.dto.CategoriaDto
import com.bolsillofeliz.android.data.repository.CategoriasRepository
import com.bolsillofeliz.android.databinding.ActivityCategoriasBinding
import com.bolsillofeliz.android.databinding.DialogCategoriaBinding
import com.bolsillofeliz.android.navigation.Navegacion
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.utils.InsetsHelper
import com.google.android.material.dialog.MaterialAlertDialogBuilder
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.launch

class CategoriasActivity : AppCompatActivity() {

    private lateinit var binding: ActivityCategoriasBinding

    private lateinit var adapter: CategoriasAdapter

    private val repository = CategoriasRepository()

    private var categorias: List<CategoriaDto> =
        emptyList()

    private var ocupado = false

    override fun onCreate(savedInstanceState: Bundle?) {

        super.onCreate(savedInstanceState)

        if (!Navegacion.verificarSesion(this)) {
            return
        }

        enableEdgeToEdge()

        binding = ActivityCategoriasBinding.inflate(
            layoutInflater
        )

        setContentView(binding.root)

        InsetsHelper.aplicar(this, binding.root)

        configurarToolbar()
        configurarRecyclerView()
        configurarEventos()

        cargarCategorias()
    }

    override fun onResume() {

        super.onResume()

        if (!isFinishing) {
            Navegacion.verificarSesion(this)
        }
    }

    private fun configurarToolbar() {

        binding.toolbar.setNavigationOnClickListener {
            finish()
        }

        binding.toolbar.menu.add("Actualizar")
            .setIcon(R.drawable.ic_actualizar)
            .setShowAsAction(
                android.view.MenuItem.SHOW_AS_ACTION_ALWAYS
            )

        binding.toolbar.setOnMenuItemClickListener {

            cargarCategorias()

            true
        }
    }

    private fun configurarRecyclerView() {

        adapter = CategoriasAdapter(
            alEditar = {
                if (!ocupado) mostrarFormulario(it)
            },
            alEliminar = {
                if (!ocupado) confirmarEliminar(it)
            }
        )

        binding.rvCategorias.layoutManager =
            LinearLayoutManager(this)

        binding.rvCategorias.adapter = adapter
    }

    private fun configurarEventos() {

        binding.btnNuevaCategoria.setOnClickListener {

            if (!ocupado) {
                mostrarFormulario()
            }
        }

        binding.grupoFiltro.addOnButtonCheckedListener {
                _, _, marcado ->

            if (marcado) {
                aplicarFiltro()
            }
        }

        binding.grupoFiltro.check(R.id.btnTodas)
    }

    private fun cargarCategorias() {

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

        categorias = repository.obtenerCategorias()

        aplicarFiltro()
    }

    private fun aplicarFiltro() {

        val filtradas = when (
            binding.grupoFiltro.checkedButtonId
        ) {

            R.id.btnIngresos -> {

                categorias.filter { it.tipo }
            }

            R.id.btnGastos -> {

                categorias.filter { !it.tipo }
            }

            else -> categorias
        }

        adapter.actualizar(filtradas)

        binding.txtVacio.visibility =
            if (filtradas.isEmpty()) {
                View.VISIBLE
            } else {
                View.GONE
            }
    }

    private fun mostrarFormulario(
        categoria: CategoriaDto? = null
    ) {

        val formulario = DialogCategoriaBinding.inflate(
            layoutInflater
        )

        if (categoria != null) {

            formulario.txtNombre.setText(
                categoria.nombre
            )

            formulario.txtDescripcion.setText(
                categoria.descripcion.orEmpty()
            )

            formulario.grupoTipo.check(
                if (categoria.tipo) {
                    R.id.rbIngreso
                } else {
                    R.id.rbGasto
                }
            )

        } else {

            formulario.grupoTipo.check(
                if (
                    binding.grupoFiltro.checkedButtonId ==
                    R.id.btnIngresos
                ) {
                    R.id.rbIngreso
                } else {
                    R.id.rbGasto
                }
            )
        }

        val dialogo = MaterialAlertDialogBuilder(this)
            .setTitle(
                if (categoria == null) {
                    "Nueva categoría"
                } else {
                    "Editar categoría"
                }
            )
            .setView(formulario.root)
            .setNegativeButton("Cancelar", null)
            .setPositiveButton("Guardar", null)
            .create()

        dialogo.setOnShowListener {

            val boton = dialogo.getButton(
                android.content.DialogInterface.BUTTON_POSITIVE
            )

            boton.setOnClickListener {

                if (ocupado) return@setOnClickListener

                formulario.tilNombre.error = null

                formulario.txtError.visibility = View.GONE

                val nombre = formulario.txtNombre.text
                    .toString().trim()

                if (nombre.isBlank()) {

                    formulario.tilNombre.error =
                        "Introduce el nombre."

                    return@setOnClickListener
                }

                val dto = CategoriaDto(
                    idCategoria =
                        categoria?.idCategoria ?: 0,
                    idUsuario =
                        SessionManager.obtenerIdUsuario(),
                    nombre = nombre,
                    tipo =
                        formulario.grupoTipo.checkedRadioButtonId ==
                                R.id.rbIngreso,
                    descripcion =
                        formulario.txtDescripcion.text
                            .toString().trim()
                            .ifBlank { null }
                )

                lifecycleScope.launch {

                    mostrarCarga(true)

                    boton.isEnabled = false

                    dialogo.setCancelable(false)

                    dialogo.getButton(
                        android.content.DialogInterface.BUTTON_NEGATIVE
                    ).isEnabled = false

                    try {

                        repository.guardarCategoria(dto)

                        dialogo.dismiss()

                        Toast.makeText(
                            this@CategoriasActivity,
                            "Categoría guardada correctamente.",
                            Toast.LENGTH_SHORT
                        ).show()

                        binding.grupoFiltro.check(
                            R.id.btnTodas
                        )

                        actualizarListado()

                    } catch (e: CancellationException) {

                        throw e

                    } catch (e: Exception) {

                        if (!SessionManager.sesionIniciada()) {

                            dialogo.dismiss()

                            Navegacion.irLogin(
                                this@CategoriasActivity
                            )

                        } else if (dialogo.isShowing) {

                            formulario.txtError.text =
                                e.message ?: "Ocurrió un error."

                            formulario.txtError.visibility =
                                View.VISIBLE

                        } else {

                            mostrarError(e)
                        }

                    } finally {

                        mostrarCarga(false)

                        boton.isEnabled = true

                        dialogo.setCancelable(true)

                        dialogo.getButton(
                            android.content.DialogInterface.BUTTON_NEGATIVE
                        ).isEnabled = true
                    }
                }
            }
        }

        dialogo.show()
    }

    private fun confirmarEliminar(
        categoria: CategoriaDto
    ) {

        MaterialAlertDialogBuilder(this)
            .setTitle("Eliminar categoría")
            .setMessage(
                "¿Deseas eliminar ${categoria.nombre}?"
            )
            .setNegativeButton("Cancelar", null)
            .setPositiveButton("Eliminar") { _, _ ->

                eliminarCategoria(categoria)
            }
            .show()
    }

    private fun eliminarCategoria(
        categoria: CategoriaDto
    ) {

        if (ocupado) return

        lifecycleScope.launch {

            mostrarCarga(true)

            binding.txtError.visibility = View.GONE

            try {

                repository.eliminarCategoria(
                    categoria.idCategoria
                )

                Toast.makeText(
                    this@CategoriasActivity,
                    "Categoría eliminada.",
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

    private fun mostrarCarga(cargando: Boolean) {

        ocupado = cargando

        binding.progresoCategorias.visibility =
            if (cargando) View.VISIBLE else View.GONE

        binding.btnNuevaCategoria.isEnabled = !cargando
    }

    private fun mostrarError(e: Exception) {

        if (!SessionManager.sesionIniciada()) {

            Navegacion.irLogin(this)

            return
        }

        binding.txtError.text =
            e.message ?: "Ocurrió un error."

        binding.txtError.visibility = View.VISIBLE
    }
}