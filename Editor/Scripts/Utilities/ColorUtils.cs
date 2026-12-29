using UnityEngine;
using UnityEditor;
using System.Reflection;
using UnityEngine.UIElements;

namespace EditorAttributes.Editor.Utility
{
    /// <summary>
    /// An utility class containing usefull functions related to editor coloring.
    /// </summary>
    public static class ColorUtils
    {
        /// <summary>
        /// Applies a color to a visual element via the color attribute.
        /// </summary>
        /// <param name="visualElement">The visual element to color</param>
        /// <param name="color">The color attribute</param>
        /// <param name="errorBox">The error box to display any errors to</param>
        public static void ApplyColor(VisualElement visualElement, IColorAttribute color, HelpBox errorBox)
        {
            if (color.Color == GUIColor.Default && !color.UseRGB && string.IsNullOrEmpty(color.HexColor))
                return;

            Color attributeColor = GetColorFromAttribute(color, errorBox);
            ApplyColor(visualElement, attributeColor);
        }

        /// <summary>
        /// Applies a color to a visual element.
        /// </summary>
        /// <param name="visualElement">The visual element to color</param>
        /// <param name="color">The color to apply</param>
        public static void ApplyColor(VisualElement visualElement, Color color)
        {
            Material tintMaterial = new(Shader.Find("EditorAttributes/S_ColorTint"));

            tintMaterial.SetColor("_ColorTint", color);

            visualElement.style.unityMaterial = tintMaterial;
        }

        internal static Color? GetPropertyColor(SerializedProperty property) => GetPropertyColor(property, EditorExtension.GlobalColor.a);

        internal static Color? GetPropertyColor(SerializedProperty property, float customAlpha)
        {
            Color? propertyColor = GetColorFromProperty(property);

            if (propertyColor.HasValue)
            {
                return new Color(propertyColor.Value.r, propertyColor.Value.g, propertyColor.Value.b, customAlpha);
            }
            else if (EditorExtension.GlobalColor != EditorExtension.DEFAULT_GLOBAL_COLOR)
            {
                return new Color(EditorExtension.GlobalColor.r, EditorExtension.GlobalColor.g, EditorExtension.GlobalColor.b, customAlpha);
            }

            return null;
        }

        /// <summary>
        /// Gets the color from a serialzied property with a color attribute.
        /// </summary>
        /// <param name="property">The property to get the color from</param>
        /// <returns>The color from the attribute, null if the attribute is not found</returns>
        public static Color? GetColorFromProperty(SerializedProperty property)
        {
            FieldInfo field = ReflectionUtils.FindField(property.name, property);

            IColorAttribute colorAttribute = field?.GetCustomAttribute<GUIColorAttribute>();

            colorAttribute ??= field?.GetCustomAttribute<ColorFieldAttribute>();

            return colorAttribute != null ? GetColorFromAttribute(colorAttribute, new HelpBox()) : null;
        }

        /// <summary>
        /// Gets the color value from a color attribute.
        /// </summary>
        /// <param name="attribute">The color attribute</param>
        /// <param name="errorBox">The error box to display any errors to</param>
        /// <returns>The color from the attribute</returns>
        public static Color GetColorFromAttribute(IColorAttribute attribute, HelpBox errorBox) => GetColorFromAttribute(attribute, 1f, errorBox);

        /// <summary>
        /// Gets the color value from a color attribute with custom alpha.
        /// </summary>
        /// <param name="attribute">The color attribute</param>
        /// <param name="alpha">Custom transparency value</param>
        /// <param name="errorBox">The error box to display any errors to</param>
        /// <returns>The color from the attribute</returns>
        public static Color GetColorFromAttribute(IColorAttribute attribute, float alpha, HelpBox errorBox)
        {
            if (ColorUtility.TryParseHtmlString(attribute.HexColor, out Color color))
            {
                color.a = alpha;
                return color;
            }
            else if (!string.IsNullOrEmpty(attribute.HexColor))
            {
                errorBox.text = $"The provided value <b>{attribute.HexColor}</b> is not a valid Hex color";
            }

            return ColorAttributeToColor(attribute, alpha);
        }

        /// <summary>
        /// Converts the color attribute values from the color attribute to a color.
        /// </summary>
        /// <param name="colorAttribute">The color attribute</param>
        /// <returns>The color value</returns>
        public static Color ColorAttributeToColor(IColorAttribute colorAttribute) => ColorAttributeToColor(colorAttribute, 1f);

