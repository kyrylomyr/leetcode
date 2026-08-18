import random


def calcForNFamilies(n):
    girls = n
    boys = 0
    for i in range(n):
        boys = boys + calcForOneFamily()

    print(f"Girls: {girls}, boys: {boys}.")


def calcForOneFamily():
    boys = 0
    while True:
        x = random.randint(1, 2)
        if x == 1:
            boys = boys + 1
        else:
            return boys


calcForNFamilies(100000)
