import pytest
import drawLine


def test_drawLine_screen_is_empty():
    with pytest.raises(ValueError, match="Screen must be not empty"):
        drawLine.drawLine([], 3, 0, 0, 0)


@pytest.mark.parametrize("width", [0, -2])
def test_drawLine_width_is_invalid(width):
    with pytest.raises(ValueError, match="Width must be positive"):
        drawLine.drawLine([0]*4, width, 0, 0, 0)


def test_drawLine_width_is_too_big():
    with pytest.raises(ValueError, match="Width is too big for the screen"):
        drawLine.drawLine([0]*4, 4 * 8 + 1, 0, 0, 0)


@pytest.mark.parametrize("x1", [-1, 16, 17])
def test_drawLine_x1_is_out_of_range(x1):
    with pytest.raises(ValueError, match="x1 must be in range \[0, width\)"):
        drawLine.drawLine([0]*4, 16, x1, 1, 0)


@pytest.mark.parametrize("x2", [-1, 16, 17])
def test_drawLine_x2_is_out_of_range(x2):
    with pytest.raises(ValueError, match="x2 must be in range \[0, width\)"):
        drawLine.drawLine([0]*4, 16, 1, x2, 0)


@pytest.mark.parametrize("y", [-1, 2, 3])
def test_drawLine_y_is_out_of_range(y):
    with pytest.raises(ValueError, match="y must be in range \[0, height\)"):
        drawLine.drawLine([0]*4, 16, 1, 2, y)


@pytest.mark.parametrize("x1, x2", [(3, 27), (27, 3)])
def test_drawLine_valid_case(x1, x2):
    screen = [
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00000000, 0b00000000, 0b00000000, 0b00000000
    ]

    drawLine.drawLine(screen, 4 * 8, x1, x2, 2)

    assert screen == [
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00011111, 0b11111111, 0b11111111, 0b11110000,
        0b00000000, 0b00000000, 0b00000000, 0b00000000
    ]


def test_drawLine_valid_case_with_x1_and_x2_in_the_same_byte():
    screen = [
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00000000, 0b00000000, 0b00000000, 0b00000000
    ]

    drawLine.drawLine(screen, 4 * 8, 9, 12, 2)

    assert screen == [
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00000000, 0b01111000, 0b00000000, 0b00000000,
        0b00000000, 0b00000000, 0b00000000, 0b00000000
    ]


def test_drawLine_valid_case_with_equal_x1_and_x2():
    screen = [
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00000000, 0b00000000, 0b00000000, 0b00000000
    ]

    drawLine.drawLine(screen, 4 * 8, 9, 9, 1)

    assert screen == [
        0b00000000, 0b00000000, 0b00000000, 0b00000000,
        0b00000000, 0b01000000, 0b00000000, 0b00000000
    ]
