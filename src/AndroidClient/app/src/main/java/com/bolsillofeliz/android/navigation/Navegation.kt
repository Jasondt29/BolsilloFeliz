package com.bolsillofeliz.android.navigation

import android.app.Activity
import android.content.Intent
import com.bolsillofeliz.android.MainActivity
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.ui.auth.LoginActivity
import com.bolsillofeliz.android.ui.cuentas.CuentasActivity
import com.bolsillofeliz.android.ui.categorias.CategoriasActivity
import com.bolsillofeliz.android.ui.entidades.EntidadesActivity
import com.bolsillofeliz.android.ui.transacciones.TransaccionesActivity
import com.bolsillofeliz.android.ui.transferencias.TransferenciasActivity
import com.bolsillofeliz.android.ui.presupuestos.PresupuestosActivity
import com.bolsillofeliz.android.ui.ahorros.MetasAhorroActivity
import com.bolsillofeliz.android.ui.deudas.DeudasActivity
import com.bolsillofeliz.android.ui.prestamos.PrestamosActivity
import com.bolsillofeliz.android.ui.notificaciones.NotificacionesActivity
import com.bolsillofeliz.android.ui.perfil.PerfilActivity

object Navegacion {

    fun irInicio(activity: Activity) {

        if (activity is MainActivity) return

        if (!verificarSesion(activity)) return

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

        abrir(activity, CuentasActivity::class.java)
    }

    fun irCategorias(activity: Activity) {

        abrir(activity, CategoriasActivity::class.java)
    }

    fun irEntidades(activity: Activity) {

        abrir(activity, EntidadesActivity::class.java)
    }

    fun irTransacciones(activity: Activity) {

        abrir(
            activity,
            TransaccionesActivity::class.java
        )
    }

    fun irTransferencias(activity: Activity) {

        abrir(
            activity,
            TransferenciasActivity::class.java
        )
    }

    fun irPresupuestos(activity: Activity) {

        abrir(
            activity,
            PresupuestosActivity::class.java
        )
    }

    fun irAhorros(activity: Activity) {

        abrir(
            activity,
            MetasAhorroActivity::class.java
        )
    }

    fun irDeudas(activity: Activity) {

        abrir(activity, DeudasActivity::class.java)
    }

    fun irPrestamos(activity: Activity) {

        abrir(activity, PrestamosActivity::class.java)
    }

    fun irNotificaciones(activity: Activity) {

        abrir(
            activity,
            NotificacionesActivity::class.java
        )
    }

    fun irPerfil(activity: Activity) {

        abrir(activity, PerfilActivity::class.java)
    }

    private fun abrir(
        activity: Activity,
        destino: Class<out Activity>
    ) {

        if (!verificarSesion(activity)) return

        activity.startActivity(
            Intent(activity, destino)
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