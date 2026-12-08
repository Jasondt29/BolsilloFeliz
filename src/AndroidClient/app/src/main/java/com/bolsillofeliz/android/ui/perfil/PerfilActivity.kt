package com.bolsillofeliz.android.ui.perfil

import android.os.Bundle
import android.text.InputType
import android.util.Patterns
import android.view.View
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.lifecycle.lifecycleScope
import com.bolsillofeliz.android.data.dto.UsuarioDto
import com.bolsillofeliz.android.data.repository.UsuariosRepository
import com.bolsillofeliz.android.databinding.ActivityPerfilBinding
import com.bolsillofeliz.android.navigation.Navegacion
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.ui.comun.FormularioHelper
import com.bolsillofeliz.android.utils.FechaHelper
import com.bolsillofeliz.android.utils.InsetsHelper
import com.google.android.material.dialog.MaterialAlertDialogBuilder
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.launch

class PerfilActivity : AppCompatActivity() {

    private lateinit var binding:
            ActivityPerfilBinding

    private val repository =
        UsuariosRepository()

    private var usuario: UsuarioDto? = null

    private var ocupado = false

    override fun onCreate(
        savedInstanceState: Bundle?
    ) {

        super.onCreate(savedInstanceState)

        if (!Navegacion.verificarSesion(this)) {
            return
        }

        enableEdgeToEdge()

        binding = ActivityPerfilBinding.inflate(
            layoutInflater
        )

        setContentView(binding.root)

        InsetsHelper.aplicar(
            this,
            binding.root
        )

        configurarEventos()

        cargarPerfil()
    }

    override fun onResume() {

        super.onResume()

        if (!isFinishing) {

            Navegacion.verificarSesion(this)
        }
    }

    // =====================================
    // EVENTOS
    // =====================================

    private fun configurarEventos() {

        binding.toolbar
            .setNavigationOnClickListener {

                if (!ocupado) finish()
            }

        binding.btnGuardar
            .setOnClickListener {

                guardarPerfil()
            }

        binding.btnCambiarPassword
            .setOnClickListener {

                mostrarCambioPassword()
            }

        binding.btnCerrarSesion
            .setOnClickListener {

                confirmarCerrarSesion()
            }

        binding.btnDesactivarCuenta
            .setOnClickListener {

                confirmarDesactivarCuenta()
            }
    }

    // =====================================
    // CARGAR PERFIL
    // =====================================

    private fun cargarPerfil() {

        ejecutarOperacion {

            val resultado =
                repository.obtenerUsuario()

            mostrarUsuario(resultado)
        }
    }

