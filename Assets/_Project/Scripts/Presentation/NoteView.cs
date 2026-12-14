using System.Text;
using UnityEngine;

namespace Comments.Presentation
{
    /// <summary>
    /// A sheet in the world. Taken, it comes up to the camera, turns into readable paper and the
    /// text is typed letter by letter; put back, it is a dull sheet again.
    /// </summary>
    public sealed class NoteView : MonoBehaviour
    {
        public Renderer Paper;
        public Material ReadingPaper;
        public TextMesh Label;
        public AudioSource Sound;

        /// <summary>Size of the sheet in metres.</summary>
        public Vector2 Size = new Vector2(0.5f, 0.62f);

        /// <summary>Characters per line: the font is monospaced.</summary>
        public int Columns = 24;
        public float CharactersPerSecond = 65f;
        public float Delay = 0.45f;
        public float Smoothing = 8f;

        Camera eye;
        Material resting;
        Vector3 home;
        Quaternion homeRotation;
        AudioClip key;
        string full = "";
        int typed;
        float time;

        void Awake()
        {
            home = transform.position;
            homeRotation = transform.rotation;
            resting = Paper.sharedMaterial;
            key = KeyClick();
            Label.text = "";
        }

        public void Take(Camera camera, string text, string signature)
        {
            eye = camera;
            full = Wrap(text, Columns) + "\n\n" + ("— " + signature).PadLeft(Columns);
            typed = 0;
            time = -Delay;
            Paper.sharedMaterial = ReadingPaper;
        }

        public void Put()
        {
            eye = null;
            Paper.sharedMaterial = resting;
            Label.text = "";
        }

        void LateUpdate()
        {
            Vector3 position = home;
            Quaternion rotation = homeRotation;
            if (eye != null)
            {
                // As far as needed to fit in the frame, wide (16:9) or tall (9:16).
                float tan = 2f * Mathf.Tan(eye.fieldOfView * 0.5f * Mathf.Deg2Rad);
                float distance = Mathf.Max(Size.y / (0.82f * tan), Size.x / (0.9f * tan * eye.aspect));
                position = eye.transform.position + eye.transform.forward * distance;
                rotation = eye.transform.rotation;
                Type();
            }
            float blend = 1f - Mathf.Exp(-Smoothing * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, position, blend);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, blend);
        }

        void Type()
        {
            time += Time.deltaTime;
            int wanted = Mathf.Clamp((int)(time * CharactersPerSecond), 0, full.Length);
            if (wanted == typed) return;
            typed = wanted;
            Label.text = full.Substring(0, typed);

            if (char.IsWhiteSpace(full[typed - 1])) return;
            Sound.pitch = Random.Range(0.88f, 1.12f);
            Sound.PlayOneShot(key, 0.45f);
        }

        /// <summary>Breaks lines between words, keeping the writer's own line breaks.</summary>
        static string Wrap(string text, int columns)
        {
            var result = new StringBuilder();
            string[] paragraphs = text.Replace("\r", "").Split('\n');
            for (int p = 0; p < paragraphs.Length; p++)
            {
                if (p > 0) result.Append('\n');
                int length = 0;
                foreach (string word in paragraphs[p].Split(' '))
                {
                    if (length > 0 && length + 1 + word.Length > columns)
                    {
                        result.Append('\n');
                        length = 0;
                    }
                    if (length > 0)
                    {
                        result.Append(' ');
                        length++;
                    }
                    result.Append(word);
                    length += word.Length;
                }
            }
            return result.ToString();
        }

        /// <summary>A typewriter key made by code: a very short burst of noise that dies at once.</summary>
        static AudioClip KeyClick()
        {
            const int rate = 44100;
            var samples = new float[rate / 25];
            var noise = new System.Random(7);
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)rate;
                float hiss = (float)(noise.NextDouble() * 2.0 - 1.0);
                float thud = Mathf.Sin(t * 2f * Mathf.PI * 1800f);
                samples[i] = (hiss * 0.6f + thud * 0.4f) * Mathf.Exp(-t * 220f);
            }
            AudioClip clip = AudioClip.Create("Key", samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
