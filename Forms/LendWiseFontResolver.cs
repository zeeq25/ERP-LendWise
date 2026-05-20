using PdfSharp.Fonts;
using System;
using System.IO;

namespace LendWise_ERP
{
    public class LendWiseFontResolver : IFontResolver
    {
        // Family name used by XFont
        public const string FamilySegoeUI = "SegoeUI";

        private static bool _applied;

        // Register once
        public static void Apply()
        {
            if (_applied) return;

            GlobalFontSettings.FontResolver = new LendWiseFontResolver();
            _applied = true;
        }

        // Maps font requests to actual face names
        public FontResolverInfo ResolveTypeface(
            string familyName,
            bool isBold,
            bool isItalic)
        {
            if (familyName.Equals(FamilySegoeUI,
                    StringComparison.OrdinalIgnoreCase))
            {
                if (isBold && isItalic)
                    return new FontResolverInfo("SegoeUI#BI");

                if (isBold)
                    return new FontResolverInfo("SegoeUI#B");

                if (isItalic)
                    return new FontResolverInfo("SegoeUI#I");

                return new FontResolverInfo("SegoeUI#R");
            }

            // fallback
            return new FontResolverInfo("SegoeUI#R");
        }

        // Loads actual font bytes
        public byte[] GetFont(string faceName)
        {
            string windowsFonts =
                Environment.GetFolderPath(Environment.SpecialFolder.Fonts);

            switch (faceName)
            {
                case "SegoeUI#R":
                    return File.ReadAllBytes(
                        Path.Combine(windowsFonts, "segoeui.ttf"));

                case "SegoeUI#B":
                    return File.ReadAllBytes(
                        Path.Combine(windowsFonts, "segoeuib.ttf"));

                case "SegoeUI#I":
                    return File.ReadAllBytes(
                        Path.Combine(windowsFonts, "segoeuii.ttf"));

                case "SegoeUI#BI":
                    return File.ReadAllBytes(
                        Path.Combine(windowsFonts, "segoeuiz.ttf"));

                default:
                    throw new InvalidOperationException(
                        "Unknown font face: " + faceName);
            }
        }
    }
}