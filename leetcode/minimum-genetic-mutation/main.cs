public class Solution
{
    private readonly char[] Genes = ['A', 'C', 'G', 'T'];

    private HashSet<string> Bank;
    private HashSet<string> Mutations;

    public int MinMutation(string startGene, string endGene, string[] bank)
    {
        Bank = new(bank);
        Bank.Add(startGene);

        Mutations = new(bank.Length + 1);

        return Mutate(startGene, endGene, 0);
    }

    private int Mutate(string mutation, string target, int steps)
    {
        if (mutation == target)
        {
            return steps;
        }

        Mutations.Add(mutation);

        if (Mutations.Count == Bank.Count)
        {
            return -1;
        }

        var builder = new StringBuilder(mutation);

        for (var m = 0; m < mutation.Length; m++)
        for (var g = 0; g < Genes.Length; g++)
        {
            var gene = builder[m];
            if (gene == Genes[g])
            {
                continue;
            }

            builder[m] = Genes[g];
            var nextMutation = builder.ToString();
            builder[m] = gene;

            if (Bank.Contains(nextMutation) && !Mutations.Contains(nextMutation))
            {
                var totalSteps = Mutate(nextMutation, target, steps + 1);
                if (totalSteps == -1)
                {
                    continue;
                }

                return totalSteps;
            }
        }

        return -1;
    }
}
