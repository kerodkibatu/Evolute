using System;
using Evolute.Core;
using Evolute.NEAT;
using Evolute.Simulation;
using Evolute.Utilities;

namespace Evolute.Examples
{
    public class XorFitnessFunction : IFitnessFunction
    {
        private readonly (double[] inputs, double[] expected)[] _testCases =
        [
            ([0d, 0d], [0d]),
            ([0d, 1d], [1d]),
            ([1d, 0d], [1d]),
            ([1d, 1d], [0d])
        ];

        public double Evaluate(IGenome genome)
        {
            var neatGenome = (NeatGenome)genome;
            double error = 0.0;
            foreach (var (inputs, expected) in _testCases)
            {
                var outputs = neatGenome.Network.Evaluate(inputs);
                error += Math.Pow(outputs[0] - expected[0], 2);
            }
            return 1.0 / (1.0 + error);
        }

        public (double[] inputs, double[] expected)[] TestCases => _testCases;
    }

    public static class XorExample
    {
        public static void Run()
        {
            var population = new NeatPopulation(size: 200, inputCount: 2, outputCount: 1);

            var fitnessFunction = new XorFitnessFunction();
            population.EvolveAsync(fitnessFunction, generations: 80).GetAwaiter().GetResult();

            var bestGenome = population.BestGenome();
            Console.WriteLine($"Best Fitness: {bestGenome?.Fitness:F6}");

            var neatGenome = bestGenome!;
            foreach (var (inputs, expected) in fitnessFunction.TestCases)
            {
                var outputs = neatGenome.Network.Evaluate(inputs);
                Console.WriteLine($"Input: [{string.Join(", ", inputs)}], Output: {outputs[0]:F4}, Expected: {expected[0]}");
            }
        }
    }
}


