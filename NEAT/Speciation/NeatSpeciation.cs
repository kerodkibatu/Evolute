using System;
using System.Collections.Generic;
using System.Linq;
using Evolute.NEAT.Genes;

namespace Evolute.NEAT.Speciation
{
    public sealed class NeatSpeciation : ISpeciationStrategy<NeatGenome>
    {
        private readonly double _c1;
        private readonly double _c2;
        private readonly double _c3;
        private readonly double _compatibilityThreshold;

        public NeatSpeciation(double c1 = 1.0, double c2 = 1.0, double c3 = 0.4, double compatibilityThreshold = 3.0)
        {
            _c1 = c1;
            _c2 = c2;
            _c3 = c3;
            _compatibilityThreshold = compatibilityThreshold;
        }

        public double Distance(NeatGenome a, NeatGenome b)
        {
            var aConns = a.GetConnectionGenes().OrderBy(g => g.InnovationId).ToList();
            var bConns = b.GetConnectionGenes().OrderBy(g => g.InnovationId).ToList();

            int i = 0, j = 0;
            int disjoint = 0;
            int excess = 0;
            int matching = 0;
            double weightDiff = 0.0;

            int maxInnovA = aConns.Count > 0 ? aConns[^1].InnovationId : 0;
            int maxInnovB = bConns.Count > 0 ? bConns[^1].InnovationId : 0;
            int n = Math.Max(aConns.Count, bConns.Count);
            if (n < 20) n = 1; // normalization for small genomes

            while (i < aConns.Count && j < bConns.Count)
            {
                var ga = aConns[i];
                var gb = bConns[j];
                if (ga.InnovationId == gb.InnovationId)
                {
                    matching++;
                    weightDiff += Math.Abs(ga.Weight - gb.Weight);
                    i++; j++;
                }
                else if (ga.InnovationId < gb.InnovationId)
                {
                    disjoint++;
                    i++;
                }
                else
                {
                    disjoint++;
                    j++;
                }
            }

            while (i < aConns.Count)
            {
                excess++;
                i++;
            }
            while (j < bConns.Count)
            {
                excess++;
                j++;
            }

            double avgWeightDiff = matching > 0 ? weightDiff / matching : 0.0;
            return (_c1 * excess) / n + (_c2 * disjoint) / n + _c3 * avgWeightDiff;
        }

        public List<SpeciesGroup<NeatGenome>> Speciate(IEnumerable<NeatGenome> genomes, System.Random random)
        {
            var speciesList = new List<SpeciesGroup<NeatGenome>>();
            foreach (var genome in genomes)
            {
                bool assigned = false;
                foreach (var sp in speciesList)
                {
                    if (Distance(sp.Representative, genome) < _compatibilityThreshold)
                    {
                        sp.Add(genome);
                        assigned = true;
                        break;
                    }
                }
                if (!assigned)
                {
                    speciesList.Add(new SpeciesGroup<NeatGenome>(genome));
                }
            }
            return speciesList;
        }
    }
}


