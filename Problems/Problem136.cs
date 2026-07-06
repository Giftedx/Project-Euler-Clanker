namespace Project_Euler.Problems;

public class Problem136 : Problem {
    public override object Solve() {
        return CountNWithExactly(1, 50_000_000);
    }

    // Same count as P135 (see there for the derivation): the number of solutions of
    // n = x^2 - y^2 - z^2 over positive AP triples is #{ (f,g) : f*g=n, (f+g)%4==0, g <= 3f-4 }.
    // Here we want the n < 5*10^7 that have exactly one solution. long product throughout.
    private int CountNWithExactly(int target, int limit) {
        byte[] counts = new byte[limit];
        for (long f = 1; f < limit; f++) {
            for (long g = 1; f * g < limit; g++) {
                if ((f + g) % 4 == 0 && g <= 3 * f - 4) {
                    int n = (int)(f * g);
                    if (counts[n] < 3) counts[n]++;
                }
            }
        }
        int total = 0;
        for (int i = 1; i < limit; i++) if (counts[i] == target) total++;
        return total;
    }
}
