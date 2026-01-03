using Microsoft.Xna.Framework.Input;
using MonoDoodle.GameModule;

namespace MonoDoodle.Util {
    public class Debug {

        public static float debugOpacity = 0.5f;

        public static void Update() {

            //toggle debug mode
            if (GameInput.IsKeyDown(Keys.P)) {
                
                Main.debugMode = !Main.debugMode;
            }
        }
    }
}