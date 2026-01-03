using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoDoodle.GameModule;

namespace MonoDoodle.Entity {
    public class Bullet : GameObject {

        //sprite and texture
        private Sprite bulletSprite;
        private Texture2D bulletTexture;

        private float bulletSpeed;

        public Bullet() {

            this.bulletSpeed = 1500f;
        }

        //load
        public override void LoadContent() {

            this.bulletTexture = Main.contentManager.Load<Texture2D>("Sprites\\Bullet");
            this.bulletSprite = new Sprite(this.bulletTexture, new Vector2(0, 0));
        }

        public override void UnloadContent() { }

        //update
        public override void Update(GameTime dt) {

            float timeElapsed = (float)dt.ElapsedGameTime.TotalSeconds;

            this.bulletSprite.position.Y -= this.bulletSpeed * timeElapsed;
        }

        //draw
        public override void Draw(SpriteBatch b) {

            this.bulletSprite.Draw(b);

            if (Main.debugMode == true) {

                b.Draw(Main.pixel, this.getHitbox(), null, Color.SkyBlue, 0f, Vector2.Zero, SpriteEffects.None, 1f);
            }
        }

        //getters and setters
        public Rectangle getHitbox() => new Rectangle((int)this.bulletSprite.position.X, (int)this.bulletSprite.position.Y, this.bulletSprite.rectangle.Width, this.bulletSprite.rectangle.Height);
        
        public Vector2 getPosition() => this.bulletSprite.position;

        public void setPosition(Vector2 position) => this.bulletSprite.position = position;
    }
}