package com.bolsillofeliz.android.utils

import android.app.Activity
import android.view.View
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import androidx.core.view.WindowInsetsControllerCompat

object InsetsHelper {

    fun aplicar(
        activity: Activity,
        vista: View
    ) {

        ViewCompat.setOnApplyWindowInsetsListener(
            vista
        ) { view, insets ->

            val barras = insets.getInsets(
                WindowInsetsCompat.Type.systemBars()
            )

            view.setPadding(
                barras.left,
                barras.top,
                barras.right,
                barras.bottom
            )

            WindowInsetsCompat.CONSUMED
        }

        WindowInsetsControllerCompat(
            activity.window,
            vista
        ).apply {

            isAppearanceLightStatusBars = true
            isAppearanceLightNavigationBars = true
        }

        ViewCompat.requestApplyInsets(vista)
    }
}