package com.bolsillofeliz.android.ui.cuentas

import android.os.Bundle
import android.view.View
import android.widget.ArrayAdapter
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.lifecycle.lifecycleScope
import androidx.recyclerview.widget.LinearLayoutManager
import com.bolsillofeliz.android.R
import com.bolsillofeliz.android.data.dto.CuentaDto
import com.bolsillofeliz.android.data.dto.MonedaDto
import com.bolsillofeliz.android.data.repository.CuentasRepository
import com.bolsillofeliz.android.databinding.ActivityCuentasBinding
import com.bolsillofeliz.android.databinding.DialogCuentaBinding
import com.bolsillofeliz.android.navigation.Navegacion
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.utils.InsetsHelper
import com.google.android.material.dialog.MaterialAlertDialogBuilder
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.launch


class CuentasActivity : AppCompatActivity() {

    private lateinit var binding: ActivityCuentasBinding

    private lateinit var adapter: CuentasAdapter

    private val repository = CuentasRepository()

    private var monedas: List<MonedaDto> = emptyList()

    private var ocupado = false

    private val tipos = listOf(
        "Efectivo",
        "Banco",
        "Ahorro",
        "Tarjeta de credito",
        "Inversion",
        "Otro"
    )

    override fun onCreate(savedInstanceState: Bundle?) {

        super.onCreate(savedInstanceState)

        if (!Navegacion.verificarSesion(this)) {
            return
        }

        enableEdgeToEdge()

        binding = ActivityCuentasBinding.inflate(
            layoutInflater
        )

        setContentView(binding.root)

        InsetsHelper.aplicar(this, binding.root)

        configurarToolbar()
        configurarRecyclerView()
        configurarEventos()

        cargarCuentas()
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

            cargarCuentas()

            true
        }
    }

    private fun configurarRecyclerView() {

        adapter = CuentasAdapter(
            alEditar = {
                if (!ocupado) mostrarFormulario(it)
            },
            alEliminar = {
                if (!ocupado) confirmarEliminar(it)
            }
        )

        binding.rvCuentas.layoutManager =
            LinearLayoutManager(this)

        binding.rvCuentas.adapter = adapter
    }

    private fun configurarEventos() {

        binding.btnNuevaCuenta.setOnClickListener {

            if (!ocupado) {
                mostrarFormulario()
            }
        }
    }

    private fun cargarCuentas() {

        if (ocupado) return

        lifecycleScope.launch {

            mostrarCarga(true)

            binding.txtError.visibility = View.GONE

            try {

                monedas = repository.obtenerMonedas()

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

        val cuentas = repository.obtenerCuentas()

        adapter.actualizar(cuentas, monedas)

        binding.txtVacio.visibility =
            if (cuentas.isEmpty()) {
                View.VISIBLE
            } else {
                View.GONE
            }
    }

    private fun mostrarFormulario(
        cuenta: CuentaDto? = null
    ) {

        val monedasDisponibles = monedas.filter {

            it.activa ||
                    it.idMoneda == cuenta?.idMoneda
        }

        if (monedasDisponibles.isEmpty()) {

            Toast.makeText(
                this,
                "No hay monedas disponibles.",
                Toast.LENGTH_SHORT
            ).show()

            return
        }

        val formulario = DialogCuentaBinding.inflate(
            layoutInflater
        )

        formulario.spTipo.adapter = ArrayAdapter(
            this,
            android.R.layout.simple_spinner_dropdown_item,
            tipos
        )

        formulario.spMoneda.adapter = ArrayAdapter(
            this,
            android.R.layout.simple_spinner_dropdown_item,
            monedasDisponibles
        )

        if (cuenta != null) {

            formulario.txtNombre.setText(cuenta.nombre)

            formulario.txtSaldo.setText(
                cuenta.saldoInicial.toPlainString()
            )

            formulario.txtDescripcion.setText(
                cuenta.descripcion.orEmpty()
            )

            formulario.spTipo.setSelection(
                tipos.indexOf(cuenta.tipo)
                    .coerceAtLeast(0)
            )

            formulario.spMoneda.setSelection(
                monedasDisponibles.indexOfFirst {
                    it.idMoneda == cuenta.idMoneda
                }.coerceAtLeast(0)
            )
        }

        val dialogo = MaterialAlertDialogBuilder(this)
            .setTitle(
                if (cuenta == null) {
                    "Nueva cuenta"
                } else {
                    "Editar cuenta"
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
                formulario.tilSaldo.error = null

                formulario.txtError.visibility = View.GONE

                val nombre = formulario.txtNombre.text
                    .toString().trim()

                val saldo = formulario.txtSaldo.text
                    .toString()
                    .trim()
                    .replace(',', '.')
                    .toBigDecimalOrNull()

                if (nombre.isBlank()) {

                    formulario.tilNombre.error =
                        "Introduce el nombre."

                    return@setOnClickListener
                }

                if (saldo == null) {

                    formulario.tilSaldo.error =
                        "Introduce un saldo válido."

                    return@setOnClickListener
                }

                val moneda = formulario.spMoneda
                    .selectedItem as MonedaDto

                val dto = CuentaDto(
                    idCuenta = cuenta?.idCuenta ?: 0,
                    idUsuario =
                        SessionManager.obtenerIdUsuario(),
                    idMoneda = moneda.idMoneda,
                    nombre = nombre,
                    tipo = formulario.spTipo
                        .selectedItem.toString(),
                    saldoInicial = saldo,
                    descripcion = formulario.txtDescripcion
                        .text.toString().trim()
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

                        repository.guardarCuenta(dto)

                        dialogo.dismiss()

                        Toast.makeText(
                            this@CuentasActivity,
                            "Cuenta guardada correctamente.",
                            Toast.LENGTH_SHORT
                        ).show()

                        actualizarListado()

                    } catch (e: CancellationException) {

                        throw e

                    } catch (e: Exception) {

                        if (!SessionManager.sesionIniciada()) {

                            dialogo.dismiss()

                            Navegacion.irLogin(
                                this@CuentasActivity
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

    private fun confirmarEliminar(cuenta: CuentaDto) {

        MaterialAlertDialogBuilder(this)
            .setTitle("Eliminar cuenta")
            .setMessage(
                "¿Deseas eliminar la cuenta ${cuenta.nombre}?"
            )
            .setNegativeButton("Cancelar", null)
            .setPositiveButton("Eliminar") { _, _ ->

                eliminarCuenta(cuenta)
            }
            .show()
    }

    private fun eliminarCuenta(cuenta: CuentaDto) {

        if (ocupado) return

        lifecycleScope.launch {

            mostrarCarga(true)

            binding.txtError.visibility = View.GONE

            try {

                repository.eliminarCuenta(cuenta.idCuenta)

                Toast.makeText(
                    this@CuentasActivity,
                    "Cuenta eliminada.",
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

        binding.progresoCuentas.visibility =
            if (cargando) View.VISIBLE else View.GONE

        binding.btnNuevaCuenta.isEnabled = !cargando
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