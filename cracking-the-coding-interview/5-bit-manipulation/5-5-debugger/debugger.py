def isPowerOf2(num):
    if num <= 0:
        raise ValueError("num must be positive")

    return num & (num - 1) == 0
