using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000234 RID: 564
	[StructLayout(2)]
	public struct InputRecord
	{
		// Token: 0x06001BFF RID: 7167 RVA: 0x000A8230 File Offset: 0x000A6430
		// Note: this type is marked as 'beforefieldinit'.
		static InputRecord()
		{
			Il2CppClassPointerStore<InputRecord>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "InputRecord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputRecord>.NativeClassPtr);
			InputRecord.NativeFieldInfoPtr_EventType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputRecord>.NativeClassPtr, "EventType");
			InputRecord.NativeFieldInfoPtr_KeyDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputRecord>.NativeClassPtr, "KeyDown");
			InputRecord.NativeFieldInfoPtr_RepeatCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputRecord>.NativeClassPtr, "RepeatCount");
			InputRecord.NativeFieldInfoPtr_VirtualKeyCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputRecord>.NativeClassPtr, "VirtualKeyCode");
			InputRecord.NativeFieldInfoPtr_VirtualScanCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputRecord>.NativeClassPtr, "VirtualScanCode");
			InputRecord.NativeFieldInfoPtr_Character = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputRecord>.NativeClassPtr, "Character");
			InputRecord.NativeFieldInfoPtr_ControlKeyState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputRecord>.NativeClassPtr, "ControlKeyState");
			InputRecord.NativeFieldInfoPtr_pad1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputRecord>.NativeClassPtr, "pad1");
			InputRecord.NativeFieldInfoPtr_pad2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputRecord>.NativeClassPtr, "pad2");
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x000A8314 File Offset: 0x000A6514
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InputRecord>.NativeClassPtr, ref this));
		}

		// Token: 0x04001B56 RID: 6998
		private static readonly IntPtr NativeFieldInfoPtr_EventType;

		// Token: 0x04001B57 RID: 6999
		private static readonly IntPtr NativeFieldInfoPtr_KeyDown;

		// Token: 0x04001B58 RID: 7000
		private static readonly IntPtr NativeFieldInfoPtr_RepeatCount;

		// Token: 0x04001B59 RID: 7001
		private static readonly IntPtr NativeFieldInfoPtr_VirtualKeyCode;

		// Token: 0x04001B5A RID: 7002
		private static readonly IntPtr NativeFieldInfoPtr_VirtualScanCode;

		// Token: 0x04001B5B RID: 7003
		private static readonly IntPtr NativeFieldInfoPtr_Character;

		// Token: 0x04001B5C RID: 7004
		private static readonly IntPtr NativeFieldInfoPtr_ControlKeyState;

		// Token: 0x04001B5D RID: 7005
		private static readonly IntPtr NativeFieldInfoPtr_pad1;

		// Token: 0x04001B5E RID: 7006
		private static readonly IntPtr NativeFieldInfoPtr_pad2;

		// Token: 0x04001B5F RID: 7007
		[FieldOffset(0)]
		public short EventType;

		// Token: 0x04001B60 RID: 7008
		[FieldOffset(2)]
		[MarshalAs(4)]
		public bool KeyDown;

		// Token: 0x04001B61 RID: 7009
		[FieldOffset(4)]
		public short RepeatCount;

		// Token: 0x04001B62 RID: 7010
		[FieldOffset(6)]
		public short VirtualKeyCode;

		// Token: 0x04001B63 RID: 7011
		[FieldOffset(8)]
		public short VirtualScanCode;

		// Token: 0x04001B64 RID: 7012
		[FieldOffset(10)]
		public char Character;

		// Token: 0x04001B65 RID: 7013
		[FieldOffset(12)]
		public int ControlKeyState;

		// Token: 0x04001B66 RID: 7014
		[FieldOffset(16)]
		public int pad1;

		// Token: 0x04001B67 RID: 7015
		[FieldOffset(20)]
		[MarshalAs(4)]
		public bool pad2;
	}
}
