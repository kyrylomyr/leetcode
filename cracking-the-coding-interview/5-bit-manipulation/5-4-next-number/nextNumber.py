def getNext(num):
    if num <= 0:
        raise ValueError("num must be positive")

    zerosCount, temp = calcTrailingBits(num, 0)
    onesCount, temp = calcTrailingBits(temp, 1)
    bitToSet = zerosCount + onesCount

    num |= (1 << bitToSet)
    num &= ~((1 << bitToSet) - 1)
    num |= (1 << (onesCount - 1)) - 1

    return num


def getPrevious(num):
    if num <= 0:
        raise ValueError("num must be positive")

    onesCount, temp = calcTrailingBits(num, 1)
    zerosCount, temp = calcTrailingBits(temp, 0)
    bitToUnset = zerosCount + onesCount

    num &= ~0 << (bitToUnset + 1)
    mask = (1 << (onesCount + 1)) - 1
    num |= mask << (zerosCount - 1)

    return num


def calcTrailingBits(num, bit):
    count = 0
    while num & 1 == bit and num != 0:
        count += 1
        num >>= 1
    return count, num
