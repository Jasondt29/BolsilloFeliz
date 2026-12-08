package com.bolsillofeliz.android.ui.categorias

import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import androidx.core.content.ContextCompat
import androidx.recyclerview.widget.RecyclerView
import com.bolsillofeliz.android.R
import com.bolsillofeliz.android.data.dto.CategoriaDto
import com.bolsillofeliz.android.databinding.ItemCategoriaBinding

class CategoriasAdapter(
    private val alEditar: (CategoriaDto) -> Unit,
    private val alEliminar: (CategoriaDto) -> Unit
) : RecyclerView.Adapter<
        CategoriasAdapter.CategoriaViewHolder
        >() {

    private var categorias: List<CategoriaDto> =
        emptyList()

    fun actualizar(lista: List<CategoriaDto>) {

        categorias = lista

        notifyDataSetChanged()
    }

    inner class CategoriaViewHolder(
        private val binding: ItemCategoriaBinding
    ) : RecyclerView.ViewHolder(binding.root) {

        fun mostrar(categoria: CategoriaDto) {

            binding.txtNombre.text = categoria.nombre

            binding.txtTipo.text =
                if (categoria.tipo) {
                    "Ingreso"
                } else {
                    "Gasto"
                }

            binding.txtTipo.setTextColor(
                ContextCompat.getColor(
                    binding.root.context,
                    if (categoria.tipo) {
                        R.color.bf_green_dark
                    } else {
                        R.color.bf_error
                    }
                )
            )

            binding.txtDescripcion.text =
                categoria.descripcion.orEmpty()

            binding.txtDescripcion.visibility =
                if (categoria.descripcion.isNullOrBlank()) {
                    View.GONE
                } else {
                    View.VISIBLE
                }

            binding.btnEditar.setOnClickListener {
                alEditar(categoria)
            }

            binding.btnEliminar.setOnClickListener {
                alEliminar(categoria)
            }
        }
    }

    override fun onCreateViewHolder(
        parent: ViewGroup,
        viewType: Int
    ): CategoriaViewHolder {

        val binding = ItemCategoriaBinding.inflate(
            LayoutInflater.from(parent.context),
            parent,
            false
        )

        return CategoriaViewHolder(binding)
    }

    override fun onBindViewHolder(
        holder: CategoriaViewHolder,
        position: Int
    ) {

        holder.mostrar(categorias[position])
    }

    override fun getItemCount(): Int =
        categorias.size
}