package com.bolsillofeliz.android.ui.comun

import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import androidx.core.content.ContextCompat
import androidx.recyclerview.widget.RecyclerView
import com.bolsillofeliz.android.databinding.ItemRegistroBinding

class RegistroAdapter<T>(
    private val representar: (T) -> RegistroVisual,
    private val alEditar: (T) -> Unit,
    private val alEliminar: (T) -> Unit
) : RecyclerView.Adapter<RegistroAdapter<T>.RegistroHolder>() {

    private var registros: List<T> = emptyList()

    fun actualizar(lista: List<T>) {

        registros = lista

        notifyDataSetChanged()
    }

    inner class RegistroHolder(
        private val binding: ItemRegistroBinding
    ) : RecyclerView.ViewHolder(binding.root) {

        fun mostrar(registro: T) {

            val datos = representar(registro)

            binding.btnEditar.visibility =
                if (datos.permiteEditar) {
                    View.VISIBLE
                } else {
                    View.GONE
                }

            binding.btnEliminar.visibility =
                if (datos.permiteEliminar) {
                    View.VISIBLE
                } else {
                    View.GONE
                }

            binding.progresoRegistro.visibility =
                if (datos.progreso != null) {
                    View.VISIBLE
                } else {
                    View.GONE
                }

            binding.progresoRegistro.progress =
                datos.progreso?.coerceIn(0, 100) ?: 0

            binding.btnAccion.visibility =
                if (
                    datos.textoAccion != null &&
                    datos.accion != null
                ) {
                    View.VISIBLE
                } else {
                    View.GONE
                }

            binding.btnAccion.text =
                datos.textoAccion.orEmpty()

            binding.btnAccion.setOnClickListener {
                datos.accion?.invoke()
            }

            binding.txtTitulo.text = datos.titulo
            binding.txtSubtitulo.text = datos.subtitulo
            binding.txtValor.text = datos.valor
            binding.txtDetalle.text = datos.detalle

            binding.txtValor.setTextColor(
                ContextCompat.getColor(
                    binding.root.context,
                    datos.colorValor
                )
            )

            binding.txtSubtitulo.visibility =
                visibilidad(datos.subtitulo)

            binding.txtValor.visibility =
                visibilidad(datos.valor)

            binding.txtDetalle.visibility =
                visibilidad(datos.detalle)

            binding.contenedorAcciones.visibility =
                if (datos.permiteAcciones) {
                    View.VISIBLE
                } else {
                    View.GONE
                }

            binding.btnEditar.setOnClickListener {
                alEditar(registro)
            }

            binding.btnEliminar.setOnClickListener {
                alEliminar(registro)
            }
        }

        private fun visibilidad(texto: String): Int {

            return if (texto.isBlank()) {
                View.GONE
            } else {
                View.VISIBLE
            }
        }
    }

    override fun onCreateViewHolder(
        parent: ViewGroup,
        viewType: Int
    ): RegistroHolder {

        val binding = ItemRegistroBinding.inflate(
            LayoutInflater.from(parent.context),
            parent,
            false
        )

        return RegistroHolder(binding)
    }

    override fun onBindViewHolder(
        holder: RegistroHolder,
        position: Int
    ) {

        holder.mostrar(registros[position])
    }

    override fun getItemCount(): Int =
        registros.size
}