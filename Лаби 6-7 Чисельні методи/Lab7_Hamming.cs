using System;
using System.Collections.Generic;

public class Lab7_Hamming
{
    public static List<(double t, double y)> Solve(double t0, double y0, double h, double tEnd, bool useModifier, bool printSteps = false)
    {
        if (printSteps)
            Console.WriteLine($"=== ЛАБОРАТОРНА 7: МЕТОД ХЕМІНГА (Модифікатор: {useModifier}) ===");

        // Отримуємо перші 3 кроки методом Ейлера (точки з індексами 0, 1, 2, 3)
        var points = Lab6_Euler.Solve(t0, y0, h, t0 + 3 * h, printSteps: false);

        double pPrev = 0; // Змінна для зберігання реального прогнозу попереднього кроку
        int step = 4;

        while (points[^1].t < tEnd - 1e-9)
        {
            int k = points.Count - 1;
            double tNext = points[k].t + h;

            double f_k = MathModels.F(points[k].t, points[k].y);
            double f_k1 = MathModels.F(points[k - 1].t, points[k - 1].y);
            double f_k2 = MathModels.F(points[k - 2].t, points[k - 2].y);

            // 1. Прогноз (рахується завжди)
            double pNext = points[k - 3].y + (4 * h / 3.0) * (2 * f_k2 - f_k1 + 2 * f_k);

            // 2. Управляючий параметр (модифікатор)
            double mNext = pNext; // На 4-му кроці модифікатор дорівнює прогнозу

            // ВАЖЛИВО: Застосовуємо формулу модифікатора ТІЛЬКИ з 5-го кроку, бо на 4-му немає P_3
            if (useModifier && step >= 5)
            {
                mNext = pNext + 9.0 * (points[k].y - pPrev) / 121.0;
            }

            // 3. Коректор
            double fNext = MathModels.F(tNext, mNext);
            double yNext = (-points[k - 2].y + 9 * points[k].y) / 8.0 + (3 * h / 8.0) * (-f_k1 + 2 * f_k + fNext);

            // Вивід результатів
            if (printSteps)
            {
                Console.WriteLine($"\nКрок {step}: t = {tNext:F2}");
                Console.WriteLine($"Прогноз P_{step} = {pNext:F5}");

                // Виводимо модифікатор тільки якщо він реально розраховувався
                if (useModifier && step >= 5)
                {
                    Console.WriteLine($"Управляючий параметр m_{step} = {mNext:F5}");
                }

                Console.WriteLine($"Коректор y_{step} = {yNext:F5}");
            }

            points.Add((tNext, yNext));

            // Зберігаємо прогноз поточного кроку для використання його на НАСТУПНОМУ кроці (для модифікатора)
            pPrev = pNext;
            step++;
        }

        if (printSteps) Console.WriteLine("================================================\n");
        return points;
    }
}