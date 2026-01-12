using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000051 RID: 81
	public class ImmediateStylePainter
	{
		// Token: 0x06000253 RID: 595 RVA: 0x0000AC21 File Offset: 0x00008E21
		public static void DrawRect(Rect screenRect, Color color, Vector4 borderWidths, Vector4 borderRadiuses)
		{
			ImmediateStylePainter.DrawRect_Injected(ref screenRect, ref color, ref borderWidths, ref borderRadiuses);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000AC30 File Offset: 0x00008E30
		public static void DrawTexture(Rect screenRect, Texture texture, Rect sourceRect, Color color, Vector4 borderWidths, Vector4 borderRadiuses, int leftBorder, int topBorder, int rightBorder, int bottomBorder, bool usePremultiplyAlpha)
		{
			ImmediateStylePainter.DrawTexture_Injected(ref screenRect, texture, ref sourceRect, ref color, ref borderWidths, ref borderRadiuses, leftBorder, topBorder, rightBorder, bottomBorder, usePremultiplyAlpha);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000AC58 File Offset: 0x00008E58
		public static void DrawText(Rect screenRect, string text, Font font, int fontSize, FontStyle fontStyle, Color fontColor, TextAnchor anchor, bool wordWrap, float wordWrapWidth, bool richText, TextClipping textClipping)
		{
			ImmediateStylePainter.DrawText_Injected(ref screenRect, text, font, fontSize, fontStyle, ref fontColor, anchor, wordWrap, wordWrapWidth, richText, textClipping);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000AC7D File Offset: 0x00008E7D
		public static void DrawRect_Injected(ref Rect screenRect, ref Color color, ref Vector4 borderWidths, ref Vector4 borderRadiuses)
		{
			ImmediateStylePainter.DrawRect_InjectedDelegateField(ref screenRect, ref color, ref borderWidths, ref borderRadiuses);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000ACC8 File Offset: 0x00008EC8
		public static void DrawTexture_Injected(ref Rect screenRect, Texture texture, ref Rect sourceRect, ref Color color, ref Vector4 borderWidths, ref Vector4 borderRadiuses, int leftBorder, int topBorder, int rightBorder, int bottomBorder, bool usePremultiplyAlpha)
		{
			ImmediateStylePainter.DrawTexture_InjectedDelegateField(ref screenRect, IL2CPP.Il2CppObjectBaseToPtr(texture), ref sourceRect, ref color, ref borderWidths, ref borderRadiuses, leftBorder, topBorder, rightBorder, bottomBorder, usePremultiplyAlpha);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000AD10 File Offset: 0x00008F10
		public static void DrawText_Injected(ref Rect screenRect, string text, Font font, int fontSize, FontStyle fontStyle, ref Color fontColor, TextAnchor anchor, bool wordWrap, float wordWrapWidth, bool richText, TextClipping textClipping)
		{
			ImmediateStylePainter.DrawText_InjectedDelegateField(ref screenRect, IL2CPP.ManagedStringToIl2Cpp(text), IL2CPP.Il2CppObjectBaseToPtr(font), fontSize, fontStyle, ref fontColor, anchor, wordWrap, wordWrapWidth, richText, textClipping);
		}

		// Token: 0x040001AD RID: 429
		private static readonly ImmediateStylePainter.DrawRect_InjectedDelegate DrawRect_InjectedDelegateField = IL2CPP.ResolveICall<ImmediateStylePainter.DrawRect_InjectedDelegate>("UnityEngine.UIElements.ImmediateStylePainter::DrawRect_Injected");

		// Token: 0x040001AE RID: 430
		private static readonly ImmediateStylePainter.DrawTexture_InjectedDelegate DrawTexture_InjectedDelegateField = IL2CPP.ResolveICall<ImmediateStylePainter.DrawTexture_InjectedDelegate>("UnityEngine.UIElements.ImmediateStylePainter::DrawTexture_Injected");

		// Token: 0x040001AF RID: 431
		private static readonly ImmediateStylePainter.DrawText_InjectedDelegate DrawText_InjectedDelegateField = IL2CPP.ResolveICall<ImmediateStylePainter.DrawText_InjectedDelegate>("UnityEngine.UIElements.ImmediateStylePainter::DrawText_Injected");

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x0600025B RID: 603
		private delegate void DrawRect_InjectedDelegate(IntPtr screenRect, IntPtr color, IntPtr borderWidths, IntPtr borderRadiuses);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x0600025D RID: 605
		private delegate void DrawTexture_InjectedDelegate(IntPtr screenRect, IntPtr texture, IntPtr sourceRect, IntPtr color, IntPtr borderWidths, IntPtr borderRadiuses, int leftBorder, int topBorder, int rightBorder, int bottomBorder, bool usePremultiplyAlpha);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x0600025F RID: 607
		private delegate void DrawText_InjectedDelegate(IntPtr screenRect, IntPtr text, IntPtr font, int fontSize, FontStyle fontStyle, IntPtr fontColor, TextAnchor anchor, bool wordWrap, float wordWrapWidth, bool richText, TextClipping textClipping);
	}
}
