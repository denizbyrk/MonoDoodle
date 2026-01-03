using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoDoodle.GameModule;
using MonoDoodle.GameModule.States;
using MonoDoodle.Util;
using System;

namespace MonoDoodle {
    public class Main : Game {

        //screen dimensions
        private const int WIDTH = 600;
        private const int HEIGHT = (int)(WIDTH * 1.6);

        //graphics and content 
        private GraphicsDeviceManager graphics;
        private SpriteBatch b;
        public static ContentManager contentManager;
        public static Texture2D pixel;

        //current game state
        public static GameState currentGameState;

        //highscore
        public static int highScore = 0;

        //random generator and debug mode
        public static Random random = new Random();
        public static bool debugMode = false;

        //game font
        public static SpriteFont font;

        //constructor
        public Main() {

            //graphics setup
            this.graphics = new GraphicsDeviceManager(this);
            this.graphics.SynchronizeWithVerticalRetrace = true;

            //window setup
            this.Window.Title = "MonoDoodle";
            this.Window.AllowUserResizing = false;
            this.Window.AllowAltF4 = true;

            //content setup
            this.Content.RootDirectory = "Content";

            //set frame rate
            this.IsFixedTimeStep = true;

            //set mouse visibility
            this.IsMouseVisible = true;
        }

        //initialize
        protected override void Initialize() {

            //set screen dimensions
            this.graphics.PreferredBackBufferWidth = Main.WIDTH;
            this.graphics.PreferredBackBufferHeight = Main.HEIGHT;
            this.graphics.ApplyChanges();

            base.Initialize();
        }

        //load content
        protected override void LoadContent() {

            //create a 1x1 white pixel texture
            Main.pixel = new Texture2D(this.GraphicsDevice, 1, 1);
            Main.pixel.SetData<Color>(new Color[] { Color.White });

            this.b = new SpriteBatch(this.GraphicsDevice);

            Main.contentManager = new ContentManager(this.Content.ServiceProvider, "Content");

            Main.font = Main.contentManager.Load<SpriteFont>("Font");

            GameSoundManager.Load();

            Helper.Init();

            //initialize game states
            GameStateManager.menuState = new Menu();
            GameStateManager.playingState = new Level();

            //load game state content
            GameStateManager.menuState.LoadContent();
            GameStateManager.playingState.LoadContent();

            //set initial game state
            Main.currentGameState = GameStateManager.menuState;
            GameStateManager.gameState = GameStates.MENU;
        }

        //unload content
        protected override void UnloadContent() {

            Main.currentGameState.UnloadContent();

            base.UnloadContent();
        }

        //update
        protected override void Update(GameTime dt) {

            //only update if the game window is active
            if (this.IsActive == true) {

                GameInput.Update();

                Debug.Update();

                Helper.Update(dt);

                Main.currentGameState.Update(dt);

                if (GameStateManager.goNext == true) GameStateManager.Update();

                GameSoundManager.Update();
            }

            base.Update(dt);
        }

        //draw
        protected override void Draw(GameTime dt) {

            //set bg color to black
            this.GraphicsDevice.Clear(Color.Black);

            //begin spritebatch
            this.b.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null, null);

            //draw current game state
            Main.currentGameState.Draw(this.b);
            Helper.Draw(this.b);

            this.b.End();

            base.Draw(dt);
        }

        //get screen dimensions
        public static Vector2 getScreenDimensions() => new Vector2(Main.WIDTH, Main.HEIGHT);
    }
}