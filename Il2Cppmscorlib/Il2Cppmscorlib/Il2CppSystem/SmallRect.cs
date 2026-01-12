using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000236 RID: 566
	[StructLayout(2)]
	public struct SmallRect
	{
		// Token: 0x06001C03 RID: 7171 RVA: 0x000A8394 File Offset: 0x000A6594
		// Note: this type is marked as 'beforefieldinit'.
		static SmallRect()
		{
			Il2CppClassPointerStore<SmallRect>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "SmallRect");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SmallRect>.NativeClassPtr);
			SmallRect.NativeFieldInfoPtr_Left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallRect>.NativeClassPtr, "Left");
			SmallRect.NativeFieldInfoPtr_Top = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallRect>.NativeClassPtr, "Top");
			SmallRect.NativeFieldInfoPtr_Right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallRect>.NativeClassPtr, "Right");
			SmallRect.NativeFieldInfoPtr_Bottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallRect>.NativeClassPtr, "Bottom");
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x000A8414 File Offset: 0x000A6614
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SmallRect>.NativeClassPtr, ref this));
		}

		// Token: 0x04001B6C RID: 7020
		private static readonly IntPtr NativeFieldInfoPtr_Left;

		// Token: 0x04001B6D RID: 7021
		private static readonly IntPtr NativeFieldInfoPtr_Top;

		// Token: 0x04001B6E RID: 7022
		private static readonly IntPtr NativeFieldInfoPtr_Right;

		// Token: 0x04001B6F RID: 7023
		private static readonly IntPtr NativeFieldInfoPtr_Bottom;

		// Token: 0x04001B70 RID: 7024
		[FieldOffset(0)]
		public short Left;

		// Token: 0x04001B71 RID: 7025
		[FieldOffset(2)]
		public short Top;

		// Token: 0x04001B72 RID: 7026
		[FieldOffset(4)]
		public short Right;

		// Token: 0x04001B73 RID: 7027
		[FieldOffset(6)]
		public short Bottom;
	}
}
