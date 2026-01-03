using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoDoodle.Entity {
    public class Sprite {

        //sprite properties
        public Texture2D texture;
        public Vector2 position;
        public Rectangle rectangle;
        public Vector2 origin;
        public float scale;
        public float rotation;
        public float depth;
        public Color color;
        public SpriteEffects flip;

        //constructor with default values
        public Sprite(Texture2D texture, Vector2 position) {

            this.texture = texture;
            this.position = position;

            this.rectangle = new Rectangle((int)this.position.X, (int)this.position.Y, this.texture.Width, this.texture.Height);
            this.origin = new Vector2(0, 0);
            this.scale = 1f;
            this.rotation = 0f;
            this.depth = 0f;
            this.color = Color.White;
            this.flip = SpriteEffects.None;
        }

        //draw default
        public void Draw(SpriteBatch b) {

            b.Draw(this.texture, this.position, null, this.color, this.rotation, this.origin, this.scale, this.flip, this.depth);
        }

        //draw with source rectangle
        public void Draw(SpriteBatch b, Rectangle? sourceRectangle) {

            b.Draw(this.texture, this.position, sourceRectangle, this.color, this.rotation, this.origin, this.scale, this.flip, this.depth);
        }
    }
}