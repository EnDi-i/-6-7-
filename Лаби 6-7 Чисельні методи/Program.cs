using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ScottPlot;

namespace ConsoleNumericalMethods
{
    class Program
    {
        static void Main()
        {
            //Очищення старих файлів (усі 6 можливих)
            string[] oldFiles = {
                "Lab6_Euler_Normal.png", "Lab6_Euler_Zoomed.png",
                "Lab7_Hamming_h0.6_Normal.png", "Lab7_Hamming_h0.6_Zoomed.png",
                "Lab7_Hamming_h1.2_Normal.png", "Lab7_Hamming_h1.2_Zoomed.png"
            };
            foreach (var file in oldFiles)
            {
                if (File.Exists(file)) File.Delete(file);
            }

            double t0 = 0, y0 = 1, tEnd = 5;

            // 1. ВИВІД РУЧНОГО РОЗВ'ЯЗКУ
            Console.WriteLine("--- МОДЕЛЮВАННЯ РУЧНИХ РОЗРАХУНКІВ (h = 0.1) ---\n");
            Lab6_Euler.Solve(t0, y0, 0.1, t0 + 0.3, printSteps: true);
            Lab7_Hamming.Solve(t0, y0, 0.1, t0 + 0.5, useModifier: true, printSteps: true);

            // 2. ГЕНЕРАЦІЯ ГРАФІКІВ
            Console.WriteLine("Генерую 6 графіків (3 звичайних + 3 зазумлених)...");

            double[] tExact = GenerateLinearSpace(t0, tEnd, 100);
            double[] yExact = tExact.Select(MathModels.ExactSolution).ToArray();

            // ГРАФІК 1: Лаб 6 (Ейлер)
 
            var euler_h1 = Lab6_Euler.Solve(t0, y0, 0.1, tEnd);
            var euler_h2 = Lab6_Euler.Solve(t0, y0, 0.05, tEnd);

            Plot plt6 = new Plot();
            plt6.Title("Лабораторна 6: Ейлер");
            plt6.XLabel("t"); plt6.YLabel("y");

            var pExact6 = plt6.Add.ScatterLine(tExact, yExact);
            pExact6.Color = Colors.Green; pExact6.LineWidth = 2; pExact6.LegendText = "Точний розв'язок";

            var pEul1 = plt6.Add.Scatter(euler_h1.Select(p => p.t).ToArray(), euler_h1.Select(p => p.y).ToArray());
            pEul1.Color = Colors.Blue; pEul1.MarkerShape = MarkerShape.OpenCircle; pEul1.LegendText = "Крок h = 0.1";

            var pEul2 = plt6.Add.Scatter(euler_h2.Select(p => p.t).ToArray(), euler_h2.Select(p => p.y).ToArray());
            pEul2.Color = Colors.Red; pEul2.MarkerShape = MarkerShape.OpenSquare; pEul2.MarkerSize = 4; pEul2.LegendText = "Крок h/2 = 0.05";

            plt6.ShowLegend();

            // Зберігаємо нормальний
            plt6.SavePng("Lab6_Euler_Normal.png", 800, 600);

            // Застосовуємо МІКРО-ЗУМ (точка t = 1.5) і зберігаємо зазумлений
            plt6.Axes.SetLimits(left: 1.4, right: 1.6, bottom: 1.00, top: 1.05);
            plt6.Title("Лабораторна 6: Ейлер (Мікро-зум t: 1.4..1.6)");
            plt6.SavePng("Lab6_Euler_Zoomed.png", 800, 600);

            // ГРАФІК 2: Лаб 7 (h=0.6)
            var ham_06_noMod = Lab7_Hamming.Solve(t0, y0, 0.6, tEnd, useModifier: false);
            var ham_06_Mod = Lab7_Hamming.Solve(t0, y0, 0.6, tEnd, useModifier: true);

            Plot plt7a = new Plot();
            plt7a.Title("Лабораторна 7: Хеммінг h=0.6");
            plt7a.XLabel("t"); plt7a.YLabel("y");

            var pExact7a = plt7a.Add.ScatterLine(tExact, yExact);
            pExact7a.Color = Colors.Green; pExact7a.LineWidth = 2; pExact7a.LegendText = "Точний розв'язок";

            var p7a_noMod = plt7a.Add.Scatter(ham_06_noMod.Select(p => p.t).ToArray(), ham_06_noMod.Select(p => p.y).ToArray());
            p7a_noMod.Color = Colors.Blue; p7a_noMod.MarkerShape = MarkerShape.OpenCircle; p7a_noMod.MarkerSize = 8; p7a_noMod.LegendText = "Без упр. параметра";

            var p7a_Mod = plt7a.Add.Scatter(ham_06_Mod.Select(p => p.t).ToArray(), ham_06_Mod.Select(p => p.y).ToArray());
            p7a_Mod.Color = Colors.Red; p7a_Mod.MarkerShape = MarkerShape.OpenSquare; p7a_Mod.MarkerSize = 8; p7a_Mod.LegendText = "З упр. параметром";

            plt7a.ShowLegend();

            // Зберігаємо нормальний
            plt7a.SavePng("Lab7_Hamming_h0.6_Normal.png", 800, 600);

            // Застосовуємо МІКРО-ЗУМ (кінець графіка t = 5) і зберігаємо зазумлений
            plt7a.Axes.SetLimits(left: 4.8, right: 5.1, bottom: 16.9, top: 17.5);
            plt7a.Title("Лабораторна 7: Хеммінг h=0.6 (Мікро-зум t: 4.8..5.1)");
            plt7a.SavePng("Lab7_Hamming_h0.6_Zoomed.png", 800, 600);

            // ГРАФІК 3: Лаб 7 (h=1.2)
            var ham_12_noMod = Lab7_Hamming.Solve(t0, y0, 1.2, tEnd, useModifier: false);
            var ham_12_Mod = Lab7_Hamming.Solve(t0, y0, 1.2, tEnd, useModifier: true);

            Plot plt7b = new Plot();
            plt7b.Title("Лабораторна 7: Хеммінг h=1.2");
            plt7b.XLabel("t"); plt7b.YLabel("y");

            var pExact7b = plt7b.Add.ScatterLine(tExact, yExact);
            pExact7b.Color = Colors.Green; pExact7b.LineWidth = 2; pExact7b.LegendText = "Точний розв'язок";

            var p7b_noMod = plt7b.Add.Scatter(ham_12_noMod.Select(p => p.t).ToArray(), ham_12_noMod.Select(p => p.y).ToArray());
            p7b_noMod.Color = Colors.Blue; p7b_noMod.MarkerShape = MarkerShape.OpenCircle; p7b_noMod.MarkerSize = 8; p7b_noMod.LegendText = "Без упр. параметра";

            var p7b_Mod = plt7b.Add.Scatter(ham_12_Mod.Select(p => p.t).ToArray(), ham_12_Mod.Select(p => p.y).ToArray());
            p7b_Mod.Color = Colors.Red; p7b_Mod.MarkerShape = MarkerShape.OpenSquare; p7b_Mod.MarkerSize = 8; p7b_Mod.LegendText = "З упр. параметром";

            plt7b.ShowLegend();

            // Зберігаємо нормальний
            plt7b.SavePng("Lab7_Hamming_h1.2_Normal.png", 800, 600);

            // Обрізаємо стрибки по осі Y і зберігаємо зазумлений
            plt7b.Axes.SetLimits(left: 0, right: 5.1, bottom: -2, top: 25);
            plt7b.Title("Лабораторна 7: Хеммінг h=1.2 (Обмеження осі Y: -2..25)");
            plt7b.SavePng("Lab7_Hamming_h1.2_Zoomed.png", 800, 600);

            Console.WriteLine("Готово! Всі 6 графіків (нормальні та мікро-зум) успішно згенеровані.");
            Console.ReadLine();
        }

        static double[] GenerateLinearSpace(double start, double end, int count)
        {
            double[] result = new double[count];
            double step = (end - start) / (count - 1);
            for (int i = 0; i < count; i++) result[i] = start + i * step;
            return result;
        }
    }
}
