using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x02000107 RID: 263
	public class NoteEvent : MidiEvent
	{
		// Token: 0x06001181 RID: 4481 RVA: 0x0004F558 File Offset: 0x0004D758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955337, XrefRangeEnd = 955338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoteEvent(BinaryReader br)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x0004F5BC File Offset: 0x0004D7BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 955339, RefRangeEnd = 955342, XrefRangeStart = 955338, XrefRangeEnd = 955339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoteEvent(long absoluteTime, int channel, MidiCommandCode commandCode, int noteNumber, int velocity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref commandCode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noteNumber;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref velocity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_MidiCommandCode_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x0004F668 File Offset: 0x0004D868
		[CallerCount(0)]
		public unsafe override int GetAsShortMessage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoteEvent.NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x0004F6C4 File Offset: 0x0004D8C4
		// (set) Token: 0x06001185 RID: 4485 RVA: 0x0004F720 File Offset: 0x0004D920
		public unsafe virtual int NoteNumber
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoteEvent.NativeMethodInfoPtr_get_NoteNumber_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoteEvent.NativeMethodInfoPtr_set_NoteNumber_Public_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x0004F780 File Offset: 0x0004D980
		// (set) Token: 0x06001187 RID: 4487 RVA: 0x0004F7D0 File Offset: 0x0004D9D0
		public unsafe int Velocity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteEvent.NativeMethodInfoPtr_get_Velocity_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteEvent.NativeMethodInfoPtr_set_Velocity_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06001188 RID: 4488 RVA: 0x0004F824 File Offset: 0x0004DA24
		public unsafe string NoteName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 955400, RefRangeEnd = 955401, XrefRangeStart = 955342, XrefRangeEnd = 955400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteEvent.NativeMethodInfoPtr_get_NoteName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x0004F870 File Offset: 0x0004DA70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 955409, RefRangeEnd = 955410, XrefRangeStart = 955401, XrefRangeEnd = 955409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoteEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x0004F8C8 File Offset: 0x0004DAC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955410, XrefRangeEnd = 955412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Export(ref long absoluteTime, BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoteEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x0004F940 File Offset: 0x0004DB40
		// Note: this type is marked as 'beforefieldinit'.
		static NoteEvent()
		{
			Il2CppClassPointerStore<NoteEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "NoteEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr);
			NoteEvent.NativeFieldInfoPtr_noteNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, "noteNumber");
			NoteEvent.NativeFieldInfoPtr_velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, "velocity");
			NoteEvent.NativeFieldInfoPtr_NoteNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, "NoteNames");
			NoteEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, 100665145);
			NoteEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_MidiCommandCode_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, 100665146);
			NoteEvent.NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, 100665147);
			NoteEvent.NativeMethodInfoPtr_get_NoteNumber_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, 100665148);
			NoteEvent.NativeMethodInfoPtr_set_NoteNumber_Public_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, 100665149);
			NoteEvent.NativeMethodInfoPtr_get_Velocity_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, 100665150);
			NoteEvent.NativeMethodInfoPtr_set_Velocity_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, 100665151);
			NoteEvent.NativeMethodInfoPtr_get_NoteName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, 100665152);
			NoteEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, 100665153);
			NoteEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteEvent>.NativeClassPtr, 100665154);
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x0004CB00 File Offset: 0x0004AD00
		public NoteEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x0004FA74 File Offset: 0x0004DC74
		// (set) Token: 0x0600118E RID: 4494 RVA: 0x0004FA9C File Offset: 0x0004DC9C
		public unsafe int noteNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteEvent.NativeFieldInfoPtr_noteNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteEvent.NativeFieldInfoPtr_noteNumber)) = value;
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x0004FAC0 File Offset: 0x0004DCC0
		// (set) Token: 0x06001190 RID: 4496 RVA: 0x0004FAE8 File Offset: 0x0004DCE8
		public unsafe int velocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteEvent.NativeFieldInfoPtr_velocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteEvent.NativeFieldInfoPtr_velocity)) = value;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x0004FB0C File Offset: 0x0004DD0C
		// (set) Token: 0x06001192 RID: 4498 RVA: 0x0004FB37 File Offset: 0x0004DD37
		public unsafe static Il2CppStringArray NoteNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NoteEvent.NativeFieldInfoPtr_NoteNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NoteEvent.NativeFieldInfoPtr_NoteNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E08 RID: 3592
		private static readonly IntPtr NativeFieldInfoPtr_noteNumber;

		// Token: 0x04000E09 RID: 3593
		private static readonly IntPtr NativeFieldInfoPtr_velocity;

		// Token: 0x04000E0A RID: 3594
		private static readonly IntPtr NativeFieldInfoPtr_NoteNames;

		// Token: 0x04000E0B RID: 3595
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x04000E0C RID: 3596
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_MidiCommandCode_Int32_Int32_0;

		// Token: 0x04000E0D RID: 3597
		private static readonly IntPtr NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0;

		// Token: 0x04000E0E RID: 3598
		private static readonly IntPtr NativeMethodInfoPtr_get_NoteNumber_Public_Virtual_New_get_Int32_0;

		// Token: 0x04000E0F RID: 3599
		private static readonly IntPtr NativeMethodInfoPtr_set_NoteNumber_Public_Virtual_New_set_Void_Int32_0;

		// Token: 0x04000E10 RID: 3600
		private static readonly IntPtr NativeMethodInfoPtr_get_Velocity_Public_get_Int32_0;

		// Token: 0x04000E11 RID: 3601
		private static readonly IntPtr NativeMethodInfoPtr_set_Velocity_Public_set_Void_Int32_0;

		// Token: 0x04000E12 RID: 3602
		private static readonly IntPtr NativeMethodInfoPtr_get_NoteName_Public_get_String_0;

		// Token: 0x04000E13 RID: 3603
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000E14 RID: 3604
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;
	}
}
