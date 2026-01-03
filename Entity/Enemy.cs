using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoDoodle.GameModule;
using System;

namespace MonoDoodle.Entity {
    public class Enemy : GameObject {

        //sprite and hitbox
        private Sprite enemySprite;
        private Texture2D enemyTexture;
        private Rectangle enemyHitbox;

        //settings
        public bool freeze = false;
        public bool isNull = false;
        private bool isJumpable = false;
        private float yPosition;
        private float minX;
        private float maxX;
        private float centerX;
        private float amplitude;
        private float time;
        private float frequency;

        private Color debugColor;

        public Enemy() {

            if (this.isNull == true) return;

            this.enemyTexture = Main.contentManager.Load<Texture2D>("Sprites\\Enemy");
            this.enemySprite = new Sprite(this.enemyTexture, new Vector2(0, 0));

            //randomly select enemy type
            int randomEnemy = Main.random.Next(0, 6);

            //set rectangle based on enemy type
            switch (randomEnemy) {

                case 0:
                    this.enemySprite.rectangle = new Rectangle(0, 0, 110, 97);
                    break;
                case 1:
                    this.enemySprite.rectangle = new Rectangle(110, 0, 74, 98);
                    break;
                case 2:
                    this.enemySprite.rectangle = new Rectangle(184, 0, 150, 88);
                    break;
                case 3:
                    this.enemySprite.rectangle = new Rectangle(0, 97, 92, 70);
                    break;
                case 4:
                    this.enemySprite.rectangle = new Rectangle(0, 167, 163, 102);
                    break;
                case 5:
                    this.enemySprite.rectangle = new Rectangle(184, 88, 121, 174);
                    break;
                case -1:
                    this.enemySprite.rectangle = new Rectangle(0, 0, 0, 0);
                    break;
            }

            this.enemyHitbox = new Rectangle((int)this.enemySprite.position.X, (int)this.enemySprite.position.Y, this.enemySprite.rectangle.Width, this.enemySprite.rectangle.Height);

            //set movement parameters
            this.minX = Main.random.Next(0, 200);
            this.maxX = Main.random.Next((int)minX + this.enemySprite.rectangle.Width / 2, (int)(Main.getScreenDimensions().X - this.enemySprite.rectangle.Width));
            this.centerX = (this.minX + this.maxX) / 2f;
            this.amplitude = (this.maxX - this.minX) / 2f;
            this.frequency = Main.random.Next(6, 11);
            this.time = (float)(Main.random.NextDouble() * MathHelper.TwoPi);

            this.enemySprite.position = new Vector2(this.centerX, 200);

            this.yPosition = this.enemySprite.position.Y;
        }

        public override void LoadContent() { }

        public override void UnloadContent() { }

        //update
        public override void Update(GameTime dt) {

            if (this.isNull == true) {

                GameSoundManager.soundInstances["monster"].Stop();
                return;
            }

            if (this.freeze == true) return;

            this.debugColor = this.isJumpable ? Color.LimeGreen : Color.Brown;

            float timeElapsed = (float)dt.ElapsedGameTime.TotalSeconds;
            this.time += timeElapsed;

            //apply sine wave and calculate new position
            float sine = (float)Math.Sin(this.time * this.frequency);
            this.enemySprite.position.X = this.centerX + sine * this.amplitude;

            this.enemySprite.position.Y = this.yPosition + (float)Math.Sin(this.time * (this.frequency / 2f)) * 20f;

            //update hitbox
            this.updateHitbox();

            //update sound
            GameSoundManager.soundInstances["monster"].Volume = GameSoundManager.volume / 2;
            GameSoundManager.soundInstances["monster"].Play();
        }

        //update hitbox
        private void updateHitbox() {

            this.enemyHitbox.X = (int)this.enemySprite.position.X;
            this.enemyHitbox.Y = (int)this.enemySprite.position.Y + (this.enemySprite.rectangle.Height / 2) / 2;
            this.enemyHitbox.Height = this.enemySprite.rectangle.Height / 2;
        }

        //draw
        public override void Draw(SpriteBatch b) {

            this.enemySprite.Draw(b, this.enemySprite.rectangle);

            if (Main.debugMode == true) {

                b.Draw(Main.pixel, this.enemyHitbox, this.debugColor * 0.75f);
            }
        }

        //getters and setters
        public Vector2 getPosition() => this.enemySprite.position;

        public void setPosition(Vector2 pos) => this.enemySprite.position = pos;

        public float getY() => this.yPosition;

        public void setY(float y) => this.yPosition = y;

        public Rectangle getHitbox() => this.enemyHitbox;

        public bool getJumpable() => this.isJumpable;

        public void setJumpable(bool isJumpable) => this.isJumpable = isJumpable;
    }
}