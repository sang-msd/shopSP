// Set new default font family and font color to mimic Bootstrap's default styling
Chart.defaults.global.defaultFontFamily = 'Nunito', '-apple-system,system-ui,BlinkMacSystemFont,"Segoe UI",Roboto,"Helvetica Neue",Arial,sans-serif';
Chart.defaults.global.defaultFontColor = '#e0e0e0';

// Pie Chart Example
var ctx = document.getElementById("myPieChart");
var myPieChart = new Chart(ctx, {
  type: 'doughnut',
  data: {
    labels: ["Giao thành công", "Bị huỷ"],
    datasets: [{
      data: [80, 20], // Thay bằng dữ liệu thực tế nếu có
      backgroundColor: ['#22c55e', '#ef4444'], // xanh lá, đỏ tươi
      borderWidth: 0, // Không viền
    }],
  },
  options: {
    maintainAspectRatio: false,
    cutoutPercentage: 70, // Độ dày vòng tròn
    legend: {
      display: true,
      position: 'bottom',
      labels: {
        fontColor: '#e0e0e0',
        fontSize: 14,
        fontStyle: 'bold',
        boxWidth: 16,
        padding: 20
      }
    },
    tooltips: {
      enabled: true,
      backgroundColor: '#232526',
      bodyFontColor: '#fff',
      borderColor: '#444',
      borderWidth: 1,
      xPadding: 15,
      yPadding: 15,
      displayColors: false,
      caretPadding: 10,
    },
  },
});
