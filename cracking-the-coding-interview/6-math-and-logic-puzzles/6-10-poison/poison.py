import math


class Bottle:
    id = 0
    poisoned = False

    def __init__(self, id):
        self.id = id


def splitToGroups(bottles, strips):
    groupSize = math.ceil(len(bottles) / strips)

    groups = []
    for i in range(strips):
        groupFrom = i * groupSize
        groupTo = (i + 1) * groupSize

        group = bottles[groupFrom:groupTo]
        if (len(group) == 0):
            break

        groups.append(group)

    return groups


def checkBottlesForPoison(bottles):
    return any(map(lambda b: b.poisoned, bottles))


def testGroupsOfBottles(groups):
    testResults = []
    for group in groups:
        testResults.append(checkBottlesForPoison(group))

    return testResults


def findPoisonedBottle(bottles, strips):
    negativeStrips = strips
    bottlesToCheck = bottles

    week = 0
    while len(bottlesToCheck) > 1:
        week = week + 1
        print(f'===== Week {week} =====')
        print(f'{len(bottlesToCheck)} bottles to test, {negativeStrips} strip left')

        groups = splitToGroups(bottlesToCheck, negativeStrips)
        print(f'Splitted bottles into {len(groups)} groups')

        testResults = testGroupsOfBottles(groups)
        poisonedGroup = next(i for i, g in enumerate(testResults) if g)
        print(f'Found poisong in the {poisonedGroup + 1} group of bottles')

        bottlesToCheck = groups[poisonedGroup]
        negativeStrips = negativeStrips - 1

    return bottlesToCheck[0]


bottles = [Bottle(i) for i in range(1000)]
print('>>> Lets put poison into bottle 771')
bottles[771].poisoned = True

foundBottle = findPoisonedBottle(bottles, 10)
print(f'>>> Found poison in the bottle {foundBottle.id}')
