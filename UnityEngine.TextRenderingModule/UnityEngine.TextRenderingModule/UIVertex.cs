using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000010 RID: 16
	[StructLayout(2)]
	public struct UIVertex
	{
		// Token: 0x06000075 RID: 117 RVA: 0x000042A0 File Offset: 0x000024A0
		// Note: this type is marked as 'beforefieldinit'.
		static UIVertex()
		{
			Il2CppClassPointerStore<UIVertex>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextRenderingModule.dll", "UnityEngine", "UIVertex");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIVertex>.NativeClassPtr);
			UIVertex.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, "position");
			UIVertex.NativeFieldInfoPtr_normal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, "normal");
			UIVertex.NativeFieldInfoPtr_tangent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, "tangent");
			UIVertex.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, "color");
			UIVertex.NativeFieldInfoPtr_uv0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, "uv0");
			UIVertex.NativeFieldInfoPtr_uv1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, "uv1");
			UIVertex.NativeFieldInfoPtr_uv2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, "uv2");
			UIVertex.NativeFieldInfoPtr_uv3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, "uv3");
			UIVertex.NativeFieldInfoPtr_s_DefaultColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, "s_DefaultColor");
			UIVertex.NativeFieldInfoPtr_s_DefaultTangent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, "s_DefaultTangent");
			UIVertex.NativeFieldInfoPtr_simpleVert = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, "simpleVert");
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000043AC File Offset: 0x000025AC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIVertex>.NativeClassPtr, ref this));
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000043C0 File Offset: 0x000025C0
		// (set) Token: 0x06000078 RID: 120 RVA: 0x000043DE File Offset: 0x000025DE
		public unsafe static Color32 s_DefaultColor
		{
			get
			{
				Color32 color;
				IL2CPP.il2cpp_field_static_get_value(UIVertex.NativeFieldInfoPtr_s_DefaultColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIVertex.NativeFieldInfoPtr_s_DefaultColor, (void*)(&value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000043F0 File Offset: 0x000025F0
		// (set) Token: 0x0600007A RID: 122 RVA: 0x0000440E File Offset: 0x0000260E
		public unsafe static Vector4 s_DefaultTangent
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UIVertex.NativeFieldInfoPtr_s_DefaultTangent, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIVertex.NativeFieldInfoPtr_s_DefaultTangent, (void*)(&value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004420 File Offset: 0x00002620
		// (set) Token: 0x0600007C RID: 124 RVA: 0x0000443E File Offset: 0x0000263E
		public unsafe static UIVertex simpleVert
		{
			get
			{
				UIVertex uivertex;
				IL2CPP.il2cpp_field_static_get_value(UIVertex.NativeFieldInfoPtr_simpleVert, (void*)(&uivertex));
				return uivertex;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIVertex.NativeFieldInfoPtr_simpleVert, (void*)(&value));
			}
		}

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeFieldInfoPtr_normal;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeFieldInfoPtr_tangent;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeFieldInfoPtr_uv0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr_uv1;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr_uv2;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_uv3;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultColor;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultTangent;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_simpleVert;

		// Token: 0x04000076 RID: 118
		[FieldOffset(0)]
		public Vector3 position;

		// Token: 0x04000077 RID: 119
		[FieldOffset(12)]
		public Vector3 normal;

		// Token: 0x04000078 RID: 120
		[FieldOffset(24)]
		public Vector4 tangent;

		// Token: 0x04000079 RID: 121
		[FieldOffset(40)]
		public Color32 color;

		// Token: 0x0400007A RID: 122
		[FieldOffset(44)]
		public Vector4 uv0;

		// Token: 0x0400007B RID: 123
		[FieldOffset(60)]
		public Vector4 uv1;

		// Token: 0x0400007C RID: 124
		[FieldOffset(76)]
		public Vector4 uv2;

		// Token: 0x0400007D RID: 125
		[FieldOffset(92)]
		public Vector4 uv3;
	}
}
