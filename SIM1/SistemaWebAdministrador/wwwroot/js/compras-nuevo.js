
document.addEventListener("DOMContentLoaded", function () {

    const juridica = document.getElementById("juridica");
    const nombreEmpresa = document.getElementById("nombreEmpresa");

    const listaProductos = document.getElementById("listaProductos");
    const agregarProducto = document.getElementById("agregarProducto");


    // BUSCAR EMPRESA
    juridica.addEventListener("blur", async function () {

        const id = juridica.value.trim();

        nombreEmpresa.value = "";

        if (!/^\d{10}$/.test(id)) {
            return;
        }

        try {
            const respuesta = await fetch(
                `/Compras/BuscarProveedor?idJuridica=${encodeURIComponent(id)}`
            );

            const datos = await respuesta.json();

            if (datos.encontrado) {
                nombreEmpresa.value = datos.nombre;
            } else {
                alert(datos.mensaje);
            }

        } catch (error) {
            alert("Error al consultar la empresa.");
        }
    });


    // BUSCAR PRODUCTO
    listaProductos.addEventListener("blur", async function (e) {

        if (!e.target.classList.contains("codigoProducto")) {
            return;
        }

        const codigo = e.target.value.trim();

        const fila = e.target.closest("tr");
        const nombre = fila.querySelector(".nombreProducto");

        nombre.value = "";

        if (!/^\d{10}$/.test(codigo)) {
            return;
        }

        try {
            const respuesta = await fetch(
                `/Compras/BuscarProducto?numeroProducto=${encodeURIComponent(codigo)}`
            );

            const datos = await respuesta.json();

            if (datos.encontrado) {
                nombre.value = datos.nombre;
            } else {
                alert(datos.mensaje);
            }

        } catch (error) {
            alert("Error al consultar el producto.");
        }

    }, true);


    // AGREGAR PRODUCTO
    agregarProducto.addEventListener("click", function () {

        const fila = document.createElement("tr");

        fila.innerHTML = `
            <td>
                <input type="text"
                       name="noProductos"
                       class="form-control codigoProducto"
                       maxlength="10"
                       pattern="[0-9]{10}"
                       inputmode="numeric"
                       required />
            </td>

            <td>
                <input type="text"
                       class="form-control nombreProducto"
                       readonly />
            </td>

            <td>
                <input type="number"
                       name="cantidades"
                       class="form-control"
                       min="1"
                       required />
            </td>

            <td>
                <button type="button"
                        class="btn btn-danger btn-sm eliminarProducto">
                    Eliminar
                </button>
            </td>
        `;

        listaProductos.appendChild(fila);
    });


    // ELIMINAR PRODUCTO
    listaProductos.addEventListener("click", function (e) {

        if (e.target.classList.contains("eliminarProducto")) {

            const filas = listaProductos.querySelectorAll("tr");

            if (filas.length > 1) {
                e.target.closest("tr").remove();
            }
        }

    });

});
