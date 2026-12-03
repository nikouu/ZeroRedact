# ZeroRedact.Benchmark.Redactors.RedactCreditCardBenchmarks

> **Note**: These values are averaged across multiple benchmarks. They represent an overall view of the performance, not any one single redaction performance. Please see the [benchmarks folder](https://github.com/nikouu/ZeroRedact/tree/main/benchmarks) for per-test benchmarks.

<script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
<style>
    .chart-container {
        background: white;
        border-radius: 8px;
        padding: 20px;
        margin-bottom: 30px;
        box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }
    .chart-title {
        font-size: 18px;
        font-weight: 600;
        color: #555;
        margin-bottom: 15px;
        text-align: center;
    }
    table {
        width: 100%;
        border-collapse: collapse;
        background: white;
        border-radius: 8px;
        overflow: hidden;
        box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        margin-top: 30px;
    }
    th {
        background: #f8f9fa;
        padding: 12px;
        text-align: left;
        font-weight: 600;
        color: #333;
        border-bottom: 2px solid #dee2e6;
    }
    td {
        padding: 10px 12px;
        border-bottom: 1px solid #dee2e6;
    }
    tr:last-child td {
        border-bottom: none;
    }
    tr:hover {
        background: #f8f9fa;
    }
    .method-col {
        font-weight: 500;
        color: #495057;
    }
    .number-col {
        text-align: right;
      
    }
    h2 {
        margin-top: 40px;
        margin-bottom: 20px;
    }
    .section-group {
        margin-bottom: 60px;
    }
</style>

<div class="section-group">
    <h2>Duration Chart</h2>
    <div class="chart-container">
        <div class="chart-title">Duration (ns) Over Versions</div>
        <canvas id="durationChart_ZeroRedact_Benchmark_Redactors_RedactCreditCardBenchmarks"></canvas>
    </div>
    
    <h2>Duration Results</h2>
    <table>
        <thead>
            <tr>
                <th class="method-col">Method</th>
                <th class="number-col">2.1.0</th><th class="number-col">2.2.0</th><th class="number-col">2.3.0</th><th class="number-col">2.4.0</th><th class="number-col">2.4.1</th><th class="number-col">3.0.0</th><th class="number-col">3.0.1</th><th class="number-col">3.0.2</th>
            </tr>
        </thead>
        <tbody>
            <tr><td class="method-col">RedactCreditCard_String</td><td class="number-col">22.818 ns</td><td class="number-col">20.856 ns</td><td class="number-col">22.835 ns</td><td class="number-col">22.711 ns</td><td class="number-col">18.239 ns</td><td class="number-col">13.510 ns</td><td class="number-col">12.836 ns</td><td class="number-col">13.223 ns</td></tr><tr><td class="method-col">RedactCreditCard_ReadOnlySpan</td><td class="number-col">22.659 ns</td><td class="number-col">22.752 ns</td><td class="number-col">23.455 ns</td><td class="number-col">22.939 ns</td><td class="number-col">23.244 ns</td><td class="number-col">13.955 ns</td><td class="number-col">13.987 ns</td><td class="number-col">13.645 ns</td></tr>
        </tbody>
    </table>
</div>

<div class="section-group">
    <h2>Memory Allocation Chart</h2>
    <div class="chart-container">
        <div class="chart-title">Allocated Memory (bytes) Over Versions</div>
        <canvas id="memoryChart_ZeroRedact_Benchmark_Redactors_RedactCreditCardBenchmarks"></canvas>
    </div>
    
    <h2>Memory Allocation Results</h2>
    <table>
        <thead>
            <tr>
                <th class="method-col">Method</th>
                <th class="number-col">2.1.0</th><th class="number-col">2.2.0</th><th class="number-col">2.3.0</th><th class="number-col">2.4.0</th><th class="number-col">2.4.1</th><th class="number-col">3.0.0</th><th class="number-col">3.0.1</th><th class="number-col">3.0.2</th>
            </tr>
        </thead>
        <tbody>
            <tr><td class="method-col">RedactCreditCard_String</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td></tr><tr><td class="method-col">RedactCreditCard_ReadOnlySpan</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td><td class="number-col">56 B</td></tr>
        </tbody>
    </table>
</div>

<script>
    const versions_ZeroRedact_Benchmark_Redactors_RedactCreditCardBenchmarks = ["2.1.0", "2.2.0", "2.3.0", "2.4.0", "2.4.1", "3.0.0", "3.0.1", "3.0.2"];
    
    // Duration Chart
    new Chart(document.getElementById('durationChart_ZeroRedact_Benchmark_Redactors_RedactCreditCardBenchmarks'), {
        type: 'line',
        data: {
            labels: versions_ZeroRedact_Benchmark_Redactors_RedactCreditCardBenchmarks,
            datasets: [
            {
                label: 'RedactCreditCard_String',
                data: [22.82, 20.86, 22.83, 22.71, 18.24, 13.51, 12.84, 13.22],
                borderColor: '#FF6384',
                backgroundColor: '#FF638433',
                tension: 0.1
            },
            {
                label: 'RedactCreditCard_ReadOnlySpan',
                data: [22.66, 22.75, 23.46, 22.94, 23.24, 13.95, 13.99, 13.65],
                borderColor: '#36A2EB',
                backgroundColor: '#36A2EB33',
                tension: 0.1
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: {
                    position: 'top',
                },
                tooltip: {
                    callbacks: {
                        label: function(context) {
                            return context.dataset.label + ': ' + context.parsed.y.toFixed(2) + ' ns';
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    title: {
                        display: true,
                        text: 'Mean Duration (ns)'
                    }
                },
                x: {
                    title: {
                        display: true,
                        text: 'Version'
                    }
                }
            }
        }
    });
    
    // Memory Chart
    new Chart(document.getElementById('memoryChart_ZeroRedact_Benchmark_Redactors_RedactCreditCardBenchmarks'), {
        type: 'line',
        data: {
            labels: versions_ZeroRedact_Benchmark_Redactors_RedactCreditCardBenchmarks,
            datasets: [
            {
                label: 'RedactCreditCard_String',
                data: [56, 56, 56, 56, 56, 56, 56, 56],
                borderColor: '#FF6384',
                backgroundColor: '#FF638433',
                tension: 0.1
            },
            {
                label: 'RedactCreditCard_ReadOnlySpan',
                data: [56, 56, 56, 56, 56, 56, 56, 56],
                borderColor: '#36A2EB',
                backgroundColor: '#36A2EB33',
                tension: 0.1
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: {
                    position: 'top',
                },
                tooltip: {
                    callbacks: {
                        label: function(context) {
                            return context.dataset.label + ': ' + context.parsed.y + ' bytes';
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    title: {
                        display: true,
                        text: 'Bytes Allocated Per Operation'
                    }
                },
                x: {
                    title: {
                        display: true,
                        text: 'Version'
                    }
                }
            }
        }
    });
</script>