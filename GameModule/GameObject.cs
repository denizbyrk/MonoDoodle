using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoDoodle.GameModule {
    public abstract class GameObject {

        public abstract void LoadContent();

        public abstract void UnloadContent();

        public abstract void Update(GameTime dt);

        public abstract void Draw(SpriteBatch b);
    }
}