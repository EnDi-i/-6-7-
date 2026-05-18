using System;
using System.Linq;
using System.Windows;
using ScottPlot;
using ScottPlot.Plottables;

namespace NumericalMethodsWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Базове налаштування графіка при запуску
            MainPlot.Plot.XLabel("Час (t)");
            MainPlot.Plot.YLabel("Значення функції (y)");
            MainPlot.Plot.Title("Порівняння методів Ейлера та Хемінга");
            MainPlot.Refresh();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. Зчитуємо параметри з інтерфейсу
                double h = double.Parse(txtStep.Text);
                double tEnd = double.Parse(txtEnd.Text);
                double t0 = 0;
                double y0 = 1;

                // 2. Очищаємо графік перед новим розрахунком
                MainPlot.Plot.Clear();

                // 3. РОЗРАХУНОК 

                // 3.1. Точний розв'язок
                int exactSteps = 100;
                double[] tExact = new double[exactSteps];
                double[] yExact = new double[exactSteps];
                for (int i = 0; i < exactSteps; i++)
                {
                    tExact[i] = t0 + i * (tEnd - t0) / (exactSteps - 1);
                    yExact[i] = MathModels.ExactSolution(tExact[i]);
                }

                // 3.2. Лаб 6 (Ейлер)
                var eulerData = Lab6_Euler.Solve(t0, y0, h, tEnd, printSteps: false);
                double[] tEul = eulerData.Select(p => p.t).ToArray();
                double[] yEul = eulerData.Select(p => p.y).ToArray();

                // 3.3. Лаб 7 (Хеммінг з модифікатором)
                var hamData = Lab7_Hamming.Solve(t0, y0, h, tEnd, useModifier: true, printSteps: false);
                double[] tHam = hamData.Select(p => p.t).ToArray();
                double[] yHam = hamData.Select(p => p.y).ToArray();

                // ==========================================
                // 4. ДОДАВАННЯ НА ГРАФІК (Синтаксис ScottPlot 5)
                // ==========================================

                // Точний розв'язок (зелена лінія)
                var plotExact = MainPlot.Plot.Add.ScatterLine(tExact, yExact);
                plotExact.Color = ScottPlot.Colors.Green;
                plotExact.LineWidth = 2;
                plotExact.LegendText = "Точний розв'язок";

                // Ейлер (сині кружечки)
                var plotEuler = MainPlot.Plot.Add.Scatter(tEul, yEul);
                plotEuler.Color = ScottPlot.Colors.Blue;
                plotEuler.MarkerShape = ScottPlot.MarkerShape.OpenCircle;
                plotEuler.MarkerSize = 8;
                plotEuler.LegendText = "Лаб №6 (Ейлер)";

                // Хеммінг (червоні квадратики)
                var plotHamming = MainPlot.Plot.Add.Scatter(tHam, yHam);
                plotHamming.Color = ScottPlot.Colors.Red;
                plotHamming.MarkerShape = ScottPlot.MarkerShape.OpenSquare;
                plotHamming.MarkerSize = 8;
                plotHamming.LegendText = "Лаб №7 (Хеммінг)";

                // 5. Оновлення полотна
                MainPlot.Plot.ShowLegend();
                MainPlot.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка вводу: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}