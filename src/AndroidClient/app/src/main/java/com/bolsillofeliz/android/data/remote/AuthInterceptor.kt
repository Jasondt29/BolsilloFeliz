package com.bolsillofeliz.android.data.remote

import com.bolsillofeliz.android.session.SessionManager
import okhttp3.Interceptor
import okhttp3.Response

class AuthInterceptor : Interceptor {

    override fun intercept(
        chain: Interceptor.Chain
    ): Response {

        val original = chain.request()
        val ruta = original.url.encodedPath

        val esLogin =
            original.method == "POST" &&
            ruta.equals("/api/Usuarios/login", true)

        val esRegistro =
            original.method == "POST" &&
            ruta.equals("/api/Usuarios", true)

        val token = SessionManager.obtenerToken()

        val request = original.newBuilder()

        if (!esLogin && !esRegistro &&
            !token.isNullOrBlank()
        ) {
            request.header(
                "Authorization",
                "Bearer $token"
            )
        }

        val response = chain.proceed(request.build())

        if (response.code == 401 &&
            !esLogin &&
            !esRegistro &&
            token != null &&
            SessionManager.obtenerToken() == token
        ) {
            SessionManager.cerrarSesion()
        }

        return response
    }
}