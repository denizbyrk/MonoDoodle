# MonoDoodle - Doodle Jump Clone

A Doodle Jump clone that has been created using C# and Monogame Framework.

## Screenshots & Gameplay

<img width="400" alt="Loading" src="https://github.com/user-attachments/assets/61e73687-a404-489d-9ad7-07ed6ba988cb" />
<img width="400" alt="Loading" src="https://github.com/user-attachments/assets/f84ce997-fdd1-4eff-b240-a1b594ee8cd1" />
<img width="400" alt="Loading" src="https://github.com/user-attachments/assets/88287cef-74e9-453e-b751-afc6f3daba6a" />
<img width="400" alt="Loading" src="https://github.com/user-attachments/assets/964d4909-974b-4165-8615-7c7b7b1e3542" />
<img width="400" alt="Loading" src="https://github.com/user-attachments/assets/00c01221-43f8-419f-91dc-ed7e185fbce4" />
<img width="400" alt="Loading" src="https://github.com/user-attachments/assets/5da16061-2a0f-49b8-be97-165e4ea83e9f" />

**Might take some time to load**

## Installation

The following are the instructions for running the code:

- Download the project as a ZIP file or clone it using GitHub Desktop.
- Open the project in Visual Studio or VS Code.
- Make sure you have C# installed.
  - If you are using Visual Studio, Install .NET desktop development.
  - If you are using VS Code, run the following command:
    
  ```
  code --install-extension ms-dotnettools.csharp
  ```
  
  - To verify installation run the following command:
    
  ```
  dotnet --version
  ```
  
- Install Monogame
  - If you are using Visual Studio you can install Monogame through Extensions window.
  - If you are using VS Code, you can run the following command to install Monogame Templates:
    
  ```
  dotnet new --install MonoGame.Templates.CSharp
  ```

- Run the code

**Important**

You may encounter some problems regarding font rendering. Make sure you have "al-seana" font installed, or the game may not run. If you cannot install it for any reason, you can change the font manually.

To change the font, open the project, navigate throught "Content -> Font.spritefont". Then, find the font name field and change it to any font you have installed on your computer.
```
<FontName>al-seana</FontName>
```
Change the "al-seana" to font of your choice.

## How to Play

The game starts at menu, press Enter to start the game. The controls are simple, 'A' and 'D' for horizontal movement, and Space for shooting bullets. If the player falls down the screen or collides with an enemy, it's game over. After game over you can either replay by pressing Enter or go back to main menu by pressing Backspace.

There are 3 different platform types:
  - **Default:** The default platform that the player should jump on in order to progress. Default platforms can randomly spawn with a spring, which makes the player jump much higher than regular jump.
  - **Breakable:** A platform that will break once the player touches it. It cannot be jumped on.
  - **Moving:** Same as Default, but it moves horizontally.

There are 6 different enemy types, but they all have the same behavior. You can shoot an enemy with bullets to kill it, or you can stomp on them. If an enemy touches you from above you, it is game over. 

## Code

Here is the brief explanation for what the classes are responsible for.  

Further details can be found as comment lines in the files themselves.

- **Main.cs:** The code starts up from here. It responsible for loading data, updating, and drawing.

- **GameModule**
   - **GameState.cs:** Abstract class for each game state.
     
   - **GameStateManager.cs:** Changes game states from one to another.

   - **GameStates.cs:** Enum for storing game states.  

   - **GameInput.cs:** Responsible for keyboard input detection.

   - **GameSoundManager.cs:** Class for loading and playing the sound effects.
 
   - **GameObject:** Abstract class for game entities.
 
   - **States**
      - **Menu.cs:** The Main Menu state of the game. The game starts with this state.
    
      - **Level.cs:** The Game State in which we play the game. Many configurations can be made in this class.

- **Util**
   - **Helper.cs:** Helper class for drawing gradients and managing game states.

   - **Debug.cs:** Debug class.

- **Entity**
   - **Sprite.cs:** Class that stores the data for rendering sprites, including texture, position, rotation, scale, and effects.

   - **Player.cs:** Class for manages player's physics, controls, and movements. You can change elements like velocity, jumping strength, gravity, and hitbox size.

   - **Platform.cs:** Class responsible for creating platforms. There are 3 different platform types, and spawning is random. Each default platform type has a chance to spawn with a spring on it. The spawn chances of the platforms can be changed from Level.cs class.
 
   - **PlatformType.cs:** Enum for storing platform types.
 
   - **Bullet.cs:** Class that manages bullets, their hitbox and movement.
 
   - **Enemy.cs:** Class that is responsible for spawning the enemies, their position, speed, and hitboxes.
