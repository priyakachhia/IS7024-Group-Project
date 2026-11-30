// Draws the three charts on the Analyze page. Runs only when the page has chart data.
(function () {
    var dataElement = document.getElementById("analyze-chart-data");
    if (!dataElement || typeof Chart === "undefined") {
        return;
    }

    var data = JSON.parse(dataElement.textContent);

    // The catch-all bar is gray so it is not mistaken for a real crime type.
    var OTHER_LABEL = "All other offenses";
    var TYPE_COLOR = "#3b82f6";
    var OTHER_COLOR = "#9ca3af";

    // Clearer names for crime types the city abbreviates.
    var FRIENDLY_NAMES = {
        "Burglary/BE": "Burglary / Breaking & Entering"
    };

    function hasData(values) {
        return Array.isArray(values) && values.length > 0;
    }

    // If there is nothing to draw, show a short message instead of an empty chart.
    function showEmpty(canvasId) {
        var box = document.getElementById(canvasId).parentElement;
        box.innerHTML = '<p class="analyze-chart-empty">No data for this period.</p>';
    }

    // "Jan 2025" becomes "Jan" when every month is in the same year.
    function shortLabels(labels) {
        var sameYear = labels.every(function (l) { return l.slice(-4) === labels[0].slice(-4); });
        return sameYear ? labels.map(function (l) { return l.slice(0, 3); }) : labels;
    }

    function barChart(canvasId, labels, values, color, label) {
        if (!hasData(values)) {
            showEmpty(canvasId);
            return;
        }

        new Chart(document.getElementById(canvasId), {
            type: "bar",
            data: {
                labels: shortLabels(labels),
                datasets: [{
                    label: label,
                    data: values,
                    backgroundColor: color,
                    borderRadius: 3
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: { legend: { display: false } },
                scales: {
                    x: { grid: { display: false } },
                    y: { beginAtZero: true, ticks: { precision: 0 } }
                }
            }
        });
    }

    barChart("analyzeCrimeTrend", data.crimeLabels, data.crimeValues, "#e53935", "Reported crimes");
    barChart("analyzePermitTrend", data.permitLabels, data.permitValues, "#3b82f6", "Building permits");

    if (!hasData(data.typeValues)) {
        showEmpty("analyzeCrimeType");
        return;
    }

    var total = data.typeValues.reduce(function (sum, n) { return sum + n; }, 0);

    // Each label shows the share, e.g. "Theft from Auto (14%)".
    var typeLabels = data.typeLabels.map(function (name, i) {
        var percent = Math.round(data.typeValues[i] / total * 100);
        var friendly = FRIENDLY_NAMES[name] || name;
        return friendly + " (" + percent + "%)";
    });

    var colors = data.typeLabels.map(function (name) {
        return name === OTHER_LABEL ? OTHER_COLOR : TYPE_COLOR;
    });

    // Writes the count at the end of each bar.
    var valueLabels = {
        id: "valueLabels",
        afterDatasetsDraw: function (chart) {
            var ctx = chart.ctx;
            var meta = chart.getDatasetMeta(0);
            ctx.save();
            ctx.font = "bold 13px sans-serif";
            ctx.fillStyle = "#0b1633";
            ctx.textAlign = "left";
            ctx.textBaseline = "middle";
            meta.data.forEach(function (bar, i) {
                ctx.fillText(data.typeValues[i].toLocaleString(), bar.x + 8, bar.y);
            });
            ctx.restore();
        }
    };

    // Horizontal bars: one bar per crime type, longest at the top.
    new Chart(document.getElementById("analyzeCrimeType"), {
        type: "bar",
        data: {
            labels: typeLabels,
            datasets: [{
                label: "Reported crimes",
                data: data.typeValues,
                backgroundColor: colors,
                borderRadius: 3
            }]
        },
        options: {
            indexAxis: "y",
            responsive: true,
            maintainAspectRatio: false,
            layout: { padding: { right: 40 } },
            plugins: {
                legend: { display: false },
                title: {
                    display: true,
                    text: "Total: " + total.toLocaleString() + " reported crimes",
                    color: "#6b7280",
                    font: { size: 13, weight: "normal" }
                },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            return context.parsed.x.toLocaleString() + " reported crimes";
                        }
                    }
                }
            },
            scales: {
                x: { beginAtZero: true, ticks: { precision: 0 } },
                y: { grid: { display: false } }
            }
        },
        plugins: [valueLabels]
    });
})();