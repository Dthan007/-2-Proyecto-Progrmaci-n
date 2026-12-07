import socket
from bitacora import registrar

def construir_trama_salida(numero_factura, fecha_venta, productos):
    factura = str(numero_factura).zfill(10)
    fecha = fecha_venta.replace("-", "")

    partes = ["SALIDA", "6", factura, fecha]

    for producto in productos:
        codigo = str(producto["codigo_producto"]).zfill(10)
        cantidad = str(producto["cantidad"]).zfill(7)
        partes.append(codigo)
        partes.append(cantidad)

    return "|".join(partes)
    


def enviar_salida_almacen(host, port, numero_factura, fecha_venta, productos):
    trama = construir_trama_salida(numero_factura, fecha_venta, productos)
    registrar(trama, "envio_almacen")

    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as cliente:
        cliente.settimeout(10)
        cliente.connect((host, port))
        cliente.sendall(trama.encode("utf-8"))
        respuesta = cliente.recv(4096)
        texto_respuesta = respuesta.decode("utf-8")
        registrar (texto_respuesta, "respuesta_almacen")
        return texto_respuesta