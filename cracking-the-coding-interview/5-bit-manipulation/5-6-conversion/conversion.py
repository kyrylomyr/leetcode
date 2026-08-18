def getBitFlipCount(a, b):
    if a == b:
        return 0

    x = a ^ b

    count = 0
    while x != 0:
        x = x & (x - 1)
        count += 1

    return count
