using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x0200010A RID: 266
	public class PitchWheelChangeEvent : MidiEvent
	{
		// Token: 0x060011B0 RID: 4528 RVA: 0x00050598 File Offset: 0x0004E798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956384, XrefRangeEnd = 956385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PitchWheelChangeEvent(BinaryReader br)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PitchWheelChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x000505FC File Offset: 0x0004E7FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956385, XrefRangeEnd = 956386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PitchWheelChangeEvent(long absoluteTime, int channel, int pitchWheel)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pitchWheel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PitchWheelChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x00050680 File Offset: 0x0004E880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956386, XrefRangeEnd = 956395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PitchWheelChangeEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x000506D8 File Offset: 0x0004E8D8
		// (set) Token: 0x060011B4 RID: 4532 RVA: 0x00050728 File Offset: 0x0004E928
		public unsafe int Pitch
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PitchWheelChangeEvent.NativeMethodInfoPtr_get_Pitch_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PitchWheelChangeEvent.NativeMethodInfoPtr_set_Pitch_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x0005077C File Offset: 0x0004E97C
		[CallerCount(0)]
		public unsafe override int GetAsShortMessage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PitchWheelChangeEvent.NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x000507D8 File Offset: 0x0004E9D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956395, XrefRangeEnd = 956397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PitchWheelChangeEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x00050850 File Offset: 0x0004EA50
		// Note: this type is marked as 'beforefieldinit'.
		static PitchWheelChangeEvent()
		{
			Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "PitchWheelChangeEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr);
			PitchWheelChangeEvent.NativeFieldInfoPtr_pitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr, "pitch");
			PitchWheelChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr, 100665176);
			PitchWheelChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr, 100665177);
			PitchWheelChangeEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr, 100665178);
			PitchWheelChangeEvent.NativeMethodInfoPtr_get_Pitch_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr, 100665179);
			PitchWheelChangeEvent.NativeMethodInfoPtr_set_Pitch_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr, 100665180);
			PitchWheelChangeEvent.NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr, 100665181);
			PitchWheelChangeEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PitchWheelChangeEvent>.NativeClassPtr, 100665182);
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x0004CB00 File Offset: 0x0004AD00
		public PitchWheelChangeEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x00050920 File Offset: 0x0004EB20
		// (set) Token: 0x060011BA RID: 4538 RVA: 0x00050948 File Offset: 0x0004EB48
		public unsafe int pitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PitchWheelChangeEvent.NativeFieldInfoPtr_pitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PitchWheelChangeEvent.NativeFieldInfoPtr_pitch)) = value;
			}
		}

		// Token: 0x04000E2B RID: 3627
		private static readonly IntPtr NativeFieldInfoPtr_pitch;

		// Token: 0x04000E2C RID: 3628
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x04000E2D RID: 3629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_0;

		// Token: 0x04000E2E RID: 3630
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000E2F RID: 3631
		private static readonly IntPtr NativeMethodInfoPtr_get_Pitch_Public_get_Int32_0;

		// Token: 0x04000E30 RID: 3632
		private static readonly IntPtr NativeMethodInfoPtr_set_Pitch_Public_set_Void_Int32_0;

		// Token: 0x04000E31 RID: 3633
		private static readonly IntPtr NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_Int32_0;

		// Token: 0x04000E32 RID: 3634
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;
	}
}
