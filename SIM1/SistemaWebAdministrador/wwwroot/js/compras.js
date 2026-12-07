
document.addEventListener("DOMContentLoaded", function () {

    const buscarCompra = document.getElementById("buscarCompra");

    if (buscarCompra) {
        buscarCompra.addEventListener("keyup", function () {

            let filtro = this.value.toLowerCase();
            let filas = document.querySelectorAll("#tablaCompras tbody tr");

            filas.forEach(function (fila) {
                fila.style.display =
                    fila.textContent.toLowerCase().includes(filtro)
                        ? ""
                        : "none";
            });
        });
    }

});
