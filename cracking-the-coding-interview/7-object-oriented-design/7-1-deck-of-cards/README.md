# 7.1 Deck of Cards

## Solution

A very generic implementation, that should fit any card game, is provided in [Program.cs](Program.cs).

`Card` class defines a card with its unique id and some human-readable title. 

`Deck` is a container for a set of cards. Some classic games use only two decks (used and unused cards), and some fantasy games might use multiple decks. `Deck` should take care of cards in it, and some specific logic related to them.

`Player` implements a player with its information. The concrete implementation might provide additional game details here: for example, the current score.

`DeckFactory` creates new decks for a specific game.

`Game` is responsible for the game's logic and determining when the game is finished.
