using System;

namespace MonoDoodle.GameModule {
    public class GameStateManager {

        //game states
        public static GameState menuState;
        public static GameState playingState;

        //current game state
        public static GameStates gameState;

        //state change variables
        private static GameStates newState;
        private static GameState targetState;

        //state change flags
        public static bool changeState = false;
        public static bool changeLocalState = false;
        public static bool goNext = false;

        //change the current game state
        public static void ChangeState(GameStates newState, GameState targetState) {

            GameStateManager.changeState = true;

            GameStateManager.newState = newState;
            GameStateManager.targetState = targetState;
        }

        //change the local game state
        public static void ChangeLocalState() {

            GameStateManager.changeLocalState = true;
        }

        //update
        public static void Update() {

            GameStateManager.gameState = GameStateManager.newState;
            Main.currentGameState = GameStateManager.targetState;

            GameSoundManager.StopAll();

            GameStateManager.goNext = false;
        }
    }
}