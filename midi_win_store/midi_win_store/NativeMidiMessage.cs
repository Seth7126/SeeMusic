using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x02000002 RID: 2
	[StructLayout(2)]
	public struct NativeMidiMessage
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186158, XrefRangeEnd = 1186182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMidiMessage.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000208C File Offset: 0x0000028C
		// Note: this type is marked as 'beforefieldinit'.
		static NativeMidiMessage()
		{
			Il2CppClassPointerStore<NativeMidiMessage>.NativeClassPtr = IL2CPP.GetIl2CppClass("midi_win_store.dll", "ForieroEngine.MIDIUnified", "NativeMidiMessage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeMidiMessage>.NativeClassPtr);
			NativeMidiMessage.NativeFieldInfoPtr_command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMidiMessage>.NativeClassPtr, "command");
			NativeMidiMessage.NativeFieldInfoPtr_data1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMidiMessage>.NativeClassPtr, "data1");
			NativeMidiMessage.NativeFieldInfoPtr_data2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMidiMessage>.NativeClassPtr, "data2");
			NativeMidiMessage.NativeFieldInfoPtr_dataSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMidiMessage>.NativeClassPtr, "dataSize");
			NativeMidiMessage.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMidiMessage>.NativeClassPtr, "data");
			NativeMidiMessage.NativeFieldInfoPtr_deviceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMidiMessage>.NativeClassPtr, "deviceId");
			NativeMidiMessage.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMidiMessage>.NativeClassPtr, 100663297);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002148 File Offset: 0x00000348
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeMidiMessage>.NativeClassPtr, ref this));
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_command;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_data1;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_data2;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_dataSize;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_deviceId;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000008 RID: 8
		[FieldOffset(0)]
		public byte command;

		// Token: 0x04000009 RID: 9
		[FieldOffset(1)]
		public byte data1;

		// Token: 0x0400000A RID: 10
		[FieldOffset(2)]
		public byte data2;

		// Token: 0x0400000B RID: 11
		[FieldOffset(4)]
		public int dataSize;

		// Token: 0x0400000C RID: 12
		[FieldOffset(8)]
		public IntPtr data;

		// Token: 0x0400000D RID: 13
		[FieldOffset(16)]
		public int deviceId;
	}
}
