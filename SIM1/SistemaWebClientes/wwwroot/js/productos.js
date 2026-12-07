document.addEventListener("DOMContentLoaded", function () {

    const buscar = document.getElementById("buscarProducto");
    const tabla = document.getElementById("tablaProductos");

    if (!buscar || !tabla) return;

    buscar.addEventListener("input", function () {

        const filtro = buscar.value.toLowerCase().trim();
        const filas = tabla.querySelectorAll("tbody tr");

        filas.forEach(fila => {

            const numero = fila.cells[0]?.textContent.toLowerCase() || "";
            const nombre = fila.cells[1]?.textContent.toLowerCase() || "";

            fila.hidden = !numero.includes(filtro) && !nombre.includes(filtro);

        });

    });

});