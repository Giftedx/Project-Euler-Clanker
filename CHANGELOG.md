# Changelog

## Answer-key verification of Problems 131-138 (July 2026)

Problems 131-138 had been added without answer keys, and the `--verify` gate counted a
missing key as a pass — so five wrong solutions were riding green undetected. Each answer was
re-derived independently (from-scratch Python, cross-checked against direct brute force where
feasible) and the gate was made honest.

### Bug Fixes

- **Problem 132** (repunit factors): excluded only 5, not 3. `10 ≡ 1 (mod 3)` made it count 3 as
  a false factor and drop the true 40th prime. `843296` (was `683298`).
- **Problem 133** (primes never dividing R(10ⁿ)): omitted 3 from the seed sum (3 never divides
  R(10ⁿ) since the digit-sum 10ⁿ is not a multiple of 3). `453647705` (was `453647702`).
- **Problem 135 / 136** (x²−y²−z² over AP triples): the `a*(4d−a)` tally overflowed 32-bit int
  at the 10⁶ / 5·10⁷ scale in the negative start region. Reimplemented as a long divisor count.
  `4989` / `2544559` (were `5553` / `3847364`).
- **Problem 138** (isosceles h = b ± 1): modelled the wrong constraint (h = b/2 ± 1) and summed
  the wrong Pell sequence. Rebuilt on `L_{n+1} = 18·L_n − L_{n-1}`. `1118049290473932` (was `80780`).

### Gate

- `TestRunner` now records missing-answer-key solutions as **unverified** and fails the run
  (exit 1) instead of counting them as passed. Answer keys added for 131-138. Full `--verify`:
  **138 passed, 0 unverified**.

## Performance Optimization Pass (April 2026)

Comprehensive algorithmic optimization of all 60 Project Euler solutions, verified against known answers. Total execution time reduced from **640ms to 391ms (39% faster)** with 2 bug fixes.

### Bug Fixes

- **Problem 054** (Poker Hands): Fixed bit-packing overlap in one-pair hand ranking, and added ace-low straight (A-2-3-4-5) detection.
- **Problem 059** (XOR Decryption): Fixed missing data file path. Rewrote to use independent per-position key search — O(3 x 26) instead of O(26^3).

### Major Optimizations (2x+ speedup)

| Problem | Before | After | Speedup | Technique |
|---------|--------|-------|---------|-----------|
| 007 (10001st Prime) | 3.88ms | 0.30ms | 12.8x | Sieve-based enumeration instead of per-number `IsPrime()` calls |
| 038 (Pandigital Multiples) | 1.41ms | 0.18ms | 8.0x | Digit mask with integer arithmetic, no `StringBuilder` |
| 035 (Circular Primes) | 0.11ms | 0.02ms | 6.2x | Direct sieve array lookup instead of `ConcurrentDictionary` cache |
| 012 (Highly Divisible Triangle) | 2.86ms | 0.49ms | 5.9x | Smallest-prime-factor sieve for O(log n) divisor counting (Tau) |
| 004 (Largest Palindrome Product) | 0.13ms | 0.02ms | 5.8x | Descending search with early exit + divisibility-by-11 filter |
| 046 (Goldbach's Other Conjecture) | 0.49ms | 0.17ms | 2.9x | Sieve lookup replacing `Library.IsPrime()` calls |
| 052 (Permuted Multiples) | 2.39ms | 0.99ms | 2.4x | Digit signature via bit-shifted `long` instead of `SameDigits()` |
| 058 (Spiral Primes) | 2.41ms | 1.13ms | 2.1x | Deterministic Miller-Rabin primality with local cache |
| 008 (Largest Product in Series) | 0.04ms | 0.02ms | 2.1x | Direct character indexing instead of `Substring` allocation |

### Moderate Optimizations

| Problem | Before | After | Speedup | Technique |
|---------|--------|-------|---------|-----------|
| 048 (Self Powers) | 1.11ms | 0.74ms | 1.5x | `long` modular exponentiation replacing `BigInteger` |
| 050 (Consecutive Prime Sum) | 1.45ms | 1.25ms | 1.2x | Prefix sums with search by decreasing length |
| 060 (Prime Pair Sets) | 20.6ms | 17.2ms | 1.2x | Miller-Rabin for concatenation primality, `Dictionary` cache |
| 055 (Lychrel Numbers) | 1.58ms | 1.26ms | 1.3x | Simplified inline palindrome check without `HashSet` overhead |
| 051 (Prime Digit Replacements) | 4.35ms | 3.74ms | 1.2x | Iterate only 6-digit primes, use `int.PopCount` |
| 043 (Sub-string Divisibility) | 3.01ms | 2.76ms | 1.1x | Arithmetic accumulation during recursion instead of `long.Parse` |

### Infrastructure

- **Benchmark harness**: JIT warm-up (5 untimed runs), conditional GC collection, HTML/JSON report output.
- **Test runner**: `--verify` flag runs all 60 problems non-interactively with known-answer PASS/FAIL checking.
- **Data files**: Moved to `data/` directory with auto-copy via `.csproj`. Added missing `poker.txt`.
- **`.gitignore`**: Covers build output, IDE files, benchmark artifacts.

### Key Techniques Used

- **Sieve of Eratosthenes** for O(1) primality lookups up to known bounds
- **Smallest-prime-factor sieve** for O(log n) prime factorization / divisor counting
- **Deterministic Miller-Rabin** (witnesses 2,3,5,7) for large number primality — correct for all n < 3.2 billion
- **Modular arithmetic with `long`** to avoid `BigInteger` heap allocation
- **Bit manipulation** for digit signatures, pandigital checking, population count
- **Stack-allocated spans** for digit frequency arrays (no heap pressure)
- **Descending search with early termination** for maximum-finding problems
