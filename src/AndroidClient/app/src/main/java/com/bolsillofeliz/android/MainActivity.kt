package com.bolsillofeliz.android

import android.content.Intent
import android.os.Bundle
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import com.bolsillofeliz.android.databinding.ActivityMainBinding
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.ui.auth.LoginActivity

class MainActivity : AppCompatActivity() {

    private lateinit var binding: ActivityMainBinding

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        if (!SessionManager.sesionIniciada()) {
            irLogin()
            return
        }

        enableEdgeToEdge()

        binding = ActivityMainBinding.inflate(layoutInflater)

        setContentView(binding.root)

        ViewCompat.setOnApplyWindowInsetsListener(
            binding.root
        ) { view, insets ->

            val barras = insets.getInsets(
                WindowInsetsCompat.Type.systemBars()
            )

            view.setPadding(
                barras.left + 24.dp,
                barras.top + 24.dp,
                barras.right + 24.dp,
                barras.bottom + 24.dp
            )

            insets
        }

        mostrarUsuario()

        binding.btnCerrarSesion.setOnClickListener {
            cerrarSesion()
        }
    }

    override fun onResume() {
        super.onResume()

        if (!SessionManager.sesionIniciada()) {
            irLogin()
        }
    }

    private fun mostrarUsuario() {

        val usuario = SessionManager.obtenerUsuario()

        binding.txtBienvenida.text =
            "¡Hola, ${usuario?.nombres.orEmpty()}!"

        binding.txtCorreoUsuario.text =
            usuario?.email.orEmpty()
    }

    private fun cerrarSesion() {

        SessionManager.cerrarSesion()

        irLogin()
    }

    private fun irLogin() {

        if (isFinishing) return

        val intent = Intent(
            this,
            LoginActivity::class.java
        )

        intent.flags =
            Intent.FLAG_ACTIVITY_NEW_TASK or
                    Intent.FLAG_ACTIVITY_CLEAR_TASK

        startActivity(intent)

        finish()
    }

    private val Int.dp: Int
        get() = (this * resources.displayMetrics.density).toInt()
}