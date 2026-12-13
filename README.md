# CET 2007 Assignment 1
## Different classes of the program
This project is an game written in C# which can be played by running the program and using the terminal.

The game is turn-based and allows the player to perform a varity of moves in anticipation of the enemy's turn.

The game is structured into multiple pages which are utilized in the game class. 

The Game class controls the flow of the game, hence it utilizes other classes.

When the Game class runs, It will call upon the player class, enemy class and many more.

## Design patterns used
The game uses a factory and singleton design pattern.

In the program, the character information is saved using a JSON file and battle information is saved using a text file. 

There are two classes designed to handle the JSON file and text file as to ensure only one instance of the class can exist so information can be stored in the correct place.

The factory design pattern is used as the player can choose between three characters when starting a game, hence a factory class is used to return the desired character as an object which will be used during the game.



