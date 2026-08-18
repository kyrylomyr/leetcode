def drawLine(screen, width, x1, x2, y):
    if not screen:
        raise ValueError("Screen must be not empty")

    if width <= 0:
        raise ValueError("Width must be positive")

    if width > len(screen) * 8:
        raise ValueError("Width is too big for the screen")

    if x1 < 0 or x1 >= width:
        raise ValueError("x1 must be in range [0, width)")

    if x2 < 0 or x2 >= width:
        raise ValueError("x2 must be in range [0, width)")

    if y < 0 or y >= len(screen) * 8 / width:
        raise ValueError("y must be in range [0, height)")

    if x1 > x2:
        x1, x2 = x2, x1

    yIndex = y * width // 8
    x1Index = yIndex + x1 // 8
    x2Index = yIndex + x2 // 8

    for i in range(x1Index + 1, x2Index):
        screen[i] = 0xFF

    if x1Index == x2Index:
        screen[x1Index] = 0xFF >> (8 - (x2 - x1 + 1)) << (8 - x2 % 8 - 1)
    else:
        screen[x1Index] = 0xFF >> (x1 % 8)
        screen[x2Index] = (0xFF << (8 - x2 % 8 - 1)) & 0xFF
