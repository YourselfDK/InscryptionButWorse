# Inscryption-But-Worse Mini-project

![Visual](Assets/Ins.png)

## Overview of the Game
The project is the game Inscryption, but worse.
The idea was to make a card game which would incorporate a 3D environment to enhance the otherwise very 2D rogue-like card game gameplay.
The plan was to make the player contend with waves of cards representing different creatures and monsters being played against you, and having to use cards to defend yourself.

The main parts of the game are:
- Camera - locked camera looking forward at ‘Leshy’.
- Leshy - Pill shape, that was meant to play cards against you, laying them on four different 'lanes' you had to defend with your own cards.
- Cards - 2D objects containing different information, like Damage and Health. Was meant to be able to be pitted against other cards, dealing damage and taking damage in turns.
- Hand - A number of cards you can play. Maximum of 10 cards in hand at any time.
- Deck - A pile of cards you draw your hand from.


Game features:
- A randomized draw from a deck of cards, keeping your options largely up to chance.
- A very pretty UI, highlighting chosen cards, and clearly showing where you are about to play them.
- A spooky cabin to bring some ambience.
- The game was supposed to feature pre-determined pattern of enemy cards moving through a grid towards you.
- The game was supposed to keep track of your health

## Running It
1. Download Unity >= 6000.5.3f1
2. Clone or Download the project 
3. The game requires a computer with a mouse and keyboard

## Project Parts

### Scripts
- ArcRenderer – Makes a fancy visual arrow and line to show where you are placing the cards.
- CameraController – Allows you to move the camera to look around.
- Card – Storing every trait available to cards (Health, Damage, Type(s), Name), making it easy for other scripts to access.
- CardDisplay – Changing the color of cards based on their Type.
- CardMovement – Logic for moving cards from hand. Keeps track of cards state (In hand, being played, being hovered).
- DeckManager – Makes a list of cards, and keeps track of what has already been drawn from deck. Also, gives commands to draw when needed.
- HandManager - Contains the actual logic for adding more cards to hand. Also decides cards position in hand.
- OptionsManager - Nothing yet
- AudioManager - Nothing yet
- GameManager - Instantiates OptionsManager, AudioManager and DeckManager
- GridCell - Each individual cell of the grid. Stores its location, if it's full, and if so, what it's filled with.
- GridManager - Generates the grid, places objects in the cells, and tells when they're full.


### Models & Prefabs
- Prefabs for the shack and trees, downloaded from the [Unity Asset Store](https://assetstore.unity.com/packages/3d/environments/low-poly-woods-lifestyle-65306)
- Prefab for a cone of foggy light from the [Unity Asset Store](https://assetstore.unity.com/packages/vfx/shaders/simple-fake-volume-fog-299560)
- A pack of 2D icons from the [Unity Asset Store](https://assetstore.unity.com/packages/2d/gui/icons/modern-rpg-free-icons-pack-264706)

| **Task**                                                                | **Time it Took (in hours)** |
|--------------------------------------------------------------------------------|------------------------------------|
|     Setting up   Unity, making a project in GitHub                             |     0.5                            |
|     Research and   conceptualization of game idea                              |     1                              |
|     Searching for   3D models of cabins and trees                              |     0.5                            |
|     Making camera   movement controls and initial testing                      |     1                              |
|     Defining what traits cards needed, and how to store them.                  |     1                              |
|     Making the first prefab of a card, and designing their visuals.            |     1                              |
|     Making the Card Display script                                             |     0.5                            |
|     Making the Hand Manager script                                             |     1                              |
|     Designing the cabin and messing around with some lighting                  |     0.5                            |
|     Making the Card Movement script                                            |     1                              |
|     Making the Arc Render script                                               |     1.5                            |
|     Code   commenting + bugfixing                                              |     1                              |
|     Making poster                                                              |     0.5                            |
|     Making the GameManager script                                              |     1                              |
|     Making the visible grid                                                    |     1                              |
|     Making readme                                                              |     0.5                            |
|     **All**                                                                    |     **11.5**                       |

## References
- [How to make a card game in Unity](https://www.youtube.com/playlist?list=PLK8cTgLAUsQHkfCF73d43jhn185fu5h5c)
