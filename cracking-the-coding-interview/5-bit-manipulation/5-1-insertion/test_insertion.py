import pytest
import insertion


def test_insert_j_is_less_than_i():
    with pytest.raises(ValueError, match="i must be less than or equal to j"):
        insertion.insert(1, 1, 5, 3)


def test_insert_i_is_out_of_range():
    with pytest.raises(ValueError, match="i and j must be between 0 and 31"):
        insertion.insert(1, 1, -1, 3)


def test_insert_j_is_out_of_range():
    with pytest.raises(ValueError, match="i and j must be between 0 and 31"):
        insertion.insert(1, 1, 3, 32)


def test_insert_m_does_not_fit_into_i_j_range():
    with pytest.raises(ValueError, match="m doesn't fit into bits range i-j"):
        insertion.insert(1, 0b11111, 3, 5)


def test_insert_valid_scenario():
    result = insertion.insert(0b100110110100110111001, 0b11010, 3, 9)
    assert result == 0b100110110100011010001
