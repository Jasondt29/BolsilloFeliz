package com.bolsillofeliz.android.ui.auth

import android.os.Bundle
import android.util.Patterns
import android.view.View
import android.widget.Toast
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import androidx.lifecycle.lifecycleScope
import com.bolsillofeliz.android.data.repository.UsuariosRepository
import com.bolsillofeliz.android.databinding.ActivityRegistroBinding
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.launch
import java.io.IOException

class RegistroActivity : AppCompatActivity() {

    private lateinit var binding: ActivityRegistroBinding

    private val repository = UsuariosRepository()

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        enableEdgeToEdge()

        binding = ActivityRegistroBinding.inflate(layoutInflater)

        setContentView(binding.root)

        ViewCompat.setOnApplyWindowInsetsListener(
            binding.root
        ) { view, insets ->

            val barras = insets.getInsets(
                WindowInsetsCompat.Type.systemBars() or
                        WindowInsetsCompat.Type.ime()
            )

            view.setPadding(
                barras.left,
                barras.top,
                barras.right,
                barras.bottom
            )

            insets
        }

        configurarEventos()
    }

    private fun configurarEventos() {

        binding.btnRegistrar.setOnClickListener {
            registrarUsuario()
        }

        binding.btnIrLogin.setOnClickListener {
            finish()
        }
    }

    private fun registrarUsuario() {

        val nombres = binding.txtNombres.text
            ?.toString()?.trim().orEmpty()

        val apellidos = binding.txtApellidos.text
            ?.toString()?.trim().orEmpty()

        val correo = binding.txtCorreo.text
            ?.toString()?.trim().orEmpty()

        val contrasena = binding.txtContrasena.text
            ?.toString().orEmpty()

        val confirmacion = binding.txtConfirmarContrasena.text
            ?.toString().orEmpty()

        if (!validarCampos(
                nombres,
                apellidos,
                correo,
                contrasena,
                confirmacion
            )
        ) {
            return
        }

        mostrarCarga(true)

        lifecycleScope.launch {

            try {

                repository.registrarUsuario(
                    nombres = nombres,
                    apellidos = apellidos,
                    email = correo,
                    password = contrasena
                )

                Toast.makeText(
                    this@RegistroActivity,
                    "Cuenta creada correctamente.",
                    Toast.LENGTH_LONG
                ).show()

                finish()

            } catch (ex: CancellationException) {

                throw ex

            } catch (ex: IOException) {

                mostrarError(
                    "No se pudo conectar con el servidor."
                )

            } catch (ex: Exception) {

                mostrarError(
                    ex.message ?: "No se pudo crear la cuenta."
                )

            } finally {

                mostrarCarga(false)
            }
        }
    }

    private fun validarCampos(
        nombres: String,
        apellidos: String,
        correo: String,
        contrasena: String,
        confirmacion: String
    ): Boolean {

        binding.tilNombres.error = null
        binding.tilApellidos.error = null
        binding.tilCorreo.error = null
        binding.tilContrasena.error = null
        binding.tilConfirmarContrasena.error = null

        binding.txtError.visibility = View.GONE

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

        if (correo.isBlank()) {

            binding.tilCorreo.error =
                "Introduce tu correo electrónico."

            valido = false

        } else if (
            !Patterns.EMAIL_ADDRESS.matcher(correo).matches()
        ) {

            binding.tilCorreo.error =
                "Introduce un correo válido."

            valido = false
        }

        if (contrasena.isBlank()) {

            binding.tilContrasena.error =
                "Introduce una contraseña."

            valido = false
        }

        if (confirmacion.isBlank()) {

            binding.tilConfirmarContrasena.error =
                "Confirma tu contraseña."

            valido = false

        } else if (contrasena != confirmacion) {

            binding.tilConfirmarContrasena.error =
                "Las contraseñas no coinciden."

            valido = false
        }

        return valido
    }

    private fun mostrarCarga(cargando: Boolean) {

        binding.progresoRegistro.visibility =
            if (cargando) View.VISIBLE else View.GONE

        binding.btnRegistrar.isEnabled = !cargando
        binding.btnIrLogin.isEnabled = !cargando

        binding.txtNombres.isEnabled = !cargando
        binding.txtApellidos.isEnabled = !cargando
        binding.txtCorreo.isEnabled = !cargando
        binding.txtContrasena.isEnabled = !cargando
        binding.txtConfirmarContrasena.isEnabled = !cargando
    }

    private fun mostrarError(mensaje: String) {

        binding.txtError.text = mensaje
        binding.txtError.visibility = View.VISIBLE
    }
}