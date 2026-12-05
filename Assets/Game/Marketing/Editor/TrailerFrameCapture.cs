using System;
using System.IO;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace TwinEdge.Marketing.Editor
{
    internal sealed class TrailerFrameCapture : IDisposable
    {
        readonly Camera camera;
        readonly RenderTexture target, previous;
        readonly Texture2D pixels;
        internal readonly int width, height;
        internal string Format => target.graphicsFormat.ToString();
        internal string Method => "Camera.Render / ReadPixels / RGB24 PNG";

        internal TrailerFrameCapture(Camera camera, int width, int height)
        {
            this.camera = camera;
            this.width = width;
            this.height = height;
            previous = RenderTexture.active;
            try
            {
                target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
                {
                    name = "Trailer capture SDR",
                    antiAliasing = 1
                };
                if (!target.Create() || target.graphicsFormat != GraphicsFormat.R8G8B8A8_SRGB)
                    throw new InvalidOperationException("Cannot create the required sRGB render target: " + target.graphicsFormat);
                pixels = new Texture2D(width, height, TextureFormat.RGB24, false);
                camera.targetTexture = target;
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        void Read()
        {
            RenderTexture.active = target;
            pixels.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
            RenderTexture.active = previous;
        }

        internal void Save(string path, bool firstFrame)
        {
            camera.Render();
            Read();
            if (firstFrame)
            {
                var data = pixels.GetRawTextureData<byte>();
                int nonDark = 0, magenta = 0, samples = 0;
                for (int i = 0; i < data.Length; i += 303)
                {
                    byte r = data[i], g = data[i + 1], b = data[i + 2];
                    if (r > 16 || g > 16 || b > 16) nonDark++;
                    if (r > 220 && g < 20 && b > 220) magenta++;
                    samples++;
                }
                if (nonDark < samples / 20 || magenta > samples / 1000)
                    throw new InvalidOperationException($"Suspicious first frame (non-dark {nonDark}, magenta {magenta}, samples {samples}).");
            }
            WritePng(path);
        }

        void WritePng(string path)
        {
            var png = pixels.EncodeToPNG();
            if (png == null || png.Length < 256) throw new IOException("Invalid frame PNG: " + path);
            File.WriteAllBytes(path + ".partial", png);
            File.Move(path + ".partial", path);
        }

        internal object CompareReadback(string directory)
        {
            camera.Render();
            Read();
            var sync = pixels.GetRawTextureData<byte>();
            WritePng(Path.Combine(directory, "readpixels-reference.png"));

            bool asyncSupported = SystemInfo.supportsAsyncGPUReadback;
            if (!asyncSupported) return new { asyncSupported, result = "Unsupported; synchronous path selected" };
            var request = AsyncGPUReadback.Request(target, 0);
            request.WaitForCompletion();
            if (request.hasError) return new { asyncSupported, result = "Device request failed; synchronous path selected" };
            NativeArray<Color32> async = request.GetData<Color32>();
            if (async.Length != width * height) throw new InvalidOperationException("Unexpected async pixel count.");
            long same = 0, flipped = 0;
            int maxChannelError = 0;
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;
                var pixel = async[index];
                var opposite = async[(height - 1 - y) * width + x];
                byte r = sync[index * 3], g = sync[index * 3 + 1], b = sync[index * 3 + 2];
                int dr = Math.Abs(r - pixel.r), dg = Math.Abs(g - pixel.g), db = Math.Abs(b - pixel.b);
                maxChannelError = Math.Max(maxChannelError, Math.Max(dr, Math.Max(dg, db)));
                same += dr + dg + db;
                flipped += Math.Abs(r - opposite.r) + Math.Abs(g - opposite.g) + Math.Abs(b - opposite.b);
            }
            return new { asyncSupported, result = "Compared same rendered target; synchronous path selected",
                meanRgbError = (double)same / sync.Length, flippedMeanRgbError = (double)flipped / sync.Length, maxChannelError };
        }

        public void Dispose()
        {
            RenderTexture.active = previous;
            camera.targetTexture = null;
            if (pixels) Object.DestroyImmediate(pixels);
            if (target)
            {
                target.Release();
                Object.DestroyImmediate(target);
            }
        }
    }
}
