package com.bolsillofeliz.android.data.remote

import com.bolsillofeliz.android.data.dto.*
import retrofit2.Response
import retrofit2.http.*

interface ApiService {

    // =====================================
    // USUARIOS
    // =====================================

    @POST("api/Usuarios/login")
    suspend fun iniciarSesion(
        @Body login: LoginDto
    ): Response<LoginRespuestaDto>

    @POST("api/Usuarios")
    suspend fun registrarUsuario(
        @Body usuario: UsuarioDto
    ): Response<UsuarioDto>

    @GET("api/Usuarios")
    suspend fun obtenerUsuarios():
            Response<List<UsuarioDto>>

    @GET("api/Usuarios/{id}")
    suspend fun obtenerUsuario(
        @Path("id") id: Int
    ): Response<UsuarioDto>

    @PUT("api/Usuarios/{id}")
    suspend fun actualizarUsuario(
        @Path("id") id: Int,
        @Body usuario: UsuarioDto
    ): Response<UsuarioDto>

    @PUT("api/Usuarios/{id}/password")
    suspend fun cambiarPassword(
        @Path("id") id: Int,
        @Body password: CambiarPasswordDto
    ): Response<Unit>

    @DELETE("api/Usuarios/{id}")
    suspend fun desactivarUsuario(
        @Path("id") id: Int
    ): Response<Unit>

    // =====================================
    // DASHBOARD
    // =====================================

    @GET("api/Dashboard")
    suspend fun obtenerDashboard(
        @Query("semanas") semanas: Int = 8
    ): Response<DashboardDto>

    // =====================================
// CUENTAS
// =====================================

    @GET("api/Cuentas")
    suspend fun obtenerCuentas():
            Response<List<CuentaDto>>

    @GET("api/Cuentas/{id}")
    suspend fun obtenerCuenta(
        @Path("id") id: Int
    ): Response<CuentaDto>

    @POST("api/Cuentas")
    suspend fun registrarCuenta(
        @Body cuenta: CuentaDto
    ): Response<Unit>

    @PUT("api/Cuentas/{id}")
    suspend fun actualizarCuenta(
        @Path("id") id: Int,
        @Body cuenta: CuentaDto
    ): Response<Unit>

    @DELETE("api/Cuentas/{id}")
    suspend fun eliminarCuenta(
        @Path("id") id: Int
    ): Response<Unit>

// =====================================
// MONEDAS
// =====================================

    @GET("api/Monedas")
    suspend fun obtenerMonedas():
            Response<List<MonedaDto>>
}