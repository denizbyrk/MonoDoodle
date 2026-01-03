using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoDoodle.GameModule;
using MonoDoodle.Util;
using System;

namespace MonoDoodle.Entity {
    public class Player : GameObject {

        //player sprite and hitbox
        private Sprite playerSprite;
        private Texture2D playerTexture;
        private Rectangle playerHitbox;

        //movement and state variables
        private Vector2 velocity;
        private float speed;
        private float maxVelocity;
        private int direction; //1 for right, 2 for left
        private float jumpVelocity;
        private float springJumpVelocity;
        private float gravity;
        public bool enableGravity;
        private bool jump;
        private bool spring;
        public bool canMove;
        private bool shooting;
        public bool shootBullet;
        private float timer;
        private float shootingTime;
        private bool shootingEnd;
        private bool changeDirection;

        public Player() {

            this.playerHitbox = new Rectangle(0, 0, 0, 0);
            this.velocity = new Vector2(0, 0);
            this.speed = 45f;
            this.maxVelocity = 15f;
            this.direction = 1;
            this.jumpVelocity = 1200f;
            this.springJumpVelocity = 2500f;
            this.gravity = 30f;
            this.timer = 0f;
            this.shootingTime = 0.3f;

            this.enableGravity = true;
            this.jump = false;
            this.spring = false;
            this.canMove = true;
            this.shooting = false;
            this.shootBullet = false;
            this.shootingEnd = false;
            this.changeDirection = false;
        }

        //load
        public override void LoadContent() {

            this.playerTexture = Main.contentManager.Load<Texture2D>("Sprites\\Character");
            this.playerSprite = new Sprite(this.playerTexture, new Vector2(0, 0));
            this.playerSprite.rectangle = new Rectangle(0, 0, 92, 90);
            this.playerHitbox = new Rectangle((int)this.playerSprite.position.X, (int)this.playerSprite.position.Y, 62, this.playerSprite.rectangle.Height);
        }

        public override void UnloadContent() { }

        //update
        public override void Update(GameTime dt) {

            float timeElapsed = (float)dt.ElapsedGameTime.TotalSeconds;

            this.movePlayer(timeElapsed);

            this.animatePlayer();

            if (this.shooting == true) this.shoot(timeElapsed);

            this.updateHitbox();
        }

        //update hitbox based on direction and shooting state
        public void updateHitbox() {

            if (this.direction == 1) {

                this.playerHitbox = new Rectangle((int)this.playerSprite.position.X, (int)this.playerSprite.position.Y, 62, this.playerSprite.rectangle.Height);

            } else {

                this.playerHitbox = new Rectangle((int)this.playerSprite.position.X + 30, (int)this.playerSprite.position.Y, 62, this.playerSprite.rectangle.Height);
            
                if (this.shooting == true) {

                    this.playerHitbox = new Rectangle((int)this.playerSprite.position.X, (int)this.playerSprite.position.Y, 62, this.playerSprite.rectangle.Height);
                }
            }
        }

        //player movement
        private void movePlayer(float timeElapsed) {

            float acceleration = this.speed * timeElapsed;
            float deceleration = this.speed * 2 * timeElapsed;

            if (GameInput.IsKeyHold(Keys.D) && this.canMove == true) {

                if (this.direction == 2) this.changeDirection = true;
                this.direction = 1;
                this.velocity.X += acceleration;

            } else if (GameInput.IsKeyHold(Keys.A) && this.canMove == true) {

                if (this.direction == 1) this.changeDirection = true;
                this.direction = 2;
                this.velocity.X -= acceleration;

            } else {

                if (Math.Abs(this.velocity.X) <= deceleration) {

                    this.velocity.X = 0f;

                } else {

                    this.velocity.X -= Math.Sign(this.velocity.X) * deceleration;
                }
            }

            this.velocity.X = MathHelper.Clamp(this.velocity.X, -this.maxVelocity, this.maxVelocity);

            this.checkPlayerScreenBounds();

            this.jumpPlayer(timeElapsed);

            this.playerSprite.position += this.velocity;

            if (this.playerSprite.position.Y < Main.getScreenDimensions().Y / 2 - this.playerHitbox.Height) {

                this.playerSprite.position.Y = Main.getScreenDimensions().Y / 2 - this.playerHitbox.Height;
            }
        }

        //player jump logic
        private void jumpPlayer(float timeElapsed) {

            if (this.enableGravity == true) this.velocity.Y += this.gravity * timeElapsed;

            if (this.spring == true) {

                this.velocity.Y = -this.springJumpVelocity * timeElapsed;
                this.spring = false;

                GameSoundManager.soundInstances["spring"].Play();

            } else if (this.jump == true) {

                this.velocity.Y = -this.jumpVelocity * timeElapsed;
                this.jump = false;

                this.velocity.Y = MathHelper.Clamp(this.velocity.Y, -this.maxVelocity * 2, this.maxVelocity * 4);

                GameSoundManager.soundInstances["jump"].Play();
            }
        }

