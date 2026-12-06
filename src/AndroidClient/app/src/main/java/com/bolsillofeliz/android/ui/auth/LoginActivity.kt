package com.bolsillofeliz.android.ui.auth

import android.content.Intent
import android.os.Bundle
import android.util.Patterns
import android.view.View
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import androidx.lifecycle.lifecycleScope
import com.bolsillofeliz.android.MainActivity
import com.bolsillofeliz.android.data.repository.UsuariosRepository
import com.bolsillofeliz.android.databinding.ActivityLoginBinding
import com.bolsillofeliz.android.session.SessionManager
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.launch
import java.io.IOException

class LoginActivity : AppCompatActivity() {

    private lateinit var binding: ActivityLoginBinding

    private val repository = UsuariosRepository()

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        if (SessionManager.sesionIniciada()) {
            irInicio()
            return
        }

        enableEdgeToEdge()

        binding = ActivityLoginBinding.inflate(layoutInflater)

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

        binding.btnIniciarSesion.setOnClickListener {
            iniciarSesion()
        }

        binding.btnIrRegistro.setOnClickListener {

            val intent = Intent(
                this,
                RegistroActivity::class.java
            )

            startActivity(intent)
        }
    }

    private fun iniciarSesion() {

        val correo = binding.txtCorreo.text
            ?.toString()?.trim().orEmpty()

        val contrasena = binding.txtContrasena.text
            ?.toString().orEmpty()

        if (!validarCampos(correo, contrasena)) {
            return
        }

        mostrarCarga(true)

        lifecycleScope.launch {

            try {

                repository.iniciarSesion(
                    correo,
                    contrasena
                )

                irInicio()

            } catch (ex: CancellationException) {

                throw ex

            } catch (ex: IOException) {

                mostrarError(
                    "No se pudo conectar con el servidor."
                )

            } catch (ex: Exception) {

                mostrarError(
                    ex.message ?: "No se pudo iniciar sesión."
                )

            } finally {

                mostrarCarga(false)
            }
        }
    }

    private fun validarCampos(
        correo: String,
        contrasena: String
    ): Boolean {

        binding.tilCorreo.error = null
        binding.tilContrasena.error = null
        binding.txtError.visibility = View.GONE

        var valido = true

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
                "Introduce tu contraseña."

            valido = false
        }

        return valido
    }

    private fun mostrarCarga(cargando: Boolean) {

        binding.progresoLogin.visibility =
            if (cargando) View.VISIBLE else View.GONE

        binding.btnIniciarSesion.isEnabled = !cargando
        binding.btnIrRegistro.isEnabled = !cargando

        binding.txtCorreo.isEnabled = !cargando
        binding.txtContrasena.isEnabled = !cargando
    }

    private fun mostrarError(mensaje: String) {

        binding.txtError.text = mensaje
        binding.txtError.visibility = View.VISIBLE
    }

    private fun irInicio() {

        val intent = Intent(
            this,
            MainActivity::class.java
        )

        intent.flags =
            Intent.FLAG_ACTIVITY_NEW_TASK or
                    Intent.FLAG_ACTIVITY_CLEAR_TASK

        startActivity(intent)

        finish()
    }
}