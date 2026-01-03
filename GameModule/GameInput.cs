using Microsoft.Xna.Framework.Input;

namespace MonoDoodle.GameModule {
    public class GameInput {

        private static KeyboardState prevKState;
        private static KeyboardState currentKState;

        //checks if a key is pressed
        public static bool IsKeyDown(Keys k) => GameInput.prevKState.IsKeyUp(k) && GameInput.currentKState.IsKeyDown(k);

        //checks if a key is being held down
        public static bool IsKeyHold(Keys k) => GameInput.currentKState.IsKeyDown(k);

        public static void Update() {

            GameInput.prevKState = GameInput.currentKState;
            GameInput.currentKState = Keyboard.GetState();
        }
    }
}
