import flipBitToWin


def test_flipBit_num_is_0():
    result = flipBitToWin.flipBit(0)
    assert result == 1


def test_flipBit_num_has_single_sequence():
    result = flipBitToWin.flipBit(6)
    assert result == 3


def test_flipBit_num_has_single_sequence_from_beginning():
    result = flipBitToWin.flipBit(7)
    assert result == 4


def test_flipBit_num_has_few_valid_sequences():
    result = flipBitToWin.flipBit(0b11011101111)
    assert result == 8


def test_flipBit_num_has_0_sequence_in_the_middle():
    result = flipBitToWin.flipBit(0b11011001111)
    assert result == 5
