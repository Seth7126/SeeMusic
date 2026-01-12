using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200000E RID: 14
	[StructLayout(2)]
	public struct UICharInfo
	{
		// Token: 0x06000071 RID: 113 RVA: 0x000041A0 File Offset: 0x000023A0
		// Note: this type is marked as 'beforefieldinit'.
		static UICharInfo()
		{
			Il2CppClassPointerStore<UICharInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextRenderingModule.dll", "UnityEngine", "UICharInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UICharInfo>.NativeClassPtr);
			UICharInfo.NativeFieldInfoPtr_cursorPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UICharInfo>.NativeClassPtr, "cursorPos");
			UICharInfo.NativeFieldInfoPtr_charWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UICharInfo>.NativeClassPtr, "charWidth");
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000041F8 File Offset: 0x000023F8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UICharInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeFieldInfoPtr_cursorPos;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeFieldInfoPtr_charWidth;

		// Token: 0x04000061 RID: 97
		[FieldOffset(0)]
		public Vector2 cursorPos;

		// Token: 0x04000062 RID: 98
		[FieldOffset(8)]
		public float charWidth;
	}
}
