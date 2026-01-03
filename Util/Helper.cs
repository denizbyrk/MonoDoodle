using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoDoodle.GameModule;

namespace MonoDoodle.Util {
    public class Helper {

        //fade gradient variables
        private static Rectangle gradient;
        private static Color gradientColor;
        public static float alpha = 0f;
        private static float alphaChangeRate = 2.5f;

        //flags
        public static bool resetState = false;
        private static bool stateChanged = false;

        //initialize
        public static void Init() {

            Helper.gradient = new Rectangle(0, 0, (int)Main.getScreenDimensions().X, (int)Main.getScreenDimensions().Y);
            Helper.gradientColor = Color.Black;
        }

        //update
        public static void Update(GameTime dt) {

            float timeElapsed = (float)dt.ElapsedGameTime.TotalSeconds;

            //apply fade effect during state changes
            if (GameStateManager.changeState == true || GameStateManager.changeLocalState == true) {

                Helper.changeAlpha(timeElapsed);
            }
        }

        //change alpha for fade effect
        private static void changeAlpha(float timeElapsed) {

            Helper.alpha += Helper.alphaChangeRate * timeElapsed;

            if (Helper.alpha >= 1f) {

                Helper.resetState = true;
                Helper.alpha = 1f;
                Helper.alphaChangeRate = -Helper.alphaChangeRate;
                Helper.stateChanged = true;

                GameStateManager.goNext = true;

                GameSoundManager.soundInstances["swing"].Volume = GameSoundManager.volume / 2f;
                GameSoundManager.soundInstances["swing"].Play();

            } else if (Helper.alpha <= 0f && Helper.stateChanged) {

                Helper.resetState = false;
                Helper.alpha = 0f;
                Helper.alphaChangeRate = -Helper.alphaChangeRate;
            }

            if (Helper.stateChanged == true && Helper.alpha <= 0f) {

                Helper.stateChanged = false;
                Helper.alpha = 0f;
                GameStateManager.changeState = false;
                GameStateManager.changeLocalState = false;
            }
        }

        //draw
        public static void Draw(SpriteBatch b) {

            b.Draw(Main.pixel, new Vector2(0, 0), Helper.gradient, Helper.gradientColor * Helper.alpha);
        }
    }
}