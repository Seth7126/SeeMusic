using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x020000AD RID: 173
	public sealed class TerrainLayer : Object
	{
		// Token: 0x06000284 RID: 644 RVA: 0x00006539 File Offset: 0x00004739
		public static void Internal_Create(TerrainLayer layer)
		{
			TerrainLayer.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(layer));
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000286 RID: 646 RVA: 0x000066F4 File Offset: 0x000048F4
		// (set) Token: 0x06000287 RID: 647 RVA: 0x00006729 File Offset: 0x00004929
		public Texture2D diffuseTexture
		{
			get
			{
				IntPtr intPtr = TerrainLayer.get_diffuseTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				TerrainLayer.set_diffuseTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00006744 File Offset: 0x00004944
		// (set) Token: 0x06000289 RID: 649 RVA: 0x00006779 File Offset: 0x00004979
		public Texture2D normalMapTexture
		{
			get
			{
				IntPtr intPtr = TerrainLayer.get_normalMapTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				TerrainLayer.set_normalMapTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00006794 File Offset: 0x00004994
		// (set) Token: 0x0600028B RID: 651 RVA: 0x000067C9 File Offset: 0x000049C9
		public Texture2D maskMapTexture
		{
			get
			{
				IntPtr intPtr = TerrainLayer.get_maskMapTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				TerrainLayer.set_maskMapTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600028C RID: 652 RVA: 0x000067E4 File Offset: 0x000049E4
		// (set) Token: 0x0600028D RID: 653 RVA: 0x000067FA File Offset: 0x000049FA
		public Vector2 tileSize
		{
			get
			{
				Vector2 vector;
				this.get_tileSize_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_tileSize_Injected(ref value);
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00006804 File Offset: 0x00004A04
		// (set) Token: 0x0600028F RID: 655 RVA: 0x0000681A File Offset: 0x00004A1A
		public Vector2 tileOffset
		{
			get
			{
				Vector2 vector;
				this.get_tileOffset_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_tileOffset_Injected(ref value);
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00006824 File Offset: 0x00004A24
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0000683A File Offset: 0x00004A3A
		public Color specular
		{
			get
			{
				Color color;
				this.get_specular_Injected(out color);
				return color;
			}
			set
			{
				this.set_specular_Injected(ref value);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000292 RID: 658 RVA: 0x00006844 File Offset: 0x00004A44
		// (set) Token: 0x06000293 RID: 659 RVA: 0x00006856 File Offset: 0x00004A56
		public float metallic
		{
			get
			{
				return TerrainLayer.get_metallicDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TerrainLayer.set_metallicDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000686C File Offset: 0x00004A6C
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0000687E File Offset: 0x00004A7E
		public float smoothness
		{
			get
			{
				return TerrainLayer.get_smoothnessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TerrainLayer.set_smoothnessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00006894 File Offset: 0x00004A94
		// (set) Token: 0x06000297 RID: 663 RVA: 0x000068A6 File Offset: 0x00004AA6
		public float normalScale
		{
			get
			{
				return TerrainLayer.get_normalScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TerrainLayer.set_normalScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000298 RID: 664 RVA: 0x000068BC File Offset: 0x00004ABC
		// (set) Token: 0x06000299 RID: 665 RVA: 0x000068D2 File Offset: 0x00004AD2
		public Vector4 diffuseRemapMin
		{
			get
			{
				Vector4 vector;
				this.get_diffuseRemapMin_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_diffuseRemapMin_Injected(ref value);
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600029A RID: 666 RVA: 0x000068DC File Offset: 0x00004ADC
		// (set) Token: 0x0600029B RID: 667 RVA: 0x000068F2 File Offset: 0x00004AF2
		public Vector4 diffuseRemapMax
		{
			get
			{
				Vector4 vector;
				this.get_diffuseRemapMax_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_diffuseRemapMax_Injected(ref value);
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600029C RID: 668 RVA: 0x000068FC File Offset: 0x00004AFC
		// (set) Token: 0x0600029D RID: 669 RVA: 0x00006912 File Offset: 0x00004B12
		public Vector4 maskMapRemapMin
		{
			get
			{
				Vector4 vector;
				this.get_maskMapRemapMin_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_maskMapRemapMin_Injected(ref value);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000691C File Offset: 0x00004B1C
		// (set) Token: 0x0600029F RID: 671 RVA: 0x00006932 File Offset: 0x00004B32
		public Vector4 maskMapRemapMax
		{
			get
			{
				Vector4 vector;
				this.get_maskMapRemapMax_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_maskMapRemapMax_Injected(ref value);
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000693C File Offset: 0x00004B3C
		public void get_tileSize_Injected(out Vector2 ret)
		{
			TerrainLayer.get_tileSize_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00006952 File Offset: 0x00004B52
		public void set_tileSize_Injected(ref Vector2 value)
		{
			TerrainLayer.set_tileSize_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00006968 File Offset: 0x00004B68
		public void get_tileOffset_Injected(out Vector2 ret)
		{
			TerrainLayer.get_tileOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000697E File Offset: 0x00004B7E
		public void set_tileOffset_Injected(ref Vector2 value)
		{
			TerrainLayer.set_tileOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00006994 File Offset: 0x00004B94
		public void get_specular_Injected(out Color ret)
		{
			TerrainLayer.get_specular_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x000069AA File Offset: 0x00004BAA
		public void set_specular_Injected(ref Color value)
		{
			TerrainLayer.set_specular_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x000069C0 File Offset: 0x00004BC0
		public void get_diffuseRemapMin_Injected(out Vector4 ret)
		{
			TerrainLayer.get_diffuseRemapMin_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000069D6 File Offset: 0x00004BD6
		public void set_diffuseRemapMin_Injected(ref Vector4 value)
		{
			TerrainLayer.set_diffuseRemapMin_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x000069EC File Offset: 0x00004BEC
		public void get_diffuseRemapMax_Injected(out Vector4 ret)
		{
			TerrainLayer.get_diffuseRemapMax_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00006A02 File Offset: 0x00004C02
		public void set_diffuseRemapMax_Injected(ref Vector4 value)
		{
			TerrainLayer.set_diffuseRemapMax_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00006A18 File Offset: 0x00004C18
		public void get_maskMapRemapMin_Injected(out Vector4 ret)
		{
			TerrainLayer.get_maskMapRemapMin_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00006A2E File Offset: 0x00004C2E
		public void set_maskMapRemapMin_Injected(ref Vector4 value)
		{
			TerrainLayer.set_maskMapRemapMin_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00006A44 File Offset: 0x00004C44
		public void get_maskMapRemapMax_Injected(out Vector4 ret)
		{
			TerrainLayer.get_maskMapRemapMax_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00006A5A File Offset: 0x00004C5A
		public void set_maskMapRemapMax_Injected(ref Vector4 value)
		{
			TerrainLayer.set_maskMapRemapMax_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x040000F0 RID: 240
		private static readonly TerrainLayer.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<TerrainLayer.Internal_CreateDelegate>("UnityEngine.TerrainLayer::Internal_Create");

		// Token: 0x040000F1 RID: 241
		private static readonly TerrainLayer.get_diffuseTextureDelegate get_diffuseTextureDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_diffuseTextureDelegate>("UnityEngine.TerrainLayer::get_diffuseTexture");

		// Token: 0x040000F2 RID: 242
		private static readonly TerrainLayer.set_diffuseTextureDelegate set_diffuseTextureDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_diffuseTextureDelegate>("UnityEngine.TerrainLayer::set_diffuseTexture");

		// Token: 0x040000F3 RID: 243
		private static readonly TerrainLayer.get_normalMapTextureDelegate get_normalMapTextureDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_normalMapTextureDelegate>("UnityEngine.TerrainLayer::get_normalMapTexture");

		// Token: 0x040000F4 RID: 244
		private static readonly TerrainLayer.set_normalMapTextureDelegate set_normalMapTextureDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_normalMapTextureDelegate>("UnityEngine.TerrainLayer::set_normalMapTexture");

		// Token: 0x040000F5 RID: 245
		private static readonly TerrainLayer.get_maskMapTextureDelegate get_maskMapTextureDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_maskMapTextureDelegate>("UnityEngine.TerrainLayer::get_maskMapTexture");

		// Token: 0x040000F6 RID: 246
		private static readonly TerrainLayer.set_maskMapTextureDelegate set_maskMapTextureDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_maskMapTextureDelegate>("UnityEngine.TerrainLayer::set_maskMapTexture");

		// Token: 0x040000F7 RID: 247
		private static readonly TerrainLayer.get_metallicDelegate get_metallicDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_metallicDelegate>("UnityEngine.TerrainLayer::get_metallic");

		// Token: 0x040000F8 RID: 248
		private static readonly TerrainLayer.set_metallicDelegate set_metallicDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_metallicDelegate>("UnityEngine.TerrainLayer::set_metallic");

		// Token: 0x040000F9 RID: 249
		private static readonly TerrainLayer.get_smoothnessDelegate get_smoothnessDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_smoothnessDelegate>("UnityEngine.TerrainLayer::get_smoothness");

		// Token: 0x040000FA RID: 250
		private static readonly TerrainLayer.set_smoothnessDelegate set_smoothnessDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_smoothnessDelegate>("UnityEngine.TerrainLayer::set_smoothness");

		// Token: 0x040000FB RID: 251
		private static readonly TerrainLayer.get_normalScaleDelegate get_normalScaleDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_normalScaleDelegate>("UnityEngine.TerrainLayer::get_normalScale");

		// Token: 0x040000FC RID: 252
		private static readonly TerrainLayer.set_normalScaleDelegate set_normalScaleDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_normalScaleDelegate>("UnityEngine.TerrainLayer::set_normalScale");

		// Token: 0x040000FD RID: 253
		private static readonly TerrainLayer.get_tileSize_InjectedDelegate get_tileSize_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_tileSize_InjectedDelegate>("UnityEngine.TerrainLayer::get_tileSize_Injected");

		// Token: 0x040000FE RID: 254
		private static readonly TerrainLayer.set_tileSize_InjectedDelegate set_tileSize_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_tileSize_InjectedDelegate>("UnityEngine.TerrainLayer::set_tileSize_Injected");

		// Token: 0x040000FF RID: 255
		private static readonly TerrainLayer.get_tileOffset_InjectedDelegate get_tileOffset_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_tileOffset_InjectedDelegate>("UnityEngine.TerrainLayer::get_tileOffset_Injected");

		// Token: 0x04000100 RID: 256
		private static readonly TerrainLayer.set_tileOffset_InjectedDelegate set_tileOffset_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_tileOffset_InjectedDelegate>("UnityEngine.TerrainLayer::set_tileOffset_Injected");

		// Token: 0x04000101 RID: 257
		private static readonly TerrainLayer.get_specular_InjectedDelegate get_specular_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_specular_InjectedDelegate>("UnityEngine.TerrainLayer::get_specular_Injected");

		// Token: 0x04000102 RID: 258
		private static readonly TerrainLayer.set_specular_InjectedDelegate set_specular_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_specular_InjectedDelegate>("UnityEngine.TerrainLayer::set_specular_Injected");

		// Token: 0x04000103 RID: 259
		private static readonly TerrainLayer.get_diffuseRemapMin_InjectedDelegate get_diffuseRemapMin_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_diffuseRemapMin_InjectedDelegate>("UnityEngine.TerrainLayer::get_diffuseRemapMin_Injected");

		// Token: 0x04000104 RID: 260
		private static readonly TerrainLayer.set_diffuseRemapMin_InjectedDelegate set_diffuseRemapMin_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_diffuseRemapMin_InjectedDelegate>("UnityEngine.TerrainLayer::set_diffuseRemapMin_Injected");

		// Token: 0x04000105 RID: 261
		private static readonly TerrainLayer.get_diffuseRemapMax_InjectedDelegate get_diffuseRemapMax_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_diffuseRemapMax_InjectedDelegate>("UnityEngine.TerrainLayer::get_diffuseRemapMax_Injected");

		// Token: 0x04000106 RID: 262
		private static readonly TerrainLayer.set_diffuseRemapMax_InjectedDelegate set_diffuseRemapMax_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_diffuseRemapMax_InjectedDelegate>("UnityEngine.TerrainLayer::set_diffuseRemapMax_Injected");

		// Token: 0x04000107 RID: 263
		private static readonly TerrainLayer.get_maskMapRemapMin_InjectedDelegate get_maskMapRemapMin_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_maskMapRemapMin_InjectedDelegate>("UnityEngine.TerrainLayer::get_maskMapRemapMin_Injected");

		// Token: 0x04000108 RID: 264
		private static readonly TerrainLayer.set_maskMapRemapMin_InjectedDelegate set_maskMapRemapMin_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_maskMapRemapMin_InjectedDelegate>("UnityEngine.TerrainLayer::set_maskMapRemapMin_Injected");

		// Token: 0x04000109 RID: 265
		private static readonly TerrainLayer.get_maskMapRemapMax_InjectedDelegate get_maskMapRemapMax_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.get_maskMapRemapMax_InjectedDelegate>("UnityEngine.TerrainLayer::get_maskMapRemapMax_Injected");

		// Token: 0x0400010A RID: 266
		private static readonly TerrainLayer.set_maskMapRemapMax_InjectedDelegate set_maskMapRemapMax_InjectedDelegateField = IL2CPP.ResolveICall<TerrainLayer.set_maskMapRemapMax_InjectedDelegate>("UnityEngine.TerrainLayer::set_maskMapRemapMax_Injected");

		// Token: 0x020000AE RID: 174
		// (Invoke) Token: 0x060002AF RID: 687
		private delegate void Internal_CreateDelegate(IntPtr layer);

		// Token: 0x020000AF RID: 175
		// (Invoke) Token: 0x060002B1 RID: 689
		private delegate IntPtr get_diffuseTextureDelegate(IntPtr @this);

		// Token: 0x020000B0 RID: 176
		// (Invoke) Token: 0x060002B3 RID: 691
		private delegate void set_diffuseTextureDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000B1 RID: 177
		// (Invoke) Token: 0x060002B5 RID: 693
		private delegate IntPtr get_normalMapTextureDelegate(IntPtr @this);

		// Token: 0x020000B2 RID: 178
		// (Invoke) Token: 0x060002B7 RID: 695
		private delegate void set_normalMapTextureDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000B3 RID: 179
		// (Invoke) Token: 0x060002B9 RID: 697
		private delegate IntPtr get_maskMapTextureDelegate(IntPtr @this);

		// Token: 0x020000B4 RID: 180
		// (Invoke) Token: 0x060002BB RID: 699
		private delegate void set_maskMapTextureDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000B5 RID: 181
		// (Invoke) Token: 0x060002BD RID: 701
		private delegate float get_metallicDelegate(IntPtr @this);

		// Token: 0x020000B6 RID: 182
		// (Invoke) Token: 0x060002BF RID: 703
		private delegate void set_metallicDelegate(IntPtr @this, float value);

		// Token: 0x020000B7 RID: 183
		// (Invoke) Token: 0x060002C1 RID: 705
		private delegate float get_smoothnessDelegate(IntPtr @this);

		// Token: 0x020000B8 RID: 184
		// (Invoke) Token: 0x060002C3 RID: 707
		private delegate void set_smoothnessDelegate(IntPtr @this, float value);

		// Token: 0x020000B9 RID: 185
		// (Invoke) Token: 0x060002C5 RID: 709
		private delegate float get_normalScaleDelegate(IntPtr @this);

		// Token: 0x020000BA RID: 186
		// (Invoke) Token: 0x060002C7 RID: 711
		private delegate void set_normalScaleDelegate(IntPtr @this, float value);

		// Token: 0x020000BB RID: 187
		// (Invoke) Token: 0x060002C9 RID: 713
		private delegate void get_tileSize_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000BC RID: 188
		// (Invoke) Token: 0x060002CB RID: 715
		private delegate void set_tileSize_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000BD RID: 189
		// (Invoke) Token: 0x060002CD RID: 717
		private delegate void get_tileOffset_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000BE RID: 190
		// (Invoke) Token: 0x060002CF RID: 719
		private delegate void set_tileOffset_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000BF RID: 191
		// (Invoke) Token: 0x060002D1 RID: 721
		private delegate void get_specular_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000C0 RID: 192
		// (Invoke) Token: 0x060002D3 RID: 723
		private delegate void set_specular_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000C1 RID: 193
		// (Invoke) Token: 0x060002D5 RID: 725
		private delegate void get_diffuseRemapMin_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000C2 RID: 194
		// (Invoke) Token: 0x060002D7 RID: 727
		private delegate void set_diffuseRemapMin_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000C3 RID: 195
		// (Invoke) Token: 0x060002D9 RID: 729
		private delegate void get_diffuseRemapMax_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000C4 RID: 196
		// (Invoke) Token: 0x060002DB RID: 731
		private delegate void set_diffuseRemapMax_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000C5 RID: 197
		// (Invoke) Token: 0x060002DD RID: 733
		private delegate void get_maskMapRemapMin_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000C6 RID: 198
		// (Invoke) Token: 0x060002DF RID: 735
		private delegate void set_maskMapRemapMin_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000C7 RID: 199
		// (Invoke) Token: 0x060002E1 RID: 737
		private delegate void get_maskMapRemapMax_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000C8 RID: 200
		// (Invoke) Token: 0x060002E3 RID: 739
		private delegate void set_maskMapRemapMax_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
