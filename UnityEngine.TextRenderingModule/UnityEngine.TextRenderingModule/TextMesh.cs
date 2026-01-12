using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000022 RID: 34
	public sealed class TextMesh : Component
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00004E40 File Offset: 0x00003040
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00004FE1 File Offset: 0x000031E1
		public string text
		{
			get
			{
				IntPtr intPtr = TextMesh.get_textDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				TextMesh.set_textDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00004FFC File Offset: 0x000031FC
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00005031 File Offset: 0x00003231
		public Font font
		{
			get
			{
				IntPtr intPtr = TextMesh.get_fontDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Font>(intPtr2) : null;
			}
			set
			{
				TextMesh.set_fontDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000CE RID: 206 RVA: 0x0000504C File Offset: 0x0000324C
		// (set) Token: 0x060000CF RID: 207 RVA: 0x0000505E File Offset: 0x0000325E
		public int fontSize
		{
			get
			{
				return TextMesh.get_fontSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TextMesh.set_fontSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005074 File Offset: 0x00003274
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00005086 File Offset: 0x00003286
		public FontStyle fontStyle
		{
			get
			{
				return TextMesh.get_fontStyleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TextMesh.set_fontStyleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x0000509C File Offset: 0x0000329C
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x000050AE File Offset: 0x000032AE
		public float offsetZ
		{
			get
			{
				return TextMesh.get_offsetZDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TextMesh.set_offsetZDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000050C4 File Offset: 0x000032C4
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x000050D6 File Offset: 0x000032D6
		public TextAlignment alignment
		{
			get
			{
				return TextMesh.get_alignmentDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TextMesh.set_alignmentDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000050EC File Offset: 0x000032EC
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x000050FE File Offset: 0x000032FE
		public TextAnchor anchor
		{
			get
			{
				return TextMesh.get_anchorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TextMesh.set_anchorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00005114 File Offset: 0x00003314
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00005126 File Offset: 0x00003326
		public float characterSize
		{
			get
			{
				return TextMesh.get_characterSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TextMesh.set_characterSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000DA RID: 218 RVA: 0x0000513C File Offset: 0x0000333C
		// (set) Token: 0x060000DB RID: 219 RVA: 0x0000514E File Offset: 0x0000334E
		public float lineSpacing
		{
			get
			{
				return TextMesh.get_lineSpacingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TextMesh.set_lineSpacingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00005164 File Offset: 0x00003364
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00005176 File Offset: 0x00003376
		public float tabSize
		{
			get
			{
				return TextMesh.get_tabSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TextMesh.set_tabSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000DE RID: 222 RVA: 0x0000518C File Offset: 0x0000338C
		// (set) Token: 0x060000DF RID: 223 RVA: 0x0000519E File Offset: 0x0000339E
		public bool richText
		{
			get
			{
				return TextMesh.get_richTextDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TextMesh.set_richTextDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000051B4 File Offset: 0x000033B4
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x000051CA File Offset: 0x000033CA
		public Color color
		{
			get
			{
				Color color;
				this.get_color_Injected(out color);
				return color;
			}
			set
			{
				this.set_color_Injected(ref value);
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000051D4 File Offset: 0x000033D4
		public void get_color_Injected(out Color ret)
		{
			TextMesh.get_color_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000051EA File Offset: 0x000033EA
		public void set_color_Injected(ref Color value)
		{
			TextMesh.set_color_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0400009E RID: 158
		private static readonly TextMesh.get_textDelegate get_textDelegateField = IL2CPP.ResolveICall<TextMesh.get_textDelegate>("UnityEngine.TextMesh::get_text");

		// Token: 0x0400009F RID: 159
		private static readonly TextMesh.set_textDelegate set_textDelegateField = IL2CPP.ResolveICall<TextMesh.set_textDelegate>("UnityEngine.TextMesh::set_text");

		// Token: 0x040000A0 RID: 160
		private static readonly TextMesh.get_fontDelegate get_fontDelegateField = IL2CPP.ResolveICall<TextMesh.get_fontDelegate>("UnityEngine.TextMesh::get_font");

		// Token: 0x040000A1 RID: 161
		private static readonly TextMesh.set_fontDelegate set_fontDelegateField = IL2CPP.ResolveICall<TextMesh.set_fontDelegate>("UnityEngine.TextMesh::set_font");

		// Token: 0x040000A2 RID: 162
		private static readonly TextMesh.get_fontSizeDelegate get_fontSizeDelegateField = IL2CPP.ResolveICall<TextMesh.get_fontSizeDelegate>("UnityEngine.TextMesh::get_fontSize");

		// Token: 0x040000A3 RID: 163
		private static readonly TextMesh.set_fontSizeDelegate set_fontSizeDelegateField = IL2CPP.ResolveICall<TextMesh.set_fontSizeDelegate>("UnityEngine.TextMesh::set_fontSize");

		// Token: 0x040000A4 RID: 164
		private static readonly TextMesh.get_fontStyleDelegate get_fontStyleDelegateField = IL2CPP.ResolveICall<TextMesh.get_fontStyleDelegate>("UnityEngine.TextMesh::get_fontStyle");

		// Token: 0x040000A5 RID: 165
		private static readonly TextMesh.set_fontStyleDelegate set_fontStyleDelegateField = IL2CPP.ResolveICall<TextMesh.set_fontStyleDelegate>("UnityEngine.TextMesh::set_fontStyle");

		// Token: 0x040000A6 RID: 166
		private static readonly TextMesh.get_offsetZDelegate get_offsetZDelegateField = IL2CPP.ResolveICall<TextMesh.get_offsetZDelegate>("UnityEngine.TextMesh::get_offsetZ");

		// Token: 0x040000A7 RID: 167
		private static readonly TextMesh.set_offsetZDelegate set_offsetZDelegateField = IL2CPP.ResolveICall<TextMesh.set_offsetZDelegate>("UnityEngine.TextMesh::set_offsetZ");

		// Token: 0x040000A8 RID: 168
		private static readonly TextMesh.get_alignmentDelegate get_alignmentDelegateField = IL2CPP.ResolveICall<TextMesh.get_alignmentDelegate>("UnityEngine.TextMesh::get_alignment");

		// Token: 0x040000A9 RID: 169
		private static readonly TextMesh.set_alignmentDelegate set_alignmentDelegateField = IL2CPP.ResolveICall<TextMesh.set_alignmentDelegate>("UnityEngine.TextMesh::set_alignment");

		// Token: 0x040000AA RID: 170
		private static readonly TextMesh.get_anchorDelegate get_anchorDelegateField = IL2CPP.ResolveICall<TextMesh.get_anchorDelegate>("UnityEngine.TextMesh::get_anchor");

		// Token: 0x040000AB RID: 171
		private static readonly TextMesh.set_anchorDelegate set_anchorDelegateField = IL2CPP.ResolveICall<TextMesh.set_anchorDelegate>("UnityEngine.TextMesh::set_anchor");

		// Token: 0x040000AC RID: 172
		private static readonly TextMesh.get_characterSizeDelegate get_characterSizeDelegateField = IL2CPP.ResolveICall<TextMesh.get_characterSizeDelegate>("UnityEngine.TextMesh::get_characterSize");

		// Token: 0x040000AD RID: 173
		private static readonly TextMesh.set_characterSizeDelegate set_characterSizeDelegateField = IL2CPP.ResolveICall<TextMesh.set_characterSizeDelegate>("UnityEngine.TextMesh::set_characterSize");

		// Token: 0x040000AE RID: 174
		private static readonly TextMesh.get_lineSpacingDelegate get_lineSpacingDelegateField = IL2CPP.ResolveICall<TextMesh.get_lineSpacingDelegate>("UnityEngine.TextMesh::get_lineSpacing");

		// Token: 0x040000AF RID: 175
		private static readonly TextMesh.set_lineSpacingDelegate set_lineSpacingDelegateField = IL2CPP.ResolveICall<TextMesh.set_lineSpacingDelegate>("UnityEngine.TextMesh::set_lineSpacing");

		// Token: 0x040000B0 RID: 176
		private static readonly TextMesh.get_tabSizeDelegate get_tabSizeDelegateField = IL2CPP.ResolveICall<TextMesh.get_tabSizeDelegate>("UnityEngine.TextMesh::get_tabSize");

		// Token: 0x040000B1 RID: 177
		private static readonly TextMesh.set_tabSizeDelegate set_tabSizeDelegateField = IL2CPP.ResolveICall<TextMesh.set_tabSizeDelegate>("UnityEngine.TextMesh::set_tabSize");

		// Token: 0x040000B2 RID: 178
		private static readonly TextMesh.get_richTextDelegate get_richTextDelegateField = IL2CPP.ResolveICall<TextMesh.get_richTextDelegate>("UnityEngine.TextMesh::get_richText");

		// Token: 0x040000B3 RID: 179
		private static readonly TextMesh.set_richTextDelegate set_richTextDelegateField = IL2CPP.ResolveICall<TextMesh.set_richTextDelegate>("UnityEngine.TextMesh::set_richText");

		// Token: 0x040000B4 RID: 180
		private static readonly TextMesh.get_color_InjectedDelegate get_color_InjectedDelegateField = IL2CPP.ResolveICall<TextMesh.get_color_InjectedDelegate>("UnityEngine.TextMesh::get_color_Injected");

		// Token: 0x040000B5 RID: 181
		private static readonly TextMesh.set_color_InjectedDelegate set_color_InjectedDelegateField = IL2CPP.ResolveICall<TextMesh.set_color_InjectedDelegate>("UnityEngine.TextMesh::set_color_Injected");

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x060000E5 RID: 229
		private delegate IntPtr get_textDelegate(IntPtr @this);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x060000E7 RID: 231
		private delegate void set_textDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x060000E9 RID: 233
		private delegate IntPtr get_fontDelegate(IntPtr @this);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x060000EB RID: 235
		private delegate void set_fontDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x060000ED RID: 237
		private delegate int get_fontSizeDelegate(IntPtr @this);

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x060000EF RID: 239
		private delegate void set_fontSizeDelegate(IntPtr @this, int value);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060000F1 RID: 241
		private delegate FontStyle get_fontStyleDelegate(IntPtr @this);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060000F3 RID: 243
		private delegate void set_fontStyleDelegate(IntPtr @this, FontStyle value);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x060000F5 RID: 245
		private delegate float get_offsetZDelegate(IntPtr @this);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x060000F7 RID: 247
		private delegate void set_offsetZDelegate(IntPtr @this, float value);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x060000F9 RID: 249
		private delegate TextAlignment get_alignmentDelegate(IntPtr @this);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x060000FB RID: 251
		private delegate void set_alignmentDelegate(IntPtr @this, TextAlignment value);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x060000FD RID: 253
		private delegate TextAnchor get_anchorDelegate(IntPtr @this);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x060000FF RID: 255
		private delegate void set_anchorDelegate(IntPtr @this, TextAnchor value);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x06000101 RID: 257
		private delegate float get_characterSizeDelegate(IntPtr @this);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x06000103 RID: 259
		private delegate void set_characterSizeDelegate(IntPtr @this, float value);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x06000105 RID: 261
		private delegate float get_lineSpacingDelegate(IntPtr @this);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x06000107 RID: 263
		private delegate void set_lineSpacingDelegate(IntPtr @this, float value);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x06000109 RID: 265
		private delegate float get_tabSizeDelegate(IntPtr @this);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x0600010B RID: 267
		private delegate void set_tabSizeDelegate(IntPtr @this, float value);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x0600010D RID: 269
		private delegate bool get_richTextDelegate(IntPtr @this);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x0600010F RID: 271
		private delegate void set_richTextDelegate(IntPtr @this, bool value);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x06000111 RID: 273
		private delegate void get_color_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x06000113 RID: 275
		private delegate void set_color_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
