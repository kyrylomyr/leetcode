def toBinaryString(num):
    if num < 0 or num >= 1:
        raise ValueError("num must be in range [0, 1)")

    if num == 0:
        return "0.0"

    binaryString = "0."
    while num > 0:
        if len(binaryString) > 32:
            break

        result = num * 2
        if result >= 1:
            binaryString += "1"
            num = result - 1
        else:
            binaryString += "0"
            num = result

    return binaryString
