package com.bolsillofeliz.android.navigation

import android.app.Activity
import android.content.Intent
import com.bolsillofeliz.android.MainActivity
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.ui.auth.LoginActivity
import com.bolsillofeliz.android.ui.cuentas.CuentasActivity
import com.bolsillofeliz.android.ui.categorias.CategoriasActivity

object Navegacion {

    fun irInicio(activity: Activity) {

        if (activity is MainActivity) {
            return
        }

        val intent = Intent(
            activity,
            MainActivity::class.java
        )

        intent.flags =
            Intent.FLAG_ACTIVITY_CLEAR_TOP or
                    Intent.FLAG_ACTIVITY_SINGLE_TOP

        activity.startActivity(intent)
    }

    fun irCuentas(activity: Activity) {

        if (!verificarSesion(activity)) {
            return
        }

        activity.startActivity(
            Intent(
                activity,
                CuentasActivity::class.java
            )
        )
    }

    fun irCategorias(activity: Activity) {

        if (!verificarSesion(activity)) {
            return
        }

        activity.startActivity(
            Intent(
                activity,
                CategoriasActivity::class.java
            )
        )
    }

    fun irLogin(activity: Activity) {

        val intent = Intent(
            activity,
            LoginActivity::class.java
        )

        intent.flags =
            Intent.FLAG_ACTIVITY_NEW_TASK or
                    Intent.FLAG_ACTIVITY_CLEAR_TASK

        activity.startActivity(intent)

        activity.finish()
    }

    fun cerrarSesion(activity: Activity) {

        SessionManager.cerrarSesion()

        irLogin(activity)
    }

    fun verificarSesion(
        activity: Activity
    ): Boolean {

        if (!SessionManager.sesionIniciada()) {

            irLogin(activity)

            return false
        }

        return true
    }
}