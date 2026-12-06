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
}