import conversion


def test_getBitFlipCount_a_and_b_are_equal():
    result = conversion.getBitFlipCount(3, 3)
    assert result == 0


def test_getBitFlipCount_a_and_b_are_different():
    result = conversion.getBitFlipCount(0b11101, 0b01111)
    assert result == 2
