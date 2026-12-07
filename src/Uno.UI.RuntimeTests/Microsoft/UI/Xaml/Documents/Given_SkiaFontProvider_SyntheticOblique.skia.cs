#nullable enable

using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
#if __SKIA__
using Uno.UI.Composition.Drawing;
using Windows.UI.Text;
#endif

namespace Uno.UI.RuntimeTests.Tests.Windows_UI_Xaml_Documents;

[TestClass]
[RunsOnUIThread]
public class Given_SkiaFontProvider_SyntheticOblique
{
#if __SKIA__
	// Roboto-Regular is a static, upright face with no ital/slnt axis: an italic request cannot pick a real italic from it.
	[TestMethod]
	[PlatformCondition(ConditionMode.Include, RuntimeTestPlatforms.Skia)]
	public async Task When_Italic_Is_Requested_Of_An_Upright_Face_Then_It_Is_Slanted()
	{
		var data = await LoadFontData();

		var italic = Create(data, FontStyle.Italic);
		var oblique = Create(data, FontStyle.Oblique);

		Assert.AreEqual(SkiaFontProvider.SyntheticObliqueSkewX, italic.NativeFont.SkewX);
		Assert.AreEqual(SkiaFontProvider.SyntheticObliqueSkewX, oblique.NativeFont.SkewX);
	}

	[TestMethod]
	[PlatformCondition(ConditionMode.Include, RuntimeTestPlatforms.Skia)]
	public async Task When_Normal_Is_Requested_Then_The_Face_Is_Not_Slanted()
	{
		var data = await LoadFontData();

		Assert.AreEqual(0f, Create(data, FontStyle.Normal).NativeFont.SkewX);
	}

	[TestMethod]
	[PlatformCondition(ConditionMode.Include, RuntimeTestPlatforms.Skia)]
	public async Task When_Italic_Is_Synthesized_Then_Shaping_Is_Unchanged()
	{
		// Like DirectWrite's oblique simulation, the slant changes no advance: line breaking and caret positions stay put.
		var data = await LoadFontData();
		var upright = Create(data, FontStyle.Normal).Shape("Slanted text", TextDirection.LeftToRight);
		var slanted = Create(data, FontStyle.Italic).Shape("Slanted text", TextDirection.LeftToRight);

		Assert.AreEqual(upright.Count, slanted.Count);
		for (var i = 0; i < upright.Count; i++)
		{
			Assert.AreEqual(upright.Advances[i], slanted.Advances[i], 0.001f);
		}
	}

	private static SkiaFont Create(byte[] data, FontStyle style)
	{
		// Built with the Skia provider directly: the registered one is not Skia's when the app runs another drawing backend.
		var font = new SkiaFontProvider().CreateFont(data, null, new FontWeight(400), FontStretch.Normal, style, 16f);
		Assert.IsInstanceOfType<SkiaFont>(font);
		return (SkiaFont)font!;
	}

	private static async Task<byte[]> LoadFontData()
	{
		var file = await Windows.Storage.StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///Uno.UI.RuntimeTests/Assets/Fonts/Roboto-Regular.ttf"));
		using var stream = await file.OpenStreamForReadAsync();
		using MemoryStream buffer = new();
		await stream.CopyToAsync(buffer);
		return buffer.ToArray();
	}
#endif
}
