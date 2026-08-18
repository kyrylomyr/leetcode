import pytest
import nextNumber


def test_getNext_num_is_negative():
    with pytest.raises(ValueError, match="num must be positive"):
        nextNumber.getNext(-5)


def test_getPrevious_num_is_negative():
    with pytest.raises(ValueError, match="num must be positive"):
        nextNumber.getPrevious(-2)


def test_getNext_num_is_zero():
    with pytest.raises(ValueError, match="num must be positive"):
        nextNumber.getNext(0)


def test_getPrevious_num_is_zero():
    with pytest.raises(ValueError, match="num must be positive"):
        nextNumber.getPrevious(0)


def test_getNext_large_num():
    result = nextNumber.getNext(0b11011001111100)
    assert result == 0b11011010001111


def test_getNext_num_with_one_sequence_of_1():
    result = nextNumber.getNext(0b110)
    assert result == 0b1001


def test_getPrevious_large_num():
    result = nextNumber.getPrevious(0b10011110000011)
    assert result == 0b10011101110000


def test_getPrevious_num_with_one_sequence_of_1():
    result = nextNumber.getPrevious(0b110)
    assert result == 0b101
