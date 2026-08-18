import pytest
import pairwiseSwap


def test_swap_negative_number():
    with pytest.raises(ValueError, match="Number must be positive Integer 32-bit"):
        pairwiseSwap.swap(-1)


def test_swap_negative_too_big_number():
    with pytest.raises(ValueError, match="Number must be positive Integer 32-bit"):
        pairwiseSwap.swap(0xFFFFFFFF + 1)


def test_swap_regular_number():
    result = pairwiseSwap.swap(0b11010101110010)
    assert result == 0b11101010110001
