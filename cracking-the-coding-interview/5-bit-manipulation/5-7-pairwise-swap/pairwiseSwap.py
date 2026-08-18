def swap(num):
    if num > 0xFFFFFFFF or num < 0:
        raise ValueError("Number must be positive Integer 32-bit")

    oddBits = num & 0xAAAAAAAA
    evenBits = num & 0x55555555
    return (evenBits << 1) | (oddBits >> 1)