        //wrap player around screen edges
        private void checkPlayerScreenBounds() {

            if (this.playerSprite.position.X > Main.getScreenDimensions().X) {

                this.playerSprite.position.X = 0 - this.playerSprite.rectangle.Width;

            } else if (this.playerSprite.position.X < 0 - this.playerSprite.rectangle.Width) {

                this.playerSprite.position.X = Main.getScreenDimensions().X;
            }
        }

        //shooting timer logic
        private void shoot(float timeElapsed) {

            if (this.timer < this.shootingTime) {

                this.timer += timeElapsed;

            } else {

                this.shooting = false;
                this.timer = 0f;
                this.shootingEnd = true;
            }
        }

        //player animation logic
        private void animatePlayer() {

            //check for shooting input
            if (GameInput.IsKeyDown(Keys.Space) && this.canMove == true && this.shooting == false) {

                this.shooting = true;
                this.shootingEnd = false;
                this.shootBullet = true;

                if (this.direction == 1) {

                    this.playerSprite.rectangle = new Rectangle(13, 180, 61, 119);
                    this.playerSprite.position.Y -= 29;
                    this.changeDirection = false;

                    this.playerHitbox = new Rectangle((int)this.playerSprite.position.X, (int)this.playerSprite.position.Y, 62, this.playerSprite.rectangle.Height);
                }

                if (this.direction == 2) {

                    this.playerSprite.rectangle = new Rectangle(13, 180, 61, 119);
                    this.playerSprite.position.Y -= 29;
                    this.playerSprite.position.X += 29;
                    this.changeDirection = false;

                    this.playerHitbox = new Rectangle((int)this.playerSprite.position.X + 30, (int)this.playerSprite.position.Y, 62, this.playerSprite.rectangle.Height);
                }

            } else if (GameInput.IsKeyDown(Keys.Space) && this.canMove == true && this.shooting == true) {

                this.timer = 0;
                this.shootBullet = true;
            }

            //check for left input
            if (GameInput.IsKeyDown(Keys.A) && this.canMove == true && this.shooting == false || this.shootingEnd == true && this.direction == 2) {

                this.playerSprite.rectangle = new Rectangle(0, 90, 92, 90);

                if (this.shooting == true || this.shootingEnd == true) {

                    this.playerSprite.position.X -= 29;
                    this.direction = 2;

                    this.playerSprite.position.Y += 29;
                    this.shooting = false;
                }

                if (this.shootingEnd == true && this.changeDirection == true) {

                    this.direction = 2;
                    this.changeDirection = false;
                    this.shootingEnd = false;

                } else if (this.changeDirection == true) {

                    this.direction = 2;
                    this.playerSprite.position.X -= this.playerSprite.rectangle.Width / 2;
                    this.changeDirection = false;
                    this.shootingEnd = false;

                } else {

                    this.shootingEnd = false;
                }
            }

            //check for right input
            if (GameInput.IsKeyDown(Keys.D) && this.canMove == true && this.shooting == false || this.shootingEnd == true && this.direction == 1) {

                this.playerSprite.rectangle = new Rectangle(0, 0, 92, 90);
                
                if (this.shooting == true || this.shootingEnd == true) {

                    this.direction = 1;

                    this.playerSprite.position.Y += 29;
                    this.shooting = false;
                }

                if (this.shootingEnd == true && this.changeDirection == true) {

                    this.direction = 1;
                    this.changeDirection = false;
                    this.shootingEnd = false;

                } else if (this.changeDirection == true) {

                    this.direction = 1;
                    this.playerSprite.position.X += this.playerSprite.rectangle.Width / 2;
                    this.changeDirection = false;
                    this.shootingEnd = false;

                } else {

                    this.shootingEnd = false;
                }
            }

            if (this.shooting == false) {

                int x = this.velocity.Y < -8 ? 92 : 0;
                int y = this.direction == 1 ? 0 : 90;

                this.playerSprite.rectangle = new Rectangle(x, y, 92, 90);
            }
        }

        //draw
        public override void Draw(SpriteBatch b) {

            this.playerSprite.Draw(b, this.playerSprite.rectangle);

            if (Main.debugMode) {

                b.Draw(Main.pixel, this.playerHitbox, Color.Red * Debug.debugOpacity);
            }
        }

        //getters and setters
        public Vector2 getPosition() => this.playerSprite.position;

        public Vector2 getVelocity() => this.velocity;

        public void setVelocityY(float y) => this.velocity.Y = y;

        public void setRectangle(Rectangle rectangle) => this.playerSprite.rectangle = rectangle;

        public Rectangle getHitbox() => this.playerHitbox;

        public void setPosition(float x, float y) {

            this.playerSprite.position.X = x;
            this.playerSprite.position.Y = y;
        }

        public void setJump(bool jump) => this.jump = jump;

        public void setJumpVelocity(float jumpVelocity) => this.jumpVelocity = jumpVelocity;

        public void setSpringJump(bool spring) => this.spring = spring;

        public int getDirection() => this.direction;

        public void setDirection(int direction) => this.direction = direction;
    }
}