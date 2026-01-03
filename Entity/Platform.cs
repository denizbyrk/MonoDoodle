using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoDoodle.GameModule;
using MonoDoodle.Util;

namespace MonoDoodle.Entity {
    public class Platform : GameObject {

        //platform sprite, type, and hitbox
        private Sprite platformSprite;
        private Texture2D platformTexture;
        private PlatformType type;
        private Rectangle platformHitbox;

        //spring sprite, type, and hitbox
        private Sprite springSprite;
        private Texture2D springTexture;
        private Rectangle springHitbox;

        //movement and state variables
        private int minMoveSpeed;
        private int maxMoveSpeed;
        private int moveSpeed;
        private int direction;
        private bool canJump;
        private bool canSpring;
        public bool hasSpring;
        public bool isBreaking;
        public bool destroy;
        private float fallVelocity;
        private float fallSpeed;
        private float breakTimer;
        private float breakSpeed;
        private int breakFrame;
        private float opacity;

        //debug colors
        private Color debugColor;
        private Color springDebugColor;

        public Platform() {

            this.type = PlatformType.Default;
            this.canJump = false;
            this.hasSpring = false;
            this.canSpring = false;
            this.destroy = false;
            this.isBreaking = false;

            this.minMoveSpeed = 80;
            this.maxMoveSpeed = 200;

            this.fallVelocity = 0f;
            this.fallSpeed = 75f;
            this.breakTimer = 0f;
            this.breakSpeed = 0.375f;
            this.breakFrame = 1;
            this.opacity = 1f;

            this.springTexture = Main.contentManager.Load<Texture2D>("Sprites\\Spring");
            this.springSprite = new Sprite(this.springTexture, new Vector2(0, 0));
            this.springSprite.rectangle = new Rectangle(0, 32, 34, 23);
            this.springHitbox = new Rectangle(0, 0, 0, 0);

            this.debugColor = Color.Yellow;
            this.springDebugColor = Color.Purple;
        }

        //load
        public override void LoadContent() {

            this.platformTexture = Main.contentManager.Load<Texture2D>("Sprites\\Platform");
            this.platformSprite = new Sprite(this.platformTexture, new Vector2(150, 150));
            this.platformSprite.rectangle = new Rectangle(0, 0, 114, 30);
        }

        public override void UnloadContent() { }

        //update
        public override void Update(GameTime dt) {

            float timeElapsed = (float)dt.ElapsedGameTime.TotalSeconds;

            if (this.type.Equals(PlatformType.Moving)) this.updateMovingPlatform(timeElapsed);
            if (this.type.Equals(PlatformType.Breakable) && this.isBreaking) this.breakPlatform(timeElapsed);

            this.platformSprite.color = Color.White * this.opacity;

            if (this.type.Equals(PlatformType.Moving)) this.updateMovingPlatform(timeElapsed);

            this.updateHitbox();

            if (this.hasSpring == true) this.updateSpring();

            this.debugColor = this.canJump ? Color.Green : Color.Yellow;
            this.springDebugColor = this.canSpring ? Color.Green : Color.Purple;
        }

        //update horizontal movement       
        private void updateMovingPlatform(float timeElapsed) {

            if (this.platformSprite.position.X <= 0) {

                this.direction = 1;

            } else if (this.platformSprite.position.X + this.platformSprite.rectangle.Width >= Main.getScreenDimensions().X) {

                this.direction = -1;
            }

            this.platformSprite.position.X += this.moveSpeed * this.direction * timeElapsed;
        }

        //set if platform is jumpable or springable
        public void setJumpablePlatform(Player player, Platform platform) {

            //spring platform
            if (platform.hasSpring == true) {

                if (platform.getSpringable() == false) {

                    if (player.getPosition().Y + player.getHitbox().Height + 2 < platform.getPlatformPosition().Y - 23) {

                        platform.setSpringable(true);
                    }

                } else {

                    if (player.getPosition().Y + 64 >= platform.getPlatformPosition().Y - 23) {

                        platform.setSpringable(false);
                    }
                }
            }

            //jump platform
            if (platform.getJumpable() == false) {

                if (player.getPosition().Y + player.getHitbox().Height + 4 < platform.getPlatformPosition().Y) {

                    platform.setJumpable(true);
                }

            } else {

                if (player.getPosition().Y + 64 >= platform.getPlatformPosition().Y) {

                    platform.setJumpable(false);
                }
            }
        }

        //break platform animation
        private void breakPlatform(float timeElapsed) {

            switch (this.breakFrame) {

                case 1:
                    this.platformSprite.rectangle = new Rectangle(120, 30, 121, 39);
                    break;
                case 2:
                    this.platformSprite.rectangle = new Rectangle(241, 30, 113, 55);
                    break;
                case 3:
                    this.platformSprite.rectangle = new Rectangle(354, 30, 114, 64);
                    break;
                case 4:
                    this.opacity = 0.85f;
                    break;
                case 5:
                    this.opacity = 0.60f;
                    break;
                case 6:
                    this.opacity = 0.25f;
                    break;
                case 7:
                    this.destroy = true;
                    break;
            }

            this.animate(timeElapsed); 
        }

        //animate break and fall
        private void animate(float timeElapsed) {

            this.breakTimer += this.breakSpeed;

            if (this.breakTimer >= 1f) {

                this.breakFrame++;
                this.breakTimer = 0f;
            }

            this.fallVelocity += this.fallSpeed;
            this.platformSprite.position.Y += this.fallVelocity * timeElapsed;
        }

        //update hitbox
        private void updateHitbox() {

            this.platformHitbox = new Rectangle((int)this.platformSprite.position.X, (int)this.platformSprite.position.Y, this.platformSprite.rectangle.Width, this.platformSprite.rectangle.Height);
        }

        //update spring position and hitbox
        private void updateSpring() {

            this.springSprite.position.Y = this.platformSprite.position.Y - this.springSprite.rectangle.Height + 4;
            this.springHitbox = new Rectangle((int)this.springSprite.position.X, (int)this.springSprite.position.Y, this.springSprite.rectangle.Width, this.springSprite.rectangle.Height);
        }

        //set random speed and direction
        public void setSpeed() {

            this.moveSpeed = Main.random.Next(this.minMoveSpeed, this.maxMoveSpeed);
            int randomDir = Main.random.Next(-1, 1);
            if (randomDir == 0) randomDir = 1;
            this.direction = randomDir;
        }

        //spawn spring on platform
        public void spawnSpring() {

            this.hasSpring = true;

            float randomX = Main.random.Next(0, this.platformSprite.rectangle.Width - this.springSprite.rectangle.Width);
            this.springSprite.position = new Vector2(this.platformSprite.position.X + randomX, this.platformSprite.position.Y - this.springSprite.rectangle.Height);
        }

        //draw
        public override void Draw(SpriteBatch b) {

            this.platformSprite.Draw(b, this.platformSprite.rectangle);

            if (this.hasSpring) this.springSprite.Draw(b, this.springSprite.rectangle);

            if (Main.debugMode) {

                b.Draw(Main.pixel, this.platformHitbox, this.debugColor * Debug.debugOpacity);
                b.Draw(Main.pixel, this.springHitbox, this.springDebugColor * Debug.debugOpacity);
            }
        }

        //getters and setters
        public Vector2 getPlatformPosition() => this.platformSprite.position;

        public void setPlatformPosition(Vector2 position) => this.platformSprite.position = position;

        public Rectangle getPlatformHitbox() => this.platformHitbox;

        public Rectangle getPlatformRectangle() => this.platformSprite.rectangle;

        public void setPlatformRectangle(Rectangle rectangle) => this.platformSprite.rectangle = rectangle;

        public bool getJumpable() => this.canJump;

        public void setJumpable(bool canJump) => this.canJump = canJump;

        public bool getSpringable() => this.canSpring;

        public void setSpringable(bool canSpring) => this.canSpring = canSpring;

        public PlatformType getPlatformType() => this.type;

        public void setPlatformType(PlatformType type) => this.type = type;

        public Rectangle getSpringHitbox() => this.springHitbox;

        public void setSpringRectangle(Rectangle rectangle) => this.springSprite.rectangle = rectangle;
    }
}