package com.bolsillofeliz.android.ui.cuentas

import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import androidx.recyclerview.widget.RecyclerView
import com.bolsillofeliz.android.data.dto.CuentaDto
import com.bolsillofeliz.android.data.dto.MonedaDto
import com.bolsillofeliz.android.databinding.ItemCuentaBinding
import com.bolsillofeliz.android.utils.FormatoMoneda

class CuentasAdapter(
    private val alEditar: (CuentaDto) -> Unit,
    private val alEliminar: (CuentaDto) -> Unit
) : RecyclerView.Adapter<CuentasAdapter.CuentaViewHolder>() {

    private var cuentas: List<CuentaDto> = emptyList()

    private var monedas: Map<Int, MonedaDto> =
        emptyMap()

    fun actualizar(
        lista: List<CuentaDto>,
        listaMonedas: List<MonedaDto>
    ) {

        cuentas = lista

        monedas = listaMonedas.associateBy {
            it.idMoneda
        }

        notifyDataSetChanged()
    }

    inner class CuentaViewHolder(
        private val binding: ItemCuentaBinding
    ) : RecyclerView.ViewHolder(binding.root) {

        fun mostrar(cuenta: CuentaDto) {

            val moneda = monedas[cuenta.idMoneda]

            binding.txtNombre.text = cuenta.nombre

            binding.txtTipo.text =
                "${cuenta.tipo} · ${moneda?.codigo ?: ""}"

            binding.txtSaldo.text =
                FormatoMoneda.formatear(
                    cuenta.saldoInicial,
                    moneda?.simbolo ?: ""
                )

            binding.txtDescripcion.text =
                cuenta.descripcion.orEmpty()

            binding.txtDescripcion.visibility =
                if (cuenta.descripcion.isNullOrBlank()) {
                    View.GONE
                } else {
                    View.VISIBLE
                }

            binding.btnEditar.setOnClickListener {
                alEditar(cuenta)
            }

            binding.btnEliminar.setOnClickListener {
                alEliminar(cuenta)
            }
        }
    }

    override fun onCreateViewHolder(
        parent: ViewGroup,
        viewType: Int
    ): CuentaViewHolder {

        val binding = ItemCuentaBinding.inflate(
            LayoutInflater.from(parent.context),
            parent,
            false
        )

        return CuentaViewHolder(binding)
    }

    override fun onBindViewHolder(
        holder: CuentaViewHolder,
        position: Int
    ) {

        holder.mostrar(cuentas[position])
    }

    override fun getItemCount(): Int =
        cuentas.size
}