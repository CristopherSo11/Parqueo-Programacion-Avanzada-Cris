document.addEventListener("DOMContentLoaded", () => {
    const tipoAutomovil = document.getElementById("tipoAutomovil");
    const btnConsultar = document.getElementById("btnConsultar");
    const tablaAutomoviles = document.getElementById("tablaAutomoviles");
    const tablaIngresos = document.getElementById("tablaIngresos");
    const panelIngresos = document.getElementById("panelIngresos");
    const tituloIngresos = document.getElementById("tituloIngresos");
    const mensajeConsulta = document.getElementById("mensajeConsulta");

    const formatoNumero = new Intl.NumberFormat("es-CR", {
        maximumFractionDigits: 2
    });

    const formatoMonto = new Intl.NumberFormat("es-CR", {
        style: "currency",
        currency: "CRC"
    });

    function mostrarMensaje(texto, tipo = "info") {
        mensajeConsulta.textContent = texto;
        mensajeConsulta.className = `alert alert-${tipo}`;
    }

    function ocultarMensaje() {
        mensajeConsulta.className = "alert alert-info d-none";
        mensajeConsulta.textContent = "";
    }

    function crearCelda(fila, contenido) {
        const celda = document.createElement("td");
        celda.textContent = contenido;
        fila.appendChild(celda);
        return celda;
    }

    function formatearFecha(fecha) {
        if (!fecha) return "Sin registrar";

        const valor = new Date(fecha);

        if (Number.isNaN(valor.getTime())) {
            return "Fecha inválida";
        }

        return valor.toLocaleString("es-CR");
    }

    function mostrarFilaVacia(tabla, columnas, mensaje) {
        tabla.replaceChildren();

        const fila = document.createElement("tr");
        const celda = crearCelda(fila, mensaje);

        celda.colSpan = columnas;
        celda.className = "text-center text-muted";

        tabla.appendChild(fila);
    }

    async function consultarAutomoviles() {
        const tipo = tipoAutomovil.value;

        panelIngresos.classList.add("d-none");
        ocultarMensaje();

        if (!tipo) {
            mostrarMensaje("Seleccione un tipo de automóvil.", "warning");
            return;
        }

        btnConsultar.disabled = true;
        btnConsultar.textContent = "Consultando...";

        mostrarFilaVacia(
            tablaAutomoviles, 6, "Cargando automóviles..."
        );

        try {
            const url = `/Consulta/AutomovilesPorTipo?tipo=${encodeURIComponent(tipo)}`;
            const respuesta = await fetch(url);

            if (!respuesta.ok) {
                throw new Error("No se pudieron consultar los automóviles.");
            }

            const automoviles = await respuesta.json();

            tablaAutomoviles.replaceChildren();

            if (!Array.isArray(automoviles) || automoviles.length === 0) {
                mostrarFilaVacia(
                    tablaAutomoviles, 6,
                    "No se encontraron automóviles de este tipo."
                );
                return;
            }

            for (const auto of automoviles) {
                const fila = document.createElement("tr");

                crearCelda(fila, auto.id);
                crearCelda(fila, auto.fabricante ?? "");
                crearCelda(fila, auto.anio ?? "");
                crearCelda(fila, auto.color ?? "");
                crearCelda(fila, auto.tipo ?? "");

                const celdaAccion = document.createElement("td");
                const boton = document.createElement("button");

                boton.type = "button";
                boton.className = "btn btn-outline-primary btn-sm";
                boton.textContent = "Ver ingresos";

                boton.addEventListener("click", () => {
                    consultarIngresos(auto.id, auto.fabricante);
                });

                celdaAccion.appendChild(boton);
                fila.appendChild(celdaAccion);
                tablaAutomoviles.appendChild(fila);
            }

            mostrarMensaje(
                `Se encontraron ${automoviles.length} automóvil(es).`,
                "success"
            );
        } catch (error) {
            mostrarFilaVacia(
                tablaAutomoviles, 6,
                "No fue posible cargar los automóviles."
            );

            mostrarMensaje(error.message, "danger");
        } finally {
            btnConsultar.disabled = false;
            btnConsultar.textContent = "Consultar";
        }
    }

    async function consultarIngresos(idAutomovil, fabricante) {
        panelIngresos.classList.remove("d-none");

        tituloIngresos.textContent =
            `Ingresos del automóvil #${idAutomovil} - ${fabricante}`;

        mostrarFilaVacia(
            tablaIngresos, 7, "Cargando ingresos..."
        );

        try {
            const url =
                `/Consulta/IngresosPorAutomovil?idAutomovil=${encodeURIComponent(idAutomovil)}`;

            const respuesta = await fetch(url);

            if (!respuesta.ok) {
                throw new Error("No se pudieron consultar los ingresos.");
            }

            const ingresos = await respuesta.json();

            tablaIngresos.replaceChildren();

            if (!Array.isArray(ingresos) || ingresos.length === 0) {
                mostrarFilaVacia(
                    tablaIngresos, 7,
                    "Este automóvil no tiene ingresos registrados."
                );
                return;
            }

            for (const ingreso of ingresos) {
                const fila = document.createElement("tr");

                const parqueo = ingreso.idParqueoNavigation;
                const nombreParqueo = parqueo?.nombre
                    ? `${parqueo.nombre} (#${ingreso.idParqueo})`
                    : `Parqueo #${ingreso.idParqueo}`;

                crearCelda(fila, ingreso.consecutivo);
                crearCelda(fila, nombreParqueo);
                crearCelda(fila, formatearFecha(ingreso.fechaHoraEntrada));
                crearCelda(fila, formatearFecha(ingreso.fechaHoraSalida));

                crearCelda(
                    fila,
                    ingreso.duracionMinutos == null
                        ? "Pendiente"
                        : formatoNumero.format(ingreso.duracionMinutos)
                );

                crearCelda(
                    fila,
                    ingreso.duracionHoras == null
                        ? "Pendiente"
                        : formatoNumero.format(ingreso.duracionHoras)
                );

                crearCelda(
                    fila,
                    ingreso.montoTotal == null
                        ? "Pendiente"
                        : formatoMonto.format(ingreso.montoTotal)
                );

                tablaIngresos.appendChild(fila);
            }
        } catch (error) {
            mostrarFilaVacia(
                tablaIngresos, 7,
                "No fue posible cargar los ingresos."
            );

            mostrarMensaje(error.message, "danger");
        }
    }

    btnConsultar.addEventListener("click", consultarAutomoviles);
});
