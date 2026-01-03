using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoDoodle.Entity;
using MonoDoodle.Util;
using System;
using System.Collections.Generic;

namespace MonoDoodle.GameModule.States {
    public class Level : GameState {

        //score
        private int score;
        private float scoreIncrease;

        //background and player
        private Sprite background;
        private Player player;

        //platforms list and settings
        private List<Platform> platforms;
        private int minplatformOffset;
        private int maxPlatformOffset;
        private int maxPlatformCount;
        private int breakableFrequency;
        private int movingFrequency;
        private int springFrequency;

        //bullets list
        private List<Bullet> bullets;

        //enemy
        private Enemy enemy;
        private Enemy nullEnemy;
        private int lastEnemyScore;
        private int enemySpawnChance;

        //game over states
        public bool gameOver;
        public bool gameOverMonster;

        //texts
        private string gameOverText;
        private string scoreText;
        private string restartMessage;

        public Level() {

            this.score = 0;
            this.scoreIncrease = 0f;

            this.player = new Player();

            this.platforms = new List<Platform>();
            this.minplatformOffset = 40;
            this.maxPlatformOffset = 200;
            this.maxPlatformCount = 15;
            this.breakableFrequency = 10;
            this.movingFrequency = 10;
            this.springFrequency = 30;

            this.bullets = new List<Bullet>();

            this.enemy = new Enemy();
            this.nullEnemy = new Enemy();
            this.nullEnemy.setPosition(Main.getScreenDimensions() * -1);
            this.nullEnemy.isNull = true;
            this.enemy.isNull = true;
            this.lastEnemyScore = 0;
            this.enemySpawnChance = 15000;

            this.gameOver = false;
            this.gameOverMonster = false;

            this.gameOverText = "Game Over!";
            this.scoreText = "Score: ";
            this.restartMessage = "    Press Enter to Restart\nPress Backspace for Main Menu";
        }

        //load
        public override void LoadContent() {

            Texture2D backgroundTexture = Main.contentManager.Load<Texture2D>("Sprites\\Background");
            this.background = new Sprite(backgroundTexture, new Vector2(0, 0));

            this.player.LoadContent();
            this.player.setPosition(Main.getScreenDimensions().X / 2 - this.player.getHitbox().Width / 2, Main.getScreenDimensions().Y - 144 - this.player.getHitbox().Height);
        }

        public override void UnloadContent() { }

        //update
        public override void Update(GameTime dt) {

            //System.Diagnostics.Debug.WriteLine(this.score);

            float timeElapsed = (float)dt.ElapsedGameTime.TotalSeconds;

            if (this.gameOver == true) {

                this.afterGame();

            } else if (this.gameOver == false && this.gameOverMonster == true) {

                this.fallPlayer();
            } 

            if (this.gameOver == false) {

                if (this.gameOverMonster == false) this.checkCollision();

                this.checkGameOver();
            }

            this.player.Update(dt);

            this.updatePlatforms(timeElapsed);

            this.spawnPlatform();

            this.spawnEnemy();

            this.enemy.Update(dt);

            this.moveEnemy(timeElapsed);

            foreach (Platform p in this.platforms) {

                p.Update(dt);
            }

            this.destroyeBreakablePlatform();

            if (this.player.shootBullet == true) {

                int randomSound = Main.random.Next(1, 3);
                string shootSound = "shoot" + randomSound;

                GameSoundManager.soundInstances[shootSound].Stop();
                GameSoundManager.soundInstances[shootSound].Volume = GameSoundManager.volume / 2f;
                GameSoundManager.soundInstances[shootSound].Play();

                this.spawnBullet();
                this.player.shootBullet = false;
            }

            if (this.bullets.Count > 0) {

                foreach (Bullet bullet in this.bullets) {

                    bullet.Update(dt);
                }
            }

            this.updateBullet();
        }

        //destroy platform
        private void destroyeBreakablePlatform() {

            for (int i = 0; i < this.platforms.Count; i++) {
            
                if (this.platforms[i].getPlatformType() != PlatformType.Breakable) continue;

                if (this.platforms[i].isBreaking == true && this.platforms[i].destroy == true) {

                    this.platforms.RemoveAt(i);
                }
            }
        }

