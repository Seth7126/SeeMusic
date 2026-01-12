using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200003F RID: 63
	[StructLayout(2)]
	public struct TextVertex
	{
		// Token: 0x060001CE RID: 462 RVA: 0x00008484 File Offset: 0x00006684
		// Note: this type is marked as 'beforefieldinit'.
		static TextVertex()
		{
			Il2CppClassPointerStore<TextVertex>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsNativeModule.dll", "UnityEngine.UIElements", "TextVertex");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextVertex>.NativeClassPtr);
			TextVertex.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextVertex>.NativeClassPtr, "position");
			TextVertex.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextVertex>.NativeClassPtr, "color");
			TextVertex.NativeFieldInfoPtr_uv0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextVertex>.NativeClassPtr, "uv0");
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000084F0 File Offset: 0x000066F0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextVertex>.NativeClassPtr, ref this));
		}

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeFieldInfoPtr_uv0;

		// Token: 0x0400012F RID: 303
		[FieldOffset(0)]
		public Vector3 position;

		// Token: 0x04000130 RID: 304
		[FieldOffset(12)]
		public Color32 color;

		// Token: 0x04000131 RID: 305
		[FieldOffset(16)]
		public Vector2 uv0;
	}
}
