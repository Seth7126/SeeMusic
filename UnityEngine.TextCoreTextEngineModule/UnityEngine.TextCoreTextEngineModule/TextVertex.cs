using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000022 RID: 34
	[StructLayout(2)]
	public struct TextVertex
	{
		// Token: 0x06000246 RID: 582 RVA: 0x0000C8A0 File Offset: 0x0000AAA0
		// Note: this type is marked as 'beforefieldinit'.
		static TextVertex()
		{
			Il2CppClassPointerStore<TextVertex>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextVertex");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextVertex>.NativeClassPtr);
			TextVertex.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextVertex>.NativeClassPtr, "position");
			TextVertex.NativeFieldInfoPtr_uv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextVertex>.NativeClassPtr, "uv");
			TextVertex.NativeFieldInfoPtr_uv2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextVertex>.NativeClassPtr, "uv2");
			TextVertex.NativeFieldInfoPtr_uv4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextVertex>.NativeClassPtr, "uv4");
			TextVertex.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextVertex>.NativeClassPtr, "color");
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000C934 File Offset: 0x0000AB34
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextVertex>.NativeClassPtr, ref this));
		}

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeFieldInfoPtr_uv;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeFieldInfoPtr_uv2;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeFieldInfoPtr_uv4;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x040001BD RID: 445
		[FieldOffset(0)]
		public Vector3 position;

		// Token: 0x040001BE RID: 446
		[FieldOffset(12)]
		public Vector2 uv;

		// Token: 0x040001BF RID: 447
		[FieldOffset(20)]
		public Vector2 uv2;

		// Token: 0x040001C0 RID: 448
		[FieldOffset(28)]
		public Vector2 uv4;

		// Token: 0x040001C1 RID: 449
		[FieldOffset(36)]
		public Color32 color;
	}
}
