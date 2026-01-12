using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified.Plugins
{
	// Token: 0x0200012C RID: 300
	public sealed class ScheduledMidiMessage : ValueType
	{
		// Token: 0x06001308 RID: 4872 RVA: 0x0005745C File Offset: 0x0005565C
		// Note: this type is marked as 'beforefieldinit'.
		static ScheduledMidiMessage()
		{
			Il2CppClassPointerStore<ScheduledMidiMessage>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "ScheduledMidiMessage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScheduledMidiMessage>.NativeClassPtr);
			ScheduledMidiMessage.NativeFieldInfoPtr_midiMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledMidiMessage>.NativeClassPtr, "midiMessage");
			ScheduledMidiMessage.NativeFieldInfoPtr_timeProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledMidiMessage>.NativeClassPtr, "timeProvider");
			ScheduledMidiMessage.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledMidiMessage>.NativeClassPtr, "time");
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00043E87 File Offset: 0x00042087
		public ScheduledMidiMessage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x000574C8 File Offset: 0x000556C8
		public ScheduledMidiMessage()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScheduledMidiMessage>.NativeClassPtr))
		{
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x0600130B RID: 4875 RVA: 0x000574DC File Offset: 0x000556DC
		// (set) Token: 0x0600130C RID: 4876 RVA: 0x0005750E File Offset: 0x0005570E
		public MidiMessage midiMessage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledMidiMessage.NativeFieldInfoPtr_midiMessage);
				return new MidiMessage(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledMidiMessage.NativeFieldInfoPtr_midiMessage), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<MidiMessage>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x0600130D RID: 4877 RVA: 0x00057544 File Offset: 0x00055744
		// (set) Token: 0x0600130E RID: 4878 RVA: 0x00057578 File Offset: 0x00055778
		public unsafe ITimeProvider timeProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledMidiMessage.NativeFieldInfoPtr_timeProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITimeProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledMidiMessage.NativeFieldInfoPtr_timeProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x0600130F RID: 4879 RVA: 0x000575A0 File Offset: 0x000557A0
		// (set) Token: 0x06001310 RID: 4880 RVA: 0x000575C8 File Offset: 0x000557C8
		public unsafe double time
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledMidiMessage.NativeFieldInfoPtr_time);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledMidiMessage.NativeFieldInfoPtr_time)) = value;
			}
		}

		// Token: 0x04000F27 RID: 3879
		private static readonly IntPtr NativeFieldInfoPtr_midiMessage;

		// Token: 0x04000F28 RID: 3880
		private static readonly IntPtr NativeFieldInfoPtr_timeProvider;

		// Token: 0x04000F29 RID: 3881
		private static readonly IntPtr NativeFieldInfoPtr_time;
	}
}
