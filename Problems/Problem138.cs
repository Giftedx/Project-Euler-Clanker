namespace Project_Euler.Problems;

public class Problem138 : Problem {
    public override object Solve() {
        return SumSmallest12L();
    }

    // Isosceles triangle: base b, equal legs L, height h to the base, with h = b ± 1
    // (the height is one unit off the base). From h^2 + (b/2)^2 = L^2 with b even this gives
    //   5b^2 ± 8b + 4 = (2L)^2,
    // a Pell-type relation whose leg values are L = 17, 305, 5473, 98209, ... satisfying
    //   L_{n+1} = 18*L_n - L_{n-1}   (seed L_0 = 1 degenerate, L_1 = 17).
    // (The earlier version modelled h = b/2 ± 1, the wrong constraint, and summed the negative-Pell
    // leg sequence instead — it returned 80780 rather than the sum of the twelve smallest legs.)
    // Sum the twelve smallest L; the 12th is ~1.1e15, so the total fits in a long.
    private long SumSmallest12L() {
        long prev = 1, cur = 17, sum = 0;
        for (int i = 0; i < 12; i++) {
            sum += cur;
            long next = 18 * cur - prev;
            prev = cur;
            cur = next;
        }
        return sum;
    }
}