        //collision detection
        private void checkCollision() {

            foreach (Platform p in this.platforms) {

                if (p.hasSpring == true && this.calculateCollision(this.player.getHitbox(), p.getSpringHitbox()) && p.getSpringable() == true && p.getJumpable() == true) {

                    this.player.setSpringJump(true);
                    p.setSpringRectangle(new Rectangle(34, 0, 34, 55));
                }

                if (this.calculateCollision(this.player.getHitbox(), p.getPlatformHitbox()) && p.getPlatformType() != PlatformType.Breakable && p.getJumpable() == true) {

                    this.player.setJump(true);
                }

                if (this.player.getHitbox().Intersects(this.enemy.getHitbox()) && this.enemy.getJumpable() == true) {

                    this.player.setJump(true);
                    this.enemy = this.nullEnemy;

                    GameSoundManager.soundInstances["jumponmonster"].Volume = GameSoundManager.volume / 2f;
                    GameSoundManager.soundInstances["jumponmonster"].Play();
                }
            }

            for (int i = 0; i < this.platforms.Count; i++) {

                if (this.platforms[i].getPlatformType() != PlatformType.Breakable) continue;

                if (this.calculateCollision(this.player.getHitbox(), this.platforms[i].getPlatformHitbox()) && this.platforms[i].isBreaking == false && this.platforms[i].getJumpable() == true) {

                    GameSoundManager.soundInstances["break"].Stop();
                    GameSoundManager.soundInstances["break"].Volume = GameSoundManager.volume / 2f;
                    GameSoundManager.soundInstances["break"].Play();

                    this.platforms[i].isBreaking = true;
                }
            }

            if (this.player.getHitbox().Intersects(this.enemy.getHitbox()) && this.enemy.isNull == false) {

                this.gameOverMonster = true;
                GameSoundManager.soundInstances["monster-crash"].Volume = GameSoundManager.volume / 2f;
                GameSoundManager.soundInstances["monster-crash"].Play();
            }
        }

        //calculate collision
        private bool calculateCollision(Rectangle r1, Rectangle r2) {

            if (r1.Intersects(r2)) {

                return true;
            }

            return false;
        }

        //check game over
        private void checkGameOver() {

            if (this.player.getPosition().Y > Main.getScreenDimensions().Y) {

                this.gameOver = true;

                GameSoundManager.soundInstances["fall"].Volume = GameSoundManager.volume / 5f;
                GameSoundManager.soundInstances["fall"].Play();
            }
        }

        //after game over
        private void afterGame() {

            if (this.score > Main.highScore) Main.highScore = this.score;

            this.player.updateHitbox();
            this.player.canMove = false;
            
            if (this.gameOverMonster == false) {

                this.player.enableGravity = false;
                this.player.setVelocityY(0);
            }

            //input to restart or go to menu
            if (GameInput.IsKeyDown(Keys.Back)) GameStateManager.ChangeState(GameStates.MENU, GameStateManager.menuState);
            if (GameInput.IsKeyDown(Keys.Enter)) GameStateManager.ChangeLocalState();

            //reset level
            if (Helper.resetState == true) {

                this.gameOverMonster = false;
                this.gameOver = false;
                this.score = 0;
                this.scoreIncrease = 0f;
                this.lastEnemyScore = 0;
                this.platforms.Clear();
                this.enemy = this.nullEnemy;
                this.player.canMove = true;
                this.player.enableGravity = true;
                this.player.setDirection(1);
                this.player.setRectangle(new Rectangle(0, 0, 92, 90));
                this.player.setPosition(Main.getScreenDimensions().X / 2 - this.player.getHitbox().Width / 2, Main.getScreenDimensions().Y - 144 - this.player.getHitbox().Height);
                GameSoundManager.soundInstances["fall"].Stop();
            }
        }

        //player fall after monster collision
        private void fallPlayer() {

            this.player.canMove = false;
        }

        //spawn platform
        private void spawnPlatform() {

            //initial platform
            if (this.platforms.Count == 0) {

                Platform p = new Platform();

                p.LoadContent();

                p.setPlatformPosition(new Vector2(Main.getScreenDimensions().X / 2 - p.getPlatformRectangle().Width / 2, Main.getScreenDimensions().Y - 120));

                this.platforms.Add(p);
            }

            //other platforms
            if (this.platforms.Count < this.maxPlatformCount) {

                Platform p = new Platform();
                p.LoadContent();

                //random x position
                float posX = Main.random.Next(0, (int)(Main.getScreenDimensions().X - p.getPlatformPosition().X));

                //random y position based on last platform
                int posYoffset = Main.random.Next(this.minplatformOffset, this.maxPlatformOffset);
                float posY = this.platforms[this.platforms.Count - 1].getPlatformPosition().Y - posYoffset;

                p.setPlatformPosition(new Vector2(posX, posY));

                if (this.score > 1000) {

                    //chance for moving platform
                    int isMoving = Main.random.Next(0, this.movingFrequency);

                    if (isMoving == 0) {

                        p.setPlatformType(PlatformType.Moving);
                        p.setPlatformRectangle(new Rectangle(114, 0, 114, 30));
                        p.setSpeed();

                        this.platforms.Add(p);
                        return;
                    }
                }

                //chance for breakable platform
                int isBreakable = Main.random.Next(0, this.breakableFrequency);

                //ensure no consecutive breakable platforms
                if (isBreakable == 0 && this.platforms[this.platforms.Count - 1].getPlatformType() != PlatformType.Breakable) {

                    p.setPlatformType(PlatformType.Breakable);
                    p.setPlatformRectangle(new Rectangle(0, 30, 120, 29));

                } else {

                    //chance for spring
                    int hasSpring = Main.random.Next(0, this.springFrequency);
                    if (hasSpring == 1) p.spawnSpring();

                    p.setPlatformType(PlatformType.Default);
                }

                this.platforms.Add(p);
            }
        }

