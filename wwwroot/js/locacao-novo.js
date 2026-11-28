(function () {
    "use strict";

    function formatarMoedaCentavos(totalCentavos) {
        const reais = (totalCentavos / 100).toFixed(2).replace(".", ",");
        return "R$ " + reais;
    }

    function atualizarTotal() {
        const checkboxes = document.querySelectorAll('input[name="ExemplaresSelecionados"]:checked');
        let totalCentavos = 0;

        checkboxes.forEach(function (checkbox) {
            const centavos = Number.parseInt(checkbox.getAttribute("data-valor-centavos") || "0", 10);
            if (!Number.isNaN(centavos)) {
                totalCentavos += centavos;
            }
        });

        const totalEl = document.getElementById("valorTotal");
        if (totalEl) {
            totalEl.textContent = formatarMoedaCentavos(totalCentavos);
        }
    }

    document.addEventListener("DOMContentLoaded", function () {
        const checkboxes = document.querySelectorAll('input[name="ExemplaresSelecionados"]');
        checkboxes.forEach(function (checkbox) {
            checkbox.addEventListener("change", atualizarTotal);
        });
        atualizarTotal();
    });
})();