    private fun mostrarUsuario(
        datos: UsuarioDto
    ) {

        usuario = datos

        binding.txtNombreCompleto.text =
            "${datos.nombres} ${datos.apellidos}"

        binding.txtCorreoPerfil.text =
            datos.email

        binding.txtNombres.setText(
            datos.nombres
        )

        binding.txtApellidos.setText(
            datos.apellidos
        )

        binding.txtCorreo.setText(
            datos.email
        )

        binding.txtFechaRegistro.text =
            datos.fechaRegistro?.let {

                "Miembro desde ${
                    FechaHelper.formatear(it)
                }"

            }.orEmpty()
    }

    // =====================================
    // GUARDAR PERFIL
    // =====================================

    private fun guardarPerfil() {

        if (ocupado) return

        val actual = usuario ?: return

        if (!validarFormulario()) return

        val actualizado = actual.copy(
            nombres = binding.txtNombres
                .text.toString().trim(),
            apellidos = binding.txtApellidos
                .text.toString().trim(),
            email = binding.txtCorreo
                .text.toString().trim(),
            password = null
        )

        ejecutarOperacion {

            val resultado =
                repository.actualizarUsuario(
                    actualizado
                )

            mostrarUsuario(resultado)

            Toast.makeText(
                this,
                "Perfil actualizado correctamente.",
                Toast.LENGTH_SHORT
            ).show()

            // El JWT contiene datos del usuario.
            // Se solicita iniciar sesión nuevamente
            // si se modificaron esos datos.

            if (
                actual.nombres != resultado.nombres ||
                actual.apellidos != resultado.apellidos ||
                actual.email != resultado.email
            ) {

                Navegacion.cerrarSesion(this)
            }
        }
    }

    private fun validarFormulario(): Boolean {

        binding.tilNombres.error = null
        binding.tilApellidos.error = null
        binding.tilCorreo.error = null

        val nombres = binding.txtNombres
            .text.toString().trim()

        val apellidos = binding.txtApellidos
            .text.toString().trim()

        val correo = binding.txtCorreo
            .text.toString().trim()

        var valido = true

        if (nombres.isBlank()) {

            binding.tilNombres.error =
                "Introduce tus nombres."

            valido = false
        }

        if (apellidos.isBlank()) {

            binding.tilApellidos.error =
                "Introduce tus apellidos."

            valido = false
        }

        if (
            !Patterns.EMAIL_ADDRESS
                .matcher(correo)
                .matches()
        ) {

            binding.tilCorreo.error =
                "Introduce un correo válido."

            valido = false
        }

        return valido
    }

    // =====================================
    // CAMBIAR CONTRASENA
    // =====================================

    private fun mostrarCambioPassword() {

        if (ocupado) return

        val formulario = FormularioHelper(this)

        val tipoPassword =
            InputType.TYPE_CLASS_TEXT or
                    InputType.TYPE_TEXT_VARIATION_PASSWORD

        val actual = formulario.campo(
            etiqueta = "Contraseña actual",
            tipo = tipoPassword,
            maximo = 128
        )

        val nueva = formulario.campo(
            etiqueta = "Nueva contraseña",
            tipo = tipoPassword,
            maximo = 128
        )

        val confirmar = formulario.campo(
            etiqueta = "Confirmar contraseña",
            tipo = tipoPassword,
            maximo = 128
        )

        val dialogo =
            MaterialAlertDialogBuilder(this)
                .setTitle("Cambiar contraseña")
                .setView(formulario.vista)
                .setNegativeButton("Cancelar", null)
                .setPositiveButton("Cambiar", null)
                .create()

        dialogo.setOnShowListener {

            val botonGuardar = dialogo.getButton(
                android.content.DialogInterface
                    .BUTTON_POSITIVE
            )

            val botonCancelar = dialogo.getButton(
                android.content.DialogInterface
                    .BUTTON_NEGATIVE
            )

            botonGuardar.setOnClickListener {

                if (ocupado) {
                    return@setOnClickListener
                }

                val passwordActual =
                    actual.text.toString()

                val passwordNueva =
                    nueva.text.toString()

                val confirmacion =
                    confirmar.text.toString()

                actual.error = null
                nueva.error = null
                confirmar.error = null

                if (passwordActual.isBlank()) {

                    actual.error =
                        "Introduce la contraseña actual."

                    return@setOnClickListener
                }

                if (passwordNueva.length < 8) {

                    nueva.error =
                        "Debe tener al menos 8 caracteres."

                    return@setOnClickListener
                }

                if (passwordActual == passwordNueva) {

                    nueva.error =
                        "Utiliza una contraseña diferente."

                    return@setOnClickListener
                }

                if (passwordNueva != confirmacion) {

                    confirmar.error =
                        "Las contraseñas no coinciden."

                    return@setOnClickListener
                }

                lifecycleScope.launch {

                    mostrarCarga(true)

                    botonGuardar.isEnabled = false
                    botonCancelar.isEnabled = false

                    dialogo.setCancelable(false)

                    try {

                        repository.cambiarPassword(
                            passwordActual,
                            passwordNueva
                        )

                        dialogo.dismiss()

                        Toast.makeText(
                            this@PerfilActivity,
                            "Contraseña actualizada. Inicia sesión nuevamente.",
                            Toast.LENGTH_LONG
                        ).show()

                        Navegacion.cerrarSesion(
                            this@PerfilActivity
                        )

                    } catch (e: CancellationException) {

                        throw e

                    } catch (e: Exception) {

                        if (
                            !SessionManager.sesionIniciada()
                        ) {

                            dialogo.dismiss()

                            Navegacion.irLogin(
                                this@PerfilActivity
                            )

                        } else {

                            Toast.makeText(
                                this@PerfilActivity,
                                e.message
                                    ?: "No se pudo cambiar la contraseña.",
                                Toast.LENGTH_LONG
                            ).show()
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

    // =====================================
    // CERRAR SESION
    // =====================================

    private fun confirmarCerrarSesion() {

        if (ocupado) return

        MaterialAlertDialogBuilder(this)
            .setTitle("Cerrar sesión")
            .setMessage(
                "¿Deseas cerrar tu sesión?"
            )
            .setNegativeButton("Cancelar", null)
            .setPositiveButton("Cerrar sesión") { _, _ ->

                Navegacion.cerrarSesion(this)
            }
            .show()
    }

    // =====================================
    // DESACTIVAR CUENTA
    // =====================================

    private fun confirmarDesactivarCuenta() {

        if (ocupado || usuario == null) return

        MaterialAlertDialogBuilder(this)
            .setTitle("Desactivar cuenta")
            .setMessage(
                "Esta operación puede impedirte acceder " +
                        "a tu cuenta. ¿Deseas continuar?"
            )
            .setNegativeButton("Cancelar", null)
            .setPositiveButton("Desactivar") { _, _ ->

                ejecutarOperacion {

                    repository.desactivarUsuario()

                    Toast.makeText(
                        this,
                        "Cuenta desactivada.",
                        Toast.LENGTH_LONG
                    ).show()

                    Navegacion.irLogin(this)
                }
            }
            .show()
    }

    // =====================================
    // OPERACIONES ASINCRONAS
    // =====================================

    private fun ejecutarOperacion(
        operacion: suspend () -> Unit
    ) {

        if (ocupado) return

        lifecycleScope.launch {

            mostrarCarga(true)

            binding.txtError.visibility =
                View.GONE

            try {

                operacion()

            } catch (e: CancellationException) {

                throw e

            } catch (e: Exception) {

                mostrarError(e)

            } finally {

                mostrarCarga(false)
            }
        }
    }

    // =====================================
    // CARGA Y ERRORES
    // =====================================

    private fun mostrarCarga(
        cargando: Boolean
    ) {

        ocupado = cargando

        binding.progresoPerfil.visibility =
            if (cargando) {
                View.VISIBLE
            } else {
                View.GONE
            }

        binding.btnGuardar.isEnabled =
            !cargando && usuario != null

        binding.btnCambiarPassword.isEnabled =
            !cargando && usuario != null

        binding.btnCerrarSesion.isEnabled =
            !cargando

        binding.btnDesactivarCuenta.isEnabled =
            !cargando && usuario != null

        binding.txtNombres.isEnabled =
            !cargando

        binding.txtApellidos.isEnabled =
            !cargando

        binding.txtCorreo.isEnabled =
            !cargando
    }

    private fun mostrarError(e: Exception) {

        if (!SessionManager.sesionIniciada()) {

            Navegacion.irLogin(this)

            return
        }

        binding.txtError.text =
            e.message ?: "Ocurrió un error."

        binding.txtError.visibility =
            View.VISIBLE
    }
}