using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000011 RID: 17
	[StructLayout(2)]
	public struct MidiMessage
	{
		// Token: 0x0600009C RID: 156 RVA: 0x0000482C File Offset: 0x00002A2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124246, XrefRangeEnd = 1124255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessage.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004868 File Offset: 0x00002A68
		// Note: this type is marked as 'beforefieldinit'.
		static MidiMessage()
		{
			Il2CppClassPointerStore<MidiMessage>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Synthesis", "MidiMessage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr);
			MidiMessage.NativeFieldInfoPtr_delta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "delta");
			MidiMessage.NativeFieldInfoPtr_channel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "channel");
			MidiMessage.NativeFieldInfoPtr_command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "command");
			MidiMessage.NativeFieldInfoPtr_data1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "data1");
			MidiMessage.NativeFieldInfoPtr_data2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, "data2");
			MidiMessage.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, 100663350);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004910 File Offset: 0x00002B10
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, ref this));
		}

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr_delta;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr_channel;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr_command;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr_data1;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeFieldInfoPtr_data2;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400006E RID: 110
		[FieldOffset(0)]
		public int delta;

		// Token: 0x0400006F RID: 111
		[FieldOffset(4)]
		public byte channel;

		// Token: 0x04000070 RID: 112
		[FieldOffset(5)]
		public byte command;

		// Token: 0x04000071 RID: 113
		[FieldOffset(6)]
		public byte data1;

		// Token: 0x04000072 RID: 114
		[FieldOffset(7)]
		public byte data2;
	}
}
