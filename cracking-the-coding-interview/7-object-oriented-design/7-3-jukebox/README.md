# 7.3 Jukebox

## Solution

There are no concrete requirements for the jukebox. That's why the following is considered:
* Implementation is done as top-level software for the physical machine.
* It contains a fixed set of songs.
* Each song costs some fixed amount of cents and is played when a client pays for it.
* Client can pay for some random songs (depending on how much money was paid) or enter the title of the concrete song.
* Jukebox plays random songs in a semi-random order making sure that all songs will be played a more or less equal number of times and the same song is not played multiple times in a row.

`Song` class describes the data of each song and contains its bytes.

`AudioPlayer` simply plays song bytes.

`PaymentSystem` calculates how many songs were bought, and keeps track of the number of cents in total.

`Jukebox` contains all songs, keeps track of what songs were played recently for maintaining semi-random order, and accepts money to start playing something.