        /// <summary>
        /// Converts the color attribute values from the color attribute to a color.
        /// </summary>
        /// <param name="colorAttribute">The color attribute</param>
        /// <param name="alpha">Custom transparency value</param>
        /// <returns>The color value</returns>
        public static Color ColorAttributeToColor(IColorAttribute colorAttribute, float alpha)
        {
            if (colorAttribute.UseRGB)
                return new(colorAttribute.R / 255f, colorAttribute.G / 255f, colorAttribute.B / 255f, alpha);

            return GUIColorToColor(colorAttribute.Color, alpha);
        }

        /// <summary>
        /// Converts the GUIColor value to a color.
        /// </summary>
        /// <param name="color">The GUIColor</param>
        /// <returns>The color value</returns>
        public static Color GUIColorToColor(GUIColor color) => GUIColorToColor(color, 1f);

        /// <summary>
        /// Converts the GUIColor value to a color.
        /// </summary>
        /// <param name="color">The GUIColor</param>
        /// <param name="alpha">Custom transparency value</param>
        /// <returns>The color value</returns>
        public static Color GUIColorToColor(GUIColor color, float alpha) => color switch
        {
            GUIColor.AliceBlue => new(Color.aliceBlue.r, Color.aliceBlue.g, Color.aliceBlue.b, alpha),
            GUIColor.AntiqueWhite => new(Color.antiqueWhite.r, Color.antiqueWhite.g, Color.antiqueWhite.b, alpha),
            GUIColor.Aquamarine => new(Color.aquamarine.r, Color.aquamarine.g, Color.aquamarine.b, alpha),
            GUIColor.Azure => new(Color.azure.r, Color.azure.g, Color.azure.b, alpha),
            GUIColor.Beige => new(Color.beige.r, Color.beige.g, Color.beige.b, alpha),
            GUIColor.Bisque => new(Color.bisque.r, Color.bisque.g, Color.bisque.b, alpha),
            GUIColor.Black => new(Color.black.r, Color.black.g, Color.black.b, alpha),
            GUIColor.BlanchedAlmond => new(Color.blanchedAlmond.r, Color.blanchedAlmond.g, Color.blanchedAlmond.b, alpha),
            GUIColor.Blue => new(Color.blue.r, Color.blue.g, Color.blue.b, alpha),
            GUIColor.BlueViolet => new(Color.blueViolet.r, Color.blueViolet.g, Color.blueViolet.b, alpha),
            GUIColor.Brown => new(Color.brown.r, Color.brown.g, Color.brown.b, alpha),
            GUIColor.Burlywood => new(Color.burlywood.r, Color.burlywood.g, Color.burlywood.b, alpha),
            GUIColor.CadetBlue => new(Color.cadetBlue.r, Color.cadetBlue.g, Color.cadetBlue.b, alpha),
            GUIColor.Chartreuse => new(Color.chartreuse.r, Color.chartreuse.g, Color.chartreuse.b, alpha),
            GUIColor.Chocolate => new(Color.chocolate.r, Color.chocolate.g, Color.chocolate.b, alpha),
            GUIColor.Clear => new(Color.clear.r, Color.clear.g, Color.clear.b, alpha),
            GUIColor.Coral => new(Color.coral.r, Color.coral.g, Color.coral.b, alpha),
            GUIColor.CornflowerBlue => new(Color.cornflowerBlue.r, Color.cornflowerBlue.g, Color.cornflowerBlue.b, alpha),
            GUIColor.Cornsilk => new(Color.cornsilk.r, Color.cornsilk.g, Color.cornsilk.b, alpha),
            GUIColor.Crimson => new(Color.crimson.r, Color.crimson.g, Color.crimson.b, alpha),
            GUIColor.Cyan => new(Color.cyan.r, Color.cyan.g, Color.cyan.b, alpha),

            GUIColor.DarkBlue => new(Color.darkBlue.r, Color.darkBlue.g, Color.darkBlue.b, alpha),
            GUIColor.DarkCyan => new(Color.darkCyan.r, Color.darkCyan.g, Color.darkCyan.b, alpha),
            GUIColor.DarkGoldenRod => new(Color.darkGoldenRod.r, Color.darkGoldenRod.g, Color.darkGoldenRod.b, alpha),
            GUIColor.DarkGray => new(Color.darkGray.r, Color.darkGray.g, Color.darkGray.b, alpha),
            GUIColor.DarkGreen => new(Color.darkGreen.r, Color.darkGreen.g, Color.darkGreen.b, alpha),
            GUIColor.DarkKhaki => new(Color.darkKhaki.r, Color.darkKhaki.g, Color.darkKhaki.b, alpha),
            GUIColor.DarkMagenta => new(Color.darkMagenta.r, Color.darkMagenta.g, Color.darkMagenta.b, alpha),
            GUIColor.DarkOliveGreen => new(Color.darkOliveGreen.r, Color.darkOliveGreen.g, Color.darkOliveGreen.b, alpha),
            GUIColor.DarkOrange => new(Color.darkOrange.r, Color.darkOrange.g, Color.darkOrange.b, alpha),
            GUIColor.DarkOrchid => new(Color.darkOrchid.r, Color.darkOrchid.g, Color.darkOrchid.b, alpha),
            GUIColor.DarkRed => new(Color.darkRed.r, Color.darkRed.g, Color.darkRed.b, alpha),
            GUIColor.DarkSalmon => new(Color.darkSalmon.r, Color.darkSalmon.g, Color.darkSalmon.b, alpha),
            GUIColor.DarkSeaGreen => new(Color.darkSeaGreen.r, Color.darkSeaGreen.g, Color.darkSeaGreen.b, alpha),
            GUIColor.DarkSlateBlue => new(Color.darkSlateBlue.r, Color.darkSlateBlue.g, Color.darkSlateBlue.b, alpha),
            GUIColor.DarkSlateGray => new(Color.darkSlateGray.r, Color.darkSlateGray.g, Color.darkSlateGray.b, alpha),
            GUIColor.DarkTurquoise => new(Color.darkTurquoise.r, Color.darkTurquoise.g, Color.darkTurquoise.b, alpha),
            GUIColor.DarkViolet => new(Color.darkViolet.r, Color.darkViolet.g, Color.darkViolet.b, alpha),
            GUIColor.DeepPink => new(Color.deepPink.r, Color.deepPink.g, Color.deepPink.b, alpha),
            GUIColor.DeepSkyBlue => new(Color.deepSkyBlue.r, Color.deepSkyBlue.g, Color.deepSkyBlue.b, alpha),
            GUIColor.DimGray => new(Color.dimGray.r, Color.dimGray.g, Color.dimGray.b, alpha),
            GUIColor.DodgerBlue => new(Color.dodgerBlue.r, Color.dodgerBlue.g, Color.dodgerBlue.b, alpha),

            GUIColor.Firebrick => new(Color.firebrick.r, Color.firebrick.g, Color.firebrick.b, alpha),
            GUIColor.FloralWhite => new(Color.floralWhite.r, Color.floralWhite.g, Color.floralWhite.b, alpha),
            GUIColor.ForestGreen => new(Color.forestGreen.r, Color.forestGreen.g, Color.forestGreen.b, alpha),
            GUIColor.Gainsboro => new(Color.gainsboro.r, Color.gainsboro.g, Color.gainsboro.b, alpha),
            GUIColor.GhostWhite => new(Color.ghostWhite.r, Color.ghostWhite.g, Color.ghostWhite.b, alpha),
            GUIColor.Gold => new(Color.gold.r, Color.gold.g, Color.gold.b, alpha),
            GUIColor.GoldenRod => new(Color.goldenRod.r, Color.goldenRod.g, Color.goldenRod.b, alpha),

            GUIColor.Gray => new(Color.gray.r, Color.gray.g, Color.gray.b, alpha),
            GUIColor.Gray1 => new(Color.gray1.r, Color.gray1.g, Color.gray1.b, alpha),
            GUIColor.Gray2 => new(Color.gray2.r, Color.gray2.g, Color.gray2.b, alpha),
            GUIColor.Gray3 => new(Color.gray3.r, Color.gray3.g, Color.gray3.b, alpha),
            GUIColor.Gray4 => new(Color.gray4.r, Color.gray4.g, Color.gray4.b, alpha),
            GUIColor.Gray5 => new(Color.gray5.r, Color.gray5.g, Color.gray5.b, alpha),
            GUIColor.Gray6 => new(Color.gray6.r, Color.gray6.g, Color.gray6.b, alpha),
            GUIColor.Gray7 => new(Color.gray7.r, Color.gray7.g, Color.gray7.b, alpha),
            GUIColor.Gray8 => new(Color.gray8.r, Color.gray8.g, Color.gray8.b, alpha),
            GUIColor.Gray9 => new(Color.gray9.r, Color.gray9.g, Color.gray9.b, alpha),
            GUIColor.Grey => new(Color.grey.r, Color.grey.g, Color.grey.b, alpha),
            GUIColor.Green => new(Color.green.r, Color.green.g, Color.green.b, alpha),
            GUIColor.GreenYellow => new(Color.greenYellow.r, Color.greenYellow.g, Color.greenYellow.b, alpha),

            GUIColor.Honeydew => new(Color.honeydew.r, Color.honeydew.g, Color.honeydew.b, alpha),
            GUIColor.HotPink => new(Color.hotPink.r, Color.hotPink.g, Color.hotPink.b, alpha),

            GUIColor.IndianRed => new(Color.indianRed.r, Color.indianRed.g, Color.indianRed.b, alpha),
            GUIColor.Indigo => new(Color.indigo.r, Color.indigo.g, Color.indigo.b, alpha),
            GUIColor.Ivory => new(Color.ivory.r, Color.ivory.g, Color.ivory.b, alpha),

            GUIColor.Khaki => new(Color.khaki.r, Color.khaki.g, Color.khaki.b, alpha),

            GUIColor.Lavender => new(Color.lavender.r, Color.lavender.g, Color.lavender.b, alpha),
            GUIColor.LavenderBlush => new(Color.lavenderBlush.r, Color.lavenderBlush.g, Color.lavenderBlush.b, alpha),
            GUIColor.LawnGreen => new(Color.lawnGreen.r, Color.lawnGreen.g, Color.lawnGreen.b, alpha),
            GUIColor.LemonChiffon => new(Color.lemonChiffon.r, Color.lemonChiffon.g, Color.lemonChiffon.b, alpha),
            GUIColor.LightBlue => new(Color.lightBlue.r, Color.lightBlue.g, Color.lightBlue.b, alpha),
            GUIColor.LightCoral => new(Color.lightCoral.r, Color.lightCoral.g, Color.lightCoral.b, alpha),
            GUIColor.LightCyan => new(Color.lightCyan.r, Color.lightCyan.g, Color.lightCyan.b, alpha),
            GUIColor.LightGoldenRod => new(Color.lightGoldenRod.r, Color.lightGoldenRod.g, Color.lightGoldenRod.b, alpha),
            GUIColor.LightGoldenRodYellow => new(Color.lightGoldenRodYellow.r, Color.lightGoldenRodYellow.g, Color.lightGoldenRodYellow.b, alpha),
            GUIColor.LightGray => new(Color.lightGray.r, Color.lightGray.g, Color.lightGray.b, alpha),
            GUIColor.LightGreen => new(Color.lightGreen.r, Color.lightGreen.g, Color.lightGreen.b, alpha),
            GUIColor.LightPink => new(Color.lightPink.r, Color.lightPink.g, Color.lightPink.b, alpha),
            GUIColor.LightSalmon => new(Color.lightSalmon.r, Color.lightSalmon.g, Color.lightSalmon.b, alpha),
            GUIColor.LightSeaGreen => new(Color.lightSeaGreen.r, Color.lightSeaGreen.g, Color.lightSeaGreen.b, alpha),
            GUIColor.LightSkyBlue => new(Color.lightSkyBlue.r, Color.lightSkyBlue.g, Color.lightSkyBlue.b, alpha),
            GUIColor.LightSlateBlue => new(Color.lightSlateBlue.r, Color.lightSlateBlue.g, Color.lightSlateBlue.b, alpha),
            GUIColor.LightSlateGray => new(Color.lightSlateGray.r, Color.lightSlateGray.g, Color.lightSlateGray.b, alpha),
            GUIColor.LightSteelBlue => new(Color.lightSteelBlue.r, Color.lightSteelBlue.g, Color.lightSteelBlue.b, alpha),
            GUIColor.LightYellow => new(Color.lightYellow.r, Color.lightYellow.g, Color.lightYellow.b, alpha),
            GUIColor.Lime => new(Color.limeGreen.r, Color.limeGreen.g, Color.limeGreen.b, alpha),
            GUIColor.LimeGreen => new(Color.limeGreen.r, Color.limeGreen.g, Color.limeGreen.b, alpha),
            GUIColor.Linen => new(Color.linen.r, Color.linen.g, Color.linen.b, alpha),

            GUIColor.Magenta => new(Color.magenta.r, Color.magenta.g, Color.magenta.b, alpha),
            GUIColor.Maroon => new(Color.maroon.r, Color.maroon.g, Color.maroon.b, alpha),
            GUIColor.MediumAquamarine => new(Color.mediumAquamarine.r, Color.mediumAquamarine.g, Color.mediumAquamarine.b, alpha),
            GUIColor.MediumBlue => new(Color.mediumBlue.r, Color.mediumBlue.g, Color.mediumBlue.b, alpha),
            GUIColor.MediumOrchid => new(Color.mediumOrchid.r, Color.mediumOrchid.g, Color.mediumOrchid.b, alpha),
            GUIColor.MediumPurple => new(Color.mediumPurple.r, Color.mediumPurple.g, Color.mediumPurple.b, alpha),
            GUIColor.MediumSeaGreen => new(Color.mediumSeaGreen.r, Color.mediumSeaGreen.g, Color.mediumSeaGreen.b, alpha),
            GUIColor.MediumSlateBlue => new(Color.mediumSlateBlue.r, Color.mediumSlateBlue.g, Color.mediumSlateBlue.b, alpha),
            GUIColor.MediumSpringGreen => new(Color.mediumSpringGreen.r, Color.mediumSpringGreen.g, Color.mediumSpringGreen.b, alpha),
            GUIColor.MediumTurquoise => new(Color.mediumTurquoise.r, Color.mediumTurquoise.g, Color.mediumTurquoise.b, alpha),
            GUIColor.MediumVioletRed => new(Color.mediumVioletRed.r, Color.mediumVioletRed.g, Color.mediumVioletRed.b, alpha),
            GUIColor.MidnightBlue => new(Color.midnightBlue.r, Color.midnightBlue.g, Color.midnightBlue.b, alpha),
            GUIColor.MintCream => new(Color.mintCream.r, Color.mintCream.g, Color.mintCream.b, alpha),
            GUIColor.MistyRose => new(Color.mistyRose.r, Color.mistyRose.g, Color.mistyRose.b, alpha),
            GUIColor.Moccasin => new(Color.moccasin.r, Color.moccasin.g, Color.moccasin.b, alpha),

            GUIColor.NavajoWhite => new(Color.navajoWhite.r, Color.navajoWhite.g, Color.navajoWhite.b, alpha),
            GUIColor.NavyBlue => new(Color.navyBlue.r, Color.navyBlue.g, Color.navyBlue.b, alpha),

            GUIColor.OldLace => new(Color.oldLace.r, Color.oldLace.g, Color.oldLace.b, alpha),
            GUIColor.Olive => new(Color.olive.r, Color.olive.g, Color.olive.b, alpha),
            GUIColor.OliveDrab => new(Color.oliveDrab.r, Color.oliveDrab.g, Color.oliveDrab.b, alpha),
            GUIColor.Orange => new(Color.orange.r, Color.orange.g, Color.orange.b, alpha),
            GUIColor.OrangeRed => new(Color.orangeRed.r, Color.orangeRed.g, Color.orangeRed.b, alpha),
            GUIColor.Orchid => new(Color.orchid.r, Color.orchid.g, Color.orchid.b, alpha),

            GUIColor.PaleGoldenRod => new(Color.paleGoldenRod.r, Color.paleGoldenRod.g, Color.paleGoldenRod.b, alpha),
            GUIColor.PaleGreen => new(Color.paleGreen.r, Color.paleGreen.g, Color.paleGreen.b, alpha),
            GUIColor.PaleTurquoise => new(Color.paleTurquoise.r, Color.paleTurquoise.g, Color.paleTurquoise.b, alpha),
            GUIColor.PaleVioletRed => new(Color.paleVioletRed.r, Color.paleVioletRed.g, Color.paleVioletRed.b, alpha),
            GUIColor.PapayaWhip => new(Color.papayaWhip.r, Color.papayaWhip.g, Color.papayaWhip.b, alpha),
            GUIColor.PeachPuff => new(Color.peachPuff.r, Color.peachPuff.g, Color.peachPuff.b, alpha),
            GUIColor.Peru => new(Color.peru.r, Color.peru.g, Color.peru.b, alpha),
            GUIColor.Pink => new(Color.pink.r, Color.pink.g, Color.pink.b, alpha),
            GUIColor.Plum => new(Color.plum.r, Color.plum.g, Color.plum.b, alpha),
            GUIColor.PowderBlue => new(Color.powderBlue.r, Color.powderBlue.g, Color.powderBlue.b, alpha),
            GUIColor.Purple => new(Color.purple.r, Color.purple.g, Color.purple.b, alpha),

            GUIColor.RebeccaPurple => new(Color.rebeccaPurple.r, Color.rebeccaPurple.g, Color.rebeccaPurple.b, alpha),
            GUIColor.Red => new(Color.red.r, Color.red.g, Color.red.b, alpha),
            GUIColor.RosyBrown => new(Color.rosyBrown.r, Color.rosyBrown.g, Color.rosyBrown.b, alpha),
            GUIColor.RoyalBlue => new(Color.royalBlue.r, Color.royalBlue.g, Color.royalBlue.b, alpha),

            GUIColor.SaddleBrown => new(Color.saddleBrown.r, Color.saddleBrown.g, Color.saddleBrown.b, alpha),
            GUIColor.Salmon => new(Color.salmon.r, Color.salmon.g, Color.salmon.b, alpha),
            GUIColor.SandyBrown => new(Color.sandyBrown.r, Color.sandyBrown.g, Color.sandyBrown.b, alpha),
            GUIColor.SeaGreen => new(Color.seaGreen.r, Color.seaGreen.g, Color.seaGreen.b, alpha),
            GUIColor.Seashell => new(Color.seashell.r, Color.seashell.g, Color.seashell.b, alpha),
            GUIColor.Sienna => new(Color.sienna.r, Color.sienna.g, Color.sienna.b, alpha),
            GUIColor.Silver => new(Color.silver.r, Color.silver.g, Color.silver.b, alpha),
            GUIColor.SkyBlue => new(Color.skyBlue.r, Color.skyBlue.g, Color.skyBlue.b, alpha),
            GUIColor.SlateBlue => new(Color.slateBlue.r, Color.slateBlue.g, Color.slateBlue.b, alpha),
            GUIColor.SlateGray => new(Color.slateGray.r, Color.slateGray.g, Color.slateGray.b, alpha),
            GUIColor.Snow => new(Color.snow.r, Color.snow.g, Color.snow.b, alpha),
            GUIColor.SoftBlue => new(Color.softBlue.r, Color.softBlue.g, Color.softBlue.b, alpha),
            GUIColor.SoftGreen => new(Color.softGreen.r, Color.softGreen.g, Color.softGreen.b, alpha),
            GUIColor.SoftRed => new(Color.softRed.r, Color.softRed.g, Color.softRed.b, alpha),
            GUIColor.SoftYellow => new(Color.softYellow.r, Color.softYellow.g, Color.softYellow.b, alpha),
            GUIColor.SpringGreen => new(Color.springGreen.r, Color.springGreen.g, Color.springGreen.b, alpha),
            GUIColor.SteelBlue => new(Color.steelBlue.r, Color.steelBlue.g, Color.steelBlue.b, alpha),

            GUIColor.Tan => new(Color.tan.r, Color.tan.g, Color.tan.b, alpha),
            GUIColor.Teal => new(Color.teal.r, Color.teal.g, Color.teal.b, alpha),
            GUIColor.Thistle => new(Color.thistle.r, Color.thistle.g, Color.thistle.b, alpha),
            GUIColor.Tomato => new(Color.tomato.r, Color.tomato.g, Color.tomato.b, alpha),
            GUIColor.Turquoise => new(Color.turquoise.r, Color.turquoise.g, Color.turquoise.b, alpha),

            GUIColor.Violet => new(Color.violet.r, Color.violet.g, Color.violet.b, alpha),
            GUIColor.VioletRed => new(Color.violetRed.r, Color.violetRed.g, Color.violetRed.b, alpha),

            GUIColor.Wheat => new(Color.wheat.r, Color.wheat.g, Color.wheat.b, alpha),
            GUIColor.White => new(Color.white.r, Color.white.g, Color.white.b, alpha),
            GUIColor.WhiteSmoke => new(Color.whiteSmoke.r, Color.whiteSmoke.g, Color.whiteSmoke.b, alpha),

            GUIColor.Yellow => new(Color.yellow.r, Color.yellow.g, Color.yellow.b, alpha),
            GUIColor.YellowGreen => new(Color.yellowGreen.r, Color.yellowGreen.g, Color.yellowGreen.b, alpha),
            GUIColor.YellowNice => new(Color.yellowNice.r, Color.yellowNice.g, Color.yellowNice.b, alpha),

            _ => new(EditorExtension.DEFAULT_GLOBAL_COLOR.r, EditorExtension.DEFAULT_GLOBAL_COLOR.g, EditorExtension.DEFAULT_GLOBAL_COLOR.b, alpha)
        };
    }
}
