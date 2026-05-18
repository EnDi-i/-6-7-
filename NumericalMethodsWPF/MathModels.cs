using System;

public static class MathModels
{
    // Диференційне рівняння: y' = t^2 - y
    public static double F(double t, double y) => t * t - y;

    // Точний розв'язок: y(t) = -e^(-t) + t^2 - 2t + 2
    public static double ExactSolution(double t) =>
        -Math.Exp(-t) + t * t - 2 * t + 2;
}