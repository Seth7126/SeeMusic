using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000237 RID: 567
	[StructLayout(2)]
	public struct ConsoleScreenBufferInfo
	{
		// Token: 0x06001C05 RID: 7173 RVA: 0x000A8428 File Offset: 0x000A6628
		// Note: this type is marked as 'beforefieldinit'.
		static ConsoleScreenBufferInfo()
		{
			Il2CppClassPointerStore<ConsoleScreenBufferInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ConsoleScreenBufferInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConsoleScreenBufferInfo>.NativeClassPtr);
			ConsoleScreenBufferInfo.NativeFieldInfoPtr_Size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleScreenBufferInfo>.NativeClassPtr, "Size");
			ConsoleScreenBufferInfo.NativeFieldInfoPtr_CursorPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleScreenBufferInfo>.NativeClassPtr, "CursorPosition");
			ConsoleScreenBufferInfo.NativeFieldInfoPtr_Attribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleScreenBufferInfo>.NativeClassPtr, "Attribute");
			ConsoleScreenBufferInfo.NativeFieldInfoPtr_Window = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleScreenBufferInfo>.NativeClassPtr, "Window");
			ConsoleScreenBufferInfo.NativeFieldInfoPtr_MaxWindowSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleScreenBufferInfo>.NativeClassPtr, "MaxWindowSize");
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x000A84BC File Offset: 0x000A66BC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConsoleScreenBufferInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x04001B74 RID: 7028
		private static readonly IntPtr NativeFieldInfoPtr_Size;

		// Token: 0x04001B75 RID: 7029
		private static readonly IntPtr NativeFieldInfoPtr_CursorPosition;

		// Token: 0x04001B76 RID: 7030
		private static readonly IntPtr NativeFieldInfoPtr_Attribute;

		// Token: 0x04001B77 RID: 7031
		private static readonly IntPtr NativeFieldInfoPtr_Window;

		// Token: 0x04001B78 RID: 7032
		private static readonly IntPtr NativeFieldInfoPtr_MaxWindowSize;

		// Token: 0x04001B79 RID: 7033
		[FieldOffset(0)]
		public Coord Size;

		// Token: 0x04001B7A RID: 7034
		[FieldOffset(4)]
		public Coord CursorPosition;

		// Token: 0x04001B7B RID: 7035
		[FieldOffset(8)]
		public short Attribute;

		// Token: 0x04001B7C RID: 7036
		[FieldOffset(10)]
		public SmallRect Window;

		// Token: 0x04001B7D RID: 7037
		[FieldOffset(18)]
		public Coord MaxWindowSize;
	}
}
