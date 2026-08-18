import pytest
import debugger


def test_isPowerOf2_num_is_negative():
    with pytest.raises(ValueError, match="num must be positive"):
        debugger.isPowerOf2(-3)


def test_isPowerOf2_num_is_zero():
    with pytest.raises(ValueError, match="num must be positive"):
        debugger.isPowerOf2(0)


def test_isPowerOf2_num_is_power_of_2():
    result = debugger.isPowerOf2(16)
    assert result == True


def test_isPowerOf2_num_is_not_power_of_2():
    result = debugger.isPowerOf2(15)
    assert result == False
