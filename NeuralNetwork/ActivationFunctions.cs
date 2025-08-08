using System;

namespace Evolute.NeuralNetwork
{
    public static class ActivationFunctions
    {
        public static double Identity(double x)
        {
            return x;
        }
        public static double Sigmoid(double x)
        {
            return 1.0 / (1.0 + Math.Exp(-x));
        }
        public static double Tanh(double x)
        {
            return Math.Tanh(x);
        }
        public static double Relu(double x)
        {
            return x > 0 ? x : 0;
        }
        public static double LeakyRelu(double x, double alpha = 0.01)
        {
            return x > 0 ? x : alpha * x;
        }
    }
}


