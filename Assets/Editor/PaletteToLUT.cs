using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Editor
{
    public static class PaletteToLUT
    {
        [MenuItem("Assets/To LUT")]
        public static void ToLUT()
        {
            var uniquePixels = ReadSelectionUniqueColors(out var path);
            CreateLUTWithDialog(path, uniquePixels.ToArray());
        }
        
        //Create new variants with this
        [MenuItem("Assets/To LUT Shaded")]
        public static void ToLUTShaded()
        {
            var uniquePixels = ReadSelectionUniqueColors(out var path);
            CreateLUTWithDialog(path, uniquePixels.SelectMany(color => new[]{color, color.Lightness(0.8f), color.Lightness(1.2f), color.Lightness(2f)}).ToArray());
        }

        private static HashSet<Lab> ReadSelectionUniqueColors(out string path)
        {
            path = "";
            var obj = Selection.objects.FirstOrDefault();
            if(obj is not Texture2D tex || tex == null)
                if (obj is not Sprite sprite || sprite == null)
                    return new HashSet<Lab>();
                else
                    tex = sprite.texture;
            path = AssetDatabase.GetAssetPath(obj);
            
            var copy = new Texture2D(tex.width, tex.height, tex.format, false);
            copy.LoadRawTextureData(tex.GetRawTextureData());

            var uniqueColors = copy.GetPixels().ToHashSet().Select(c => c.ToXYZ().ToLab()).ToHashSet();
            Object.DestroyImmediate(copy);
            return uniqueColors;
        }

        public static void CreateLUTWithDialog(string path, params Lab[] uniquePixels)
        {
            var paletteAssetPath = EditorUtility.SaveFilePanel("Save lut", "", $"{Path.GetFileNameWithoutExtension(path)}-lut", "png");
            
            if (!File.Exists(paletteAssetPath))
            {
                var paletteTexture = new Texture2D(4096, 4096, TextureFormat.RGB24, false);
                var sortingBuffer = new List<Lab>(uniquePixels);
                
                var colorBuffer = new Color[4096*4096];
                for (int x = 0; x < 4096; x++)
                {
                    for (int y = 0; y < 4096; y++)
                    {
                        var tileX = Mathf.FloorToInt(x / 256f);
                        var tileY = Mathf.FloorToInt(y / 256f);
                        var r = x - tileX * 256;
                        var g = y - tileY * 256;
                        var b = tileX + tileY * 16;
                        var color = new Color32((byte)r, (byte)g, (byte)b, 255);
                        var labColor = ((Color)color).ToXYZ().ToLab();
                        
                        var minDelta = 99999d;
                        var closestColor = sortingBuffer[0];
                        for (int i = 0; i < sortingBuffer.Count; i++)
                        {
                            var delta = labColor - sortingBuffer[i];
                            if (delta < minDelta)
                            {
                                minDelta = delta;
                                closestColor = sortingBuffer[i];
                            }
                        }
                        colorBuffer[x + y * 4096] = closestColor.ToXYZ().ToColor();
                        // colorBuffer[x + y * 4096] = labColor.ToXYZ().ToColor(); // Generate Default LUT
                    }
                }
                paletteTexture.SetPixels(colorBuffer);
                paletteTexture.Apply();
                
                // AssetDatabase.CreateAsset(paletteTexture, paletteAssetPath);
                File.WriteAllBytes(paletteAssetPath, paletteTexture.EncodeToPNG());
            }
            
        }

        [MenuItem("Assets/ToLUT", true)]
        public static bool ToLUTValidation()
        {
            var obj = Selection.objects.FirstOrDefault();
            return obj is Sprite sprite && sprite != null ||
                   obj is Texture2D tex && tex != null;
        }

        public static XYZ ToXYZ(this in Color color)
        {
            var (r, g, b) = (Convert.ToDouble(color.r), Convert.ToDouble(color.g), Convert.ToDouble(color.b));
            XYZ output = default;

            if (r > 0.04045) r = Math.Pow((r + 0.055) / 1.055, 2.4);
            else r /= 12.92;
            if (g > 0.04045) g = Math.Pow((g + 0.055) / 1.055, 2.4);
            else g /= 12.92;
            if (b > 0.04045) b = Math.Pow((b + 0.055) / 1.055, 2.4);
            else b /= 12.92;

            r *= 100;
            g *= 100;
            b *= 100;

            output.x = r * 0.4124 + g * 0.3576 + b * 0.1805;
            output.y = r * 0.2126 + g * 0.7152 + b * 0.0722;
            output.z = r * 0.0193 + g * 0.1192 + b * 0.9505;
            
            return output;
        }
        
        [Serializable]
        public struct XYZ
        {
            public double x;
            public double y;
            public double z;

            public Lab ToLab()
            {
                Lab output = default;
                var refX = x / 95.047;
                var refY = y / 100.000;
                var refZ = z / 108.883;

                if (refX > 0.008856) refX = Math.Pow(refX, 1d / 3);
                else refX = 7.787 * refX + 16d / 116;
                if (refY > 0.008856) refY = Math.Pow(refY, 1d / 3);
                else                    refY = 7.787 * refY + 16d / 116;
                if (refZ > 0.008856) refZ = Math.Pow(refZ, 1d / 3);
                else refZ = 7.787 * refZ + 16d / 116;

                output.l = 116 * refY - 16;
                output.a = 500 * (refX - refY);
                output.b = 200 * (refY - refZ);
                return output;
            }

            public Color ToColor()
            {
                Color output = default;
                var X = x / 100;
                var Y = y / 100;
                var Z = z / 100;

                output.r = Convert.ToSingle(X * 3.2406 + Y * -1.5372 + Z * -0.4986);
                output.g = Convert.ToSingle(X * -0.9689 + Y * 1.8758 + Z * 0.0415);
                output.b = Convert.ToSingle(X * 0.0557 + Y * -0.2040 + Z * 1.0570);
                output.a = 1;
                
                if (output.r > 0.0031308) output.r = Convert.ToSingle(1.055 * Math.Pow(output.r, (1d / 2.4)) - 0.055);
                else output.r = 12.92f * output.r;
                if (output.g > 0.0031308) output.g = Convert.ToSingle(1.055 * Math.Pow(output.g, (1 / 2.4)) - 0.055);
                else output.g = 12.92f * output.g;
                if (output.b > 0.0031308) output.b = Convert.ToSingle(1.055 * Math.Pow(output.b, (1 / 2.4)) - 0.055);
                else output.b = 12.92f * output.b;
                
                return output;
            }

            public override string ToString() => $"XYZ({x};{y};{z})";
        }
        
        [Serializable]
        public struct Lab
        {
            public double l;
            public double a;
            public double b;

            public static double operator -(Lab a, Lab b) => a.DeltaE(b);
            public double DeltaE(Lab other) => Math.Sqrt((l - other.l) * (l - other.l)+(a - other.a)*(a - other.a)+(b - other.b)*(b - other.b));

            public override string ToString() => $"CIE-Lab({l}*, {a}*, {b}*)";

            public XYZ ToXYZ()
            {
                XYZ output = default;
                
                output.y = (l + 16) / 116;
                output.x = a / 500 + output.y;
                output.z = output.y - b / 200;

                if (Math.Pow(output.y, 3) > 0.008856) output.y = Math.Pow(output.y, 3);
                else output.y = (output.y - 16d / 116) / 7.787;
                if (Math.Pow(output.x, 3) > 0.008856) output.x = Math.Pow(output.x, 3);
                else output.x = (output.x - 16d / 116) / 7.787;
                if (Math.Pow(output.z, 3) > 0.008856) output.z = Math.Pow(output.z, 3);
                else output.z = (output.z - 16d / 116) / 7.787;
                
                output.x *= 95.047;
                output.y *= 100.000;
                output.z *= 108.883;
                
                return output;
            }

            public Lab Lightness(float multiplier)
            {
                var intermediate = this;
                intermediate.l *= multiplier;
                return intermediate;
            }
        }
    }

}