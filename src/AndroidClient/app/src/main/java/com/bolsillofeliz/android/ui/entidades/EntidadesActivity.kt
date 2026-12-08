package com.bolsillofeliz.android.ui.entidades

import android.text.InputType
import android.util.Patterns
import com.bolsillofeliz.android.data.dto.EntidadDto
import com.bolsillofeliz.android.data.repository.EntidadesRepository
import com.bolsillofeliz.android.session.SessionManager
import com.bolsillofeliz.android.ui.comun.FormularioHelper
import com.bolsillofeliz.android.ui.comun.ListadoActivity
import com.bolsillofeliz.android.ui.comun.RegistroVisual

class EntidadesActivity : ListadoActivity<EntidadDto>() {

    private val repository = EntidadesRepository()

    override val titulo = "Entidades"

    override val subtitulo =
        "Administra tus entidades y contactos."

    override val textoNuevo = "+ Nueva entidad"

    override suspend fun consultar(): List<EntidadDto> {

        return repository.obtenerEntidades()
            .sortedBy { it.nombre.lowercase() }
    }

    override suspend fun guardar(registro: EntidadDto) {

        repository.guardarEntidad(registro)
    }

    override suspend fun eliminar(registro: EntidadDto) {

        repository.eliminarEntidad(
            registro.idEntidad
        )
    }

    override fun representar(
        registro: EntidadDto
    ): RegistroVisual {

        val detalles = listOfNotNull(

            registro.identificacion
                ?.takeIf { it.isNotBlank() }
                ?.let { "Identificación: $it" },

            registro.telefono
                ?.takeIf { it.isNotBlank() }
                ?.let { "Teléfono: $it" },

            registro.email
                ?.takeIf { it.isNotBlank() }
                ?.let { "Correo: $it" },

            registro.direccion
                ?.takeIf { it.isNotBlank() }
                ?.let { "Dirección: $it" }

        ).joinToString("\n")

        return RegistroVisual(
            titulo = registro.nombre,
            subtitulo = registro.tipoEntidad,
            detalle = detalles
        )
    }

    override fun mostrarFormulario(
        registro: EntidadDto?
    ) {

        val formulario = FormularioHelper(this)

        val nombre = formulario.campo(
            etiqueta = "Nombre",
            valor = registro?.nombre.orEmpty(),
            maximo = 150
        )

        val tipo = formulario.campo(
            etiqueta = "Tipo de entidad",
            valor = registro?.tipoEntidad.orEmpty(),
            maximo = 30
        )

        val identificacion = formulario.campo(
            etiqueta = "Identificación",
            valor = registro?.identificacion.orEmpty(),
            maximo = 30
        )

        val telefono = formulario.campo(
            etiqueta = "Teléfono",
            valor = registro?.telefono.orEmpty(),
            tipo = InputType.TYPE_CLASS_PHONE,
            maximo = 20
        )

        val email = formulario.campo(
            etiqueta = "Correo electrónico",
            valor = registro?.email.orEmpty(),
            tipo = InputType.TYPE_CLASS_TEXT or
                    InputType.TYPE_TEXT_VARIATION_EMAIL_ADDRESS,
            maximo = 150
        )

        val direccion = formulario.campo(
            etiqueta = "Dirección",
            valor = registro?.direccion.orEmpty(),
            tipo = InputType.TYPE_CLASS_TEXT or
                    InputType.TYPE_TEXT_FLAG_MULTI_LINE,
            maximo = 250
        )

        abrirFormulario(
            tituloFormulario =
                if (registro == null) {
                    "Nueva entidad"
                } else {
                    "Editar entidad"
                },
            formulario = formulario
        ) {

            val nombreValor =
                nombre.text.toString().trim()

            val tipoValor =
                tipo.text.toString().trim()

            val emailValor =
                email.text.toString().trim()

            require(nombreValor.isNotBlank()) {

                "Introduce el nombre de la entidad."
            }

            require(tipoValor.isNotBlank()) {

                "Introduce el tipo de entidad."
            }

            require(
                emailValor.isBlank() ||
                        Patterns.EMAIL_ADDRESS
                            .matcher(emailValor)
                            .matches()
            ) {

                "Introduce un correo válido."
            }

            EntidadDto(
                idEntidad = registro?.idEntidad ?: 0,
                idUsuario =
                    SessionManager.obtenerIdUsuario(),
                nombre = nombreValor,
                tipoEntidad = tipoValor,
                identificacion =
                    identificacion.text.toString()
                        .trim().ifBlank { null },
                telefono =
                    telefono.text.toString()
                        .trim().ifBlank { null },
                email = emailValor.ifBlank { null },
                direccion =
                    direccion.text.toString()
                        .trim().ifBlank { null }
            )
        }
    }
}