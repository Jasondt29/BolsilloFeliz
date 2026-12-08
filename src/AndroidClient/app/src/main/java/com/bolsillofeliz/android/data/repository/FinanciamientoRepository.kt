package com.bolsillofeliz.android.data.repository

import com.bolsillofeliz.android.data.dto.*
import com.bolsillofeliz.android.ui.comun.*

class FinanciamientoRepository(
    private val esDeuda: Boolean
) {

    private val deudas = DeudasRepository()

    private val prestamos = PrestamosRepository()

    suspend fun obtenerRegistros():
            List<Financiamiento> {

        return if (esDeuda) {

            deudas.obtenerDeudas().map {

                Financiamiento(
                    id = it.idDeuda,
                    idEntidad = it.idEntidad,
                    idTransaccionDesembolso =
                        it.idTransaccionDesembolso,
                    nombre = it.nombre,
                    montoOriginal = it.montoOriginal,
                    fecha = it.fechaDeuda,
                    fechaVencimiento =
                        it.fechaVencimiento,
                    cuotaMensual = it.cuotaMensual,
                    estado = it.estado,
                    descripcion = it.descripcion
                )
            }

        } else {

            prestamos.obtenerPrestamos().map {

                Financiamiento(
                    id = it.idPrestamo,
                    idEntidad = it.idEntidad,
                    idTransaccionDesembolso =
                        it.idTransaccionDesembolso,
                    nombre = it.nombre,
                    montoOriginal = it.montoOriginal,
                    fecha = it.fechaPrestamo,
                    fechaVencimiento =
                        it.fechaVencimiento,
                    cuotaMensual = it.cuotaMensual,
                    estado = it.estado,
                    descripcion = it.descripcion
                )
            }
        }
    }

    suspend fun obtenerEntidades() =
        deudas.obtenerEntidades()

    suspend fun obtenerTransacciones() =
        deudas.obtenerTransacciones()

    suspend fun obtenerPagos():
            List<PagoFinanciamiento> {

        return if (esDeuda) {

            deudas.obtenerDetalles().map {

                PagoFinanciamiento(
                    id = it.idDetalleDeuda,
                    idFinanciamiento = it.idDeuda,
                    idTransaccion = it.idTransaccion,
                    monto = it.montoPagado,
                    fecha = it.fechaPago,
                    descripcion = it.descripcion
                )
            }

        } else {

            prestamos.obtenerDetalles().map {

                PagoFinanciamiento(
                    id = it.idDetallePrestamo,
                    idFinanciamiento = it.idPrestamo,
                    idTransaccion = it.idTransaccion,
                    monto = it.montoPagado,
                    fecha = it.fechaPago,
                    descripcion = it.descripcion
                )
            }
        }
    }

    suspend fun guardar(
        registro: Financiamiento
    ) {

        if (esDeuda) {

            deudas.guardarDeuda(
                DeudaDto(
                    idDeuda = registro.id,
                    idEntidad = registro.idEntidad,
                    idTransaccionDesembolso =
                        registro.idTransaccionDesembolso,
                    nombre = registro.nombre,
                    montoOriginal =
                        registro.montoOriginal,
                    fechaDeuda = registro.fecha,
                    fechaVencimiento =
                        registro.fechaVencimiento,
                    cuotaMensual =
                        registro.cuotaMensual,
                    estado = registro.estado,
                    descripcion = registro.descripcion
                )
            )

        } else {

            prestamos.guardarPrestamo(
                PrestamoDto(
                    idPrestamo = registro.id,
                    idEntidad = registro.idEntidad,
                    idTransaccionDesembolso =
                        registro.idTransaccionDesembolso,
                    nombre = registro.nombre,
                    montoOriginal =
                        registro.montoOriginal,
                    fechaPrestamo = registro.fecha,
                    fechaVencimiento =
                        registro.fechaVencimiento,
                    cuotaMensual =
                        registro.cuotaMensual,
                    estado = registro.estado,
                    descripcion = registro.descripcion
                )
            )
        }
    }

    suspend fun eliminar(id: Int) {

        if (esDeuda) {

            deudas.eliminarDeuda(id)

        } else {

            prestamos.eliminarPrestamo(id)
        }
    }

    suspend fun guardarPago(
        pago: PagoFinanciamiento
    ) {

        if (esDeuda) {

            deudas.guardarDetalle(
                DetallesDeudaDto(
                    idDetalleDeuda = pago.id,
                    idDeuda = pago.idFinanciamiento,
                    idTransaccion = pago.idTransaccion,
                    montoPagado = pago.monto,
                    fechaPago = pago.fecha,
                    descripcion = pago.descripcion
                )
            )

        } else {

            prestamos.guardarDetalle(
                DetallesPrestamoDto(
                    idDetallePrestamo = pago.id,
                    idPrestamo = pago.idFinanciamiento,
                    idTransaccion = pago.idTransaccion,
                    montoPagado = pago.monto,
                    fechaPago = pago.fecha,
                    descripcion = pago.descripcion
                )
            )
        }
    }

    suspend fun eliminarPago(id: Int) {

        if (esDeuda) {

            deudas.eliminarDetalle(id)

        } else {

            prestamos.eliminarDetalle(id)
        }
    }
}