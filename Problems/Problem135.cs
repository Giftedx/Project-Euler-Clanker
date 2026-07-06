namespace Project_Euler.Problems;

public class Problem135 : Problem {
    public override object Solve() {
        return CountNWithExactly(10, 1_000_000);
    }

    // n = x^2 - y^2 - z^2 where x, y, z are consecutive terms of an arithmetic progression
    // (all positive integers). Writing the terms as x, x-e, x-2e (e > 0):
    //   n = x^2 - (x-e)^2 - (x-2e)^2 = (x-e)(5e-x).
    // Let f = x-e and g = 5e-x. Then f*g = n, f+g = 4e (so 4 | f+g), and the requirement
    // z = x-2e >= 1 becomes g <= 3f-4. So the number of solutions for a given n is
    //   #{ (f, g) : f*g = n, (f+g) % 4 == 0, g <= 3f-4 }.
    // (An earlier a*(4d-a) enumeration of this same count was correct in the small but held the
    // product in 32-bit int; at the 10^6 scale it overflowed in the negative start region and
    // corrupted the tally. This divisor form is long throughout.)
    private int CountNWithExactly(int target, int limit) {
        byte[] counts = new byte[limit];
        for (long f = 1; f < limit; f++) {
            for (long g = 1; f * g < limit; g++) {
                if ((f + g) % 4 == 0 && g <= 3 * f - 4) {
                    int n = (int)(f * g);
                    if (counts[n] < 255) counts[n]++;
                }
            }
        }
        int total = 0;
        for (int i = 1; i < limit; i++) if (counts[i] == target) total++;
        return total;
    }
}
