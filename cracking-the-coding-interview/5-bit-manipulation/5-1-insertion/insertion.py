def insert(n, m, i, j):
    if i > j:
        raise ValueError("i must be less than or equal to j")
    if i < 0 or j > 31:
        raise ValueError("i and j must be between 0 and 31")

    ijMask = ((1 << 32) - 1) << (j - i + 1)
    if m & ijMask:
        raise ValueError("m doesn't fit into bits range i-j")

    mask = ~(~ijMask << i)
    return (n & mask) | (m << i)
