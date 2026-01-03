using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoDoodle.Entity;
using MonoDoodle.Util;

namespace MonoDoodle.GameModule.States {
    public class Menu : GameState {

        //bg
        private Sprite background;

        //texts
        private string title;
        private string startMessage;
        private string controls;
        private string debug;

        //objects
        private Platform platform;
        private Player player;
        private Sprite hole;

        //blink variables
        private bool draw;
        private float timer;
        private float blinkInterval;

        public Menu() {

            this.title = "MonoDoodle";
            this.startMessage = "Press ENTER to start";
            this.controls = "Controls:\nLeft: A\nRight: D\nShoot:Space";
            this.debug = "Press 'P' to switch to debug mode";

            this.draw = true;
            this.timer = 0f;
            this.blinkInterval = 0.5f;
        }

        //load
        public override void LoadContent() {

            Texture2D backgroundTexture = Main.contentManager.Load<Texture2D>("Sprites\\Background");
            this.background = new Sprite(backgroundTexture, new Vector2(0, 0));

            this.platform = new Platform();
            this.platform.LoadContent();

            this.platform.setPlatformPosition(new Vector2(Main.getScreenDimensions().X / 8, Main.getScreenDimensions().Y - 100));

            this.player = new Player();
            this.player.LoadContent();

            this.player.setPosition(this.platform.getPlatformPosition().X + this.platform.getPlatformRectangle().Width / 2 - this.player.getHitbox().Width / 2, Main.getScreenDimensions().Y);
            this.player.setJumpVelocity(1000f);
            this.player.setVelocityY(-20f);
            this.player.canMove = false;

            Texture2D holeTexture = Main.contentManager.Load<Texture2D>("Sprites\\Hole");
            this.hole = new Sprite(holeTexture, new Vector2(0, 0));

            this.hole.position = new Vector2(Main.getScreenDimensions().X / 2 - 24, Main.getScreenDimensions().Y / 2 - 64);
            this.hole.rectangle = new Rectangle(0, 0, 148, 144);
            this.hole.scale = 2.5f;
        }

        public override void UnloadContent() { }

        //update
        public override void Update(GameTime dt) {
            
            float timeElapsed = (float)dt.ElapsedGameTime.TotalSeconds;

            this.blink(timeElapsed);

            //change state to playing
            if (GameInput.IsKeyDown(Keys.Enter)) {

                GameStateManager.ChangeState(GameStates.PLAYING, GameStateManager.playingState);
            }

            if (Helper.alpha >= 1f) {

                this.player.setPosition(this.platform.getPlatformPosition().X + this.platform.getPlatformRectangle().Width / 2 - this.player.getHitbox().Width / 2, Main.getScreenDimensions().Y);
                this.player.setVelocityY(-20f);
                this.player.canMove = false;
            }

            this.player.Update(dt);

            this.platform.Update(dt);
            this.checkCollision();
            this.platform.setJumpablePlatform(this.player, this.platform);
        }

        //blink animation
        private void blink(float timeElapsed) {

            this.timer += timeElapsed;

            if (this.timer >= this.blinkInterval) {

                this.draw = !this.draw;
                this.timer = 0f;
            }
        }

        //check collision
        private void checkCollision() {

            if (this.player.getHitbox().Intersects(this.platform.getPlatformHitbox()) && this.platform.getJumpable() == true) {

                this.player.setJump(true);
            }
        }

        //draw
        public override void Draw(SpriteBatch b) {

            this.background.Draw(b);

            b.DrawString(Main.font, "" + this.title, new Vector2(Main.getScreenDimensions().X / 2 - Main.font.MeasureString(this.title).X / 2 * 2.5f + 4, Main.getScreenDimensions().Y / 32), Color.Red, 0f, Vector2.Zero, 2.5f, SpriteEffects.None, 0f);

            if (this.draw) {

                b.DrawString(Main.font, "" + this.startMessage, new Vector2(Main.getScreenDimensions().X / 2 - Main.font.MeasureString(this.startMessage).X / 2 * 1.5f + 8, Main.getScreenDimensions().Y / 4), Color.Black, 0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0f);
            }

            b.DrawString(Main.font, "Highscore: " + Main.highScore, new Vector2(Main.getScreenDimensions().X / 2 - Main.font.MeasureString("Highscore: " + Main.highScore).X / 2 * 1.25f, Main.getScreenDimensions().Y / 2.75f), Color.Black, 0f, Vector2.Zero, 1.25f, SpriteEffects.None, 0.99f);

            this.hole.Draw(b, this.hole.rectangle);

            b.DrawString(Main.font, "" + this.controls, new Vector2(Main.getScreenDimensions().X / 2 + Main.font.MeasureString(this.controls).X / 2, Main.getScreenDimensions().Y / 2), Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.999f);

            b.DrawString(Main.font, "" + this.debug, new Vector2(Main.getScreenDimensions().X - Main.font.MeasureString(this.debug).X + 120, Main.getScreenDimensions().Y - 48), Color.Black, 0f, Vector2.Zero, 0.75f, SpriteEffects.None, 1f);

            this.platform.Draw(b);

            this.player.Draw(b);
        }
    }
}