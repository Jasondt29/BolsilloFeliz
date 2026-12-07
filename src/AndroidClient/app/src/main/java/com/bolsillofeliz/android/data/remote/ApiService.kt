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

    // =====================================
// CATEGORIAS
// =====================================

    @GET("api/Categorias")
    suspend fun obtenerCategorias():
            Response<List<CategoriaDto>>

    @GET("api/Categorias/{id}")
    suspend fun obtenerCategoria(
        @Path("id") id: Int
    ): Response<CategoriaDto>

    @POST("api/Categorias")
    suspend fun registrarCategoria(
        @Body categoria: CategoriaDto
    ): Response<Unit>

    @PUT("api/Categorias/{id}")
    suspend fun actualizarCategoria(
        @Path("id") id: Int,
        @Body categoria: CategoriaDto
    ): Response<Unit>

    @DELETE("api/Categorias/{id}")
    suspend fun eliminarCategoria(
        @Path("id") id: Int
    ): Response<Unit>

    // =====================================
// ENTIDADES
// =====================================

    @GET("api/Entidades")
    suspend fun obtenerEntidades():
            Response<List<EntidadDto>>

    @GET("api/Entidades/{id}")
    suspend fun obtenerEntidad(
        @Path("id") id: Int
    ): Response<EntidadDto>

    @POST("api/Entidades")
    suspend fun registrarEntidad(
        @Body entidad: EntidadDto
    ): Response<Unit>

    @PUT("api/Entidades/{id}")
    suspend fun actualizarEntidad(
        @Path("id") id: Int,
        @Body entidad: EntidadDto
    ): Response<Unit>

    @DELETE("api/Entidades/{id}")
    suspend fun eliminarEntidad(
        @Path("id") id: Int
    ): Response<Unit>

// =====================================
// TRANSACCIONES
// =====================================

    @GET("api/Transacciones")
    suspend fun obtenerTransacciones(
        @Query("idCuenta") idCuenta: Int? = null,
        @Query("idCategoria") idCategoria: Int? = null
    ): Response<List<TransaccionDto>>

    @GET("api/Transacciones/{id}")
    suspend fun obtenerTransaccion(
        @Path("id") id: Int
    ): Response<TransaccionDto>

    @POST("api/Transacciones")
    suspend fun registrarTransaccion(
        @Body transaccion: TransaccionDto
    ): Response<Unit>

    @PUT("api/Transacciones/{id}")
    suspend fun actualizarTransaccion(
        @Path("id") id: Int,
        @Body transaccion: TransaccionDto
    ): Response<Unit>

    @DELETE("api/Transacciones/{id}")
    suspend fun eliminarTransaccion(
        @Path("id") id: Int
    ): Response<Unit>

// =====================================
// TRANSFERENCIAS
// =====================================

    @GET("api/Transferencias/detalle")
    suspend fun obtenerTransferencias():
            Response<List<TransferenciaCompletaDto>>

    @POST("api/Transferencias/detalle")
    suspend fun registrarTransferencia(
        @Body transferencia: TransferenciaCompletaDto
    ): Response<Unit>

    @PUT("api/Transferencias/detalle/{id}")
    suspend fun actualizarTransferencia(
        @Path("id") id: Int,
        @Body transferencia: TransferenciaCompletaDto
    ): Response<Unit>

    @DELETE("api/Transferencias/detalle/{id}")
    suspend fun eliminarTransferencia(
        @Path("id") id: Int
    ): Response<Unit>

}