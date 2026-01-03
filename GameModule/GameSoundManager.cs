using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using System.Collections.Generic;

namespace MonoDoodle.GameModule {
    public class GameSoundManager {

        //sound volume
        public static float volume = 0.1f;

        //sound dictionaries
        private static Dictionary<string, SoundEffect> sounds;
        public static Dictionary<string, SoundEffectInstance> soundInstances;

        //load
        public static void Load() {

            GameSoundManager.sounds = new Dictionary<string, SoundEffect> {

                {"jump", Main.contentManager.Load<SoundEffect>("Sounds\\jump")},
                {"shoot1", Main.contentManager.Load<SoundEffect>("Sounds\\shoot1")},
                {"shoot2", Main.contentManager.Load<SoundEffect>("Sounds\\shoot2")},
                {"break", Main.contentManager.Load<SoundEffect>("Sounds\\break")},
                {"spring", Main.contentManager.Load<SoundEffect>("Sounds\\springjump")},
                {"swing", Main.contentManager.Load<SoundEffect>("Sounds\\swing")},
                {"fall", Main.contentManager.Load<SoundEffect>("Sounds\\fall")},
                {"monster", Main.contentManager.Load<SoundEffect>("Sounds\\monster")},
                {"monsterdie", Main.contentManager.Load<SoundEffect>("Sounds\\monsterdie")},
                {"monster-crash", Main.contentManager.Load<SoundEffect>("Sounds\\monster-crash")},
                {"jumponmonster", Main.contentManager.Load<SoundEffect>("Sounds\\jumponmonster")}
            };

            GameSoundManager.soundInstances = new Dictionary<string, SoundEffectInstance>();

            foreach (var s in GameSoundManager.sounds) {

                GameSoundManager.soundInstances.Add(s.Key, s.Value.CreateInstance());
            }

            foreach (var si in GameSoundManager.soundInstances) {

                si.Value.Volume = GameSoundManager.volume;
            }
        }

        //stop all sounds
        public static void StopAll() {

            foreach (var si in GameSoundManager.soundInstances) {

                si.Value.Stop();
            }
        }

        //update
        public static void Update() {

            GameSoundManager.volume = MathHelper.Clamp(GameSoundManager.volume, 0f, 1f);
        }
    }
}