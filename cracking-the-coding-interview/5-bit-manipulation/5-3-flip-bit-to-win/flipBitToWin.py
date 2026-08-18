def flipBit(num):
    if num == 0:
        return 1

    maxLength = 1
    previousLength = 0
    currentLength = 0

    while num > 0:
        if num & 1 == 1:
            currentLength += 1
        else:
            maxLength = max(maxLength, currentLength + previousLength + 1)
            previousLength = currentLength
            currentLength = 0
        num >>= 1

    maxLength = max(maxLength, currentLength + previousLength + 1)

    return maxLength
