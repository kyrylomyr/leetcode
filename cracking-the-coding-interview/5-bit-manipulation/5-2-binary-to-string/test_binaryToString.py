import pytest
import binaryToString


def test_toBinaryString_num_is_negative():
    with pytest.raises(ValueError, match="num must be in range \[0, 1\)"):
        binaryToString.toBinaryString(-5)


def test_toBinaryString_num_is_larger_than_1():
    with pytest.raises(ValueError, match="num must be in range \[0, 1\)"):
        binaryToString.toBinaryString(1.1)


def test_toBinaryString_num_is_0():
    result = binaryToString.toBinaryString(0)
    assert result == "0.0"


def test_toBinaryString_valid_scenario():
    result = binaryToString.toBinaryString(0.123)
    assert result[:16] == "0.00011111011111"