        //update platforms
        private void updatePlatforms(float timeElapsed) {

            if (this.player.getPosition().Y <= Main.getScreenDimensions().Y / 2 - this.player.getHitbox().Height && this.player.getVelocity().Y < 0) {

                for (int i = 0; i < this.platforms.Count; i++) {

                    //move platforms down based on player velocity
                    this.platforms[i].setPlatformPosition(new Vector2(this.platforms[i].getPlatformPosition().X, this.platforms[i].getPlatformPosition().Y - this.player.getVelocity().Y));

                    //increase score based on player upward movement
                    this.scoreIncrease += -this.player.getVelocity().Y / 6f;
                    this.score = (int)this.scoreIncrease;
                }
            }

            //remove platforms that are off screen
            for (int i = 0; i < this.platforms.Count; i++) {

                if (this.platforms[i].getPlatformPosition().Y > Main.getScreenDimensions().Y) {

                    this.platforms.RemoveAt(i);
                }
            }

            this.updatePlatformJumpable();
        }

        //check and update platform jumpable states
        private void updatePlatformJumpable() {

            foreach (Platform p in this.platforms) {

                p.setJumpablePlatform(this.player, p);
            }
        }

        //update bullets
        private void updateBullet() {

            for (int i = 0; i < this.bullets.Count; i++) {

                if (this.bullets[i].getPosition().Y < -this.bullets[i].getHitbox().Height || (this.bullets[i].getHitbox().Intersects(this.enemy.getHitbox()) && this.enemy.isNull == false)) {

                    //check collision with enemy
                    if (this.bullets[i].getHitbox().Intersects(this.enemy.getHitbox()) && this.enemy.isNull == false) {

                        GameSoundManager.soundInstances["monsterdie"].Volume = GameSoundManager.volume / 2f;
                        GameSoundManager.soundInstances["monsterdie"].Play();

                        this.enemy = this.nullEnemy;
                    }

                    //remove bullet
                    this.bullets.RemoveAt(i);
                }
            }
        }

        //spawn bullet
        private void spawnBullet() {

            Bullet b = new Bullet();
            b.LoadContent();
            b.setPosition(new Vector2(this.player.getPosition().X + this.player.getHitbox().Width / 2 - b.getHitbox().Width / 2, this.player.getPosition().Y));

            this.bullets.Add(b);
        }

        //spawn enemy
        private void spawnEnemy() {

            //random chance to spawn enemy based on score
            int enemySpawnChance = Main.random.Next(0, this.enemySpawnChance);

            if (this.score > this.lastEnemyScore + enemySpawnChance + 12000) {

                this.lastEnemyScore = score;

                this.enemy = new Enemy();
                this.enemy.setY(this.platforms[this.platforms.Count - 1].getPlatformPosition().Y);
            }
        }

        //move enemy
        private void moveEnemy(float timeElapsed) {

            //move enemy down based on player upward movement
            if (this.player.getPosition().Y <= Main.getScreenDimensions().Y / 2 - this.player.getHitbox().Height && this.player.getVelocity().Y < 0) {

                this.enemy.setY(this.enemy.getY() + -this.player.getVelocity().Y);
            }

            //remove enemy if off screen
            if (this.enemy.getY() > Main.getScreenDimensions().Y + 300) {

                this.enemy = this.nullEnemy;
            }

            //update enemy jumpable state
            if (this.enemy.getJumpable() == false) {

                if (this.player.getPosition().Y + this.player.getHitbox().Height + 2 < this.enemy.getHitbox().Y - 23) {

                    this.enemy.setJumpable(true);
                }

            } else {

                if (this.player.getPosition().Y + 64 >= this.enemy.getHitbox().Y) {

                    this.enemy.setJumpable(false);
                }
            } 
        }

        //draw
        public override void Draw(SpriteBatch b) {

            this.background.Draw(b);

            foreach (Platform p in this.platforms) {

                p.Draw(b);
            }

            if (this.bullets.Count > 0) {

                foreach (Bullet bullet in this.bullets) {

                    bullet.Draw(b);
                }
            }

            if (this.enemy.isNull == false) this.enemy.Draw(b);

            this.player.Draw(b);

            if (this.gameOver == true && Helper.resetState == false) {

                b.DrawString(Main.font, this.gameOverText, new Vector2(Main.getScreenDimensions().X / 2 - Main.font.MeasureString(this.gameOverText).X / 2 * 2.5f + 12, Main.getScreenDimensions().Y / 2 - Main.font.MeasureString(this.gameOverText).Y - 128), Color.Red, 0f, Vector2.Zero, 2.5f, SpriteEffects.None, 0.98f);
                b.DrawString(Main.font, this.scoreText + this.score, new Vector2(Main.getScreenDimensions().X / 2 - Main.font.MeasureString(this.scoreText + this.score).X + 8, Main.getScreenDimensions().Y / 2 - 54), Color.Black, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0.99f);
                b.DrawString(Main.font, this.restartMessage, new Vector2(Main.getScreenDimensions().X / 2 - Main.font.MeasureString(this.restartMessage).X / 2 + 12, Main.getScreenDimensions().Y / 2 + 64), Color.Brown, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0.99f);

            } else {

                b.DrawString(Main.font, "score: " + this.score, new Vector2(10, 10), Color.Black);
            }
        }
    }
}