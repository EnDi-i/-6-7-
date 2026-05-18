using NumericalMethodsWPF;
using System;
using System.Collections.Generic;

public class Lab6_Euler
{
    public static List<(double t, double y)> Solve(double t0, double y0, double h, double tEnd, bool printSteps = false)
    {
        var points = new List<(double t, double y)> { (t0, y0) };
        double t = t0;
        double y = y0;
        int step = 1;

        if (printSteps)
            Console.WriteLine("=== ЛАБОРАТОРНА 6: УДОСКОНАЛЕНИЙ МЕТОД ЕЙЛЕРА ===");

        while (t < tEnd - 1e-9)
        {
            // y_{i+1/2} = y_i + (h/2) * f(t_i, y_i) [cite: 403]
            double f_ty = MathModels.F(t, y);
            double yHalf = y + (h / 2.0) * f_ty;

            // y_{i+1} = y_i + h * f(t_i + h/2, y_{i+1/2}) [cite: 404]
            double f_half = MathModels.F(t + h / 2.0, yHalf);
            double yNext = y + h * f_half;

            if (printSteps)
            {
                Console.WriteLine($"\nКрок {step}: t = {t + h:F2}");
                Console.WriteLine($"y_{step - 1 + 0.5} = {y:F4} + ({h}/2) * ({f_ty:F4}) = {yHalf:F4}");
                Console.WriteLine($"y_{step} = {y:F4} + {h} * ({f_half:F4}) = {yNext:F4}");
            }

            t += h;
            y = yNext;
            points.Add((t, y));
            step++;
        }

        if (printSteps) Console.WriteLine("================================================\n");
        return points;
    }
}