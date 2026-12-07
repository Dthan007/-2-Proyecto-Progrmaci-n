
document.addEventListener("DOMContentLoaded", function () {

    const filtro = document.getElementById("filtroProveedores");
    const tabla = document.getElementById("tablaProveedores");

    if (!filtro || !tabla) return;

    filtro.addEventListener("input", function () {

        const texto = filtro.value.toLowerCase().trim();
        const filas = tabla.querySelectorAll("tbody tr");

        filas.forEach(function (fila) {

            const contenido = fila.textContent.toLowerCase();

            fila.style.display = contenido.includes(texto) ? "" : "none";

        });

    });

});
