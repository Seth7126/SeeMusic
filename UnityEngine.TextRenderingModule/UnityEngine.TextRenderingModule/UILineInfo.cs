using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200000F RID: 15
	[StructLayout(2)]
	public struct UILineInfo
	{
		// Token: 0x06000073 RID: 115 RVA: 0x0000420C File Offset: 0x0000240C
		// Note: this type is marked as 'beforefieldinit'.
		static UILineInfo()
		{
			Il2CppClassPointerStore<UILineInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextRenderingModule.dll", "UnityEngine", "UILineInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UILineInfo>.NativeClassPtr);
			UILineInfo.NativeFieldInfoPtr_startCharIdx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineInfo>.NativeClassPtr, "startCharIdx");
			UILineInfo.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineInfo>.NativeClassPtr, "height");
			UILineInfo.NativeFieldInfoPtr_topY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineInfo>.NativeClassPtr, "topY");
			UILineInfo.NativeFieldInfoPtr_leading = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UILineInfo>.NativeClassPtr, "leading");
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000428C File Offset: 0x0000248C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UILineInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr_startCharIdx;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeFieldInfoPtr_height;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeFieldInfoPtr_topY;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeFieldInfoPtr_leading;

		// Token: 0x04000067 RID: 103
		[FieldOffset(0)]
		public int startCharIdx;

		// Token: 0x04000068 RID: 104
		[FieldOffset(4)]
		public int height;

		// Token: 0x04000069 RID: 105
		[FieldOffset(8)]
		public float topY;

		// Token: 0x0400006A RID: 106
		[FieldOffset(12)]
		public float leading;
	}
}
