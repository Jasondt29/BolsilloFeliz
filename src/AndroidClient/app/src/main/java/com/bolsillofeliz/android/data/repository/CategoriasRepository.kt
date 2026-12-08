package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.CategoriaDto
import com.bolsillofeliz.android.data.remote.ApiClient
import com.bolsillofeliz.android.utils.RespuestaApi

class CategoriasRepository {

    private val api = ApiClient.api

    suspend fun obtenerCategorias(): List<CategoriaDto> {

        return RespuestaApi.obtener(
            api.obtenerCategorias()
        )
    }

    suspend fun obtenerCategoria(
        id: Int
    ): CategoriaDto {

        return RespuestaApi.obtener(
            api.obtenerCategoria(id)
        )
    }

    suspend fun guardarCategoria(
        categoria: CategoriaDto
    ) {

        val respuesta =
            if (categoria.idCategoria == 0) {

                api.registrarCategoria(categoria)

            } else {

                api.actualizarCategoria(
                    categoria.idCategoria,
                    categoria
                )
            }

        RespuestaApi.verificar(respuesta)
    }

    suspend fun eliminarCategoria(id: Int) {

        RespuestaApi.verificar(
            api.eliminarCategoria(id)
        )
    }
}