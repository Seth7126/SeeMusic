using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x0200010C RID: 268
	public class SmpteOffsetEvent : MetaEvent
	{
		// Token: 0x060011C5 RID: 4549 RVA: 0x00050CF8 File Offset: 0x0004EEF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956427, XrefRangeEnd = 956428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SmpteOffsetEvent(BinaryReader br, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmpteOffsetEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x00050D70 File Offset: 0x0004EF70
		public unsafe int Hours
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmpteOffsetEvent.NativeMethodInfoPtr_get_Hours_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060011C7 RID: 4551 RVA: 0x00050DC0 File Offset: 0x0004EFC0
		public unsafe int Minutes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmpteOffsetEvent.NativeMethodInfoPtr_get_Minutes_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x00050E10 File Offset: 0x0004F010
		public unsafe int Seconds
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmpteOffsetEvent.NativeMethodInfoPtr_get_Seconds_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060011C9 RID: 4553 RVA: 0x00050E60 File Offset: 0x0004F060
		public unsafe int Frames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmpteOffsetEvent.NativeMethodInfoPtr_get_Frames_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x00050EB0 File Offset: 0x0004F0B0
		public unsafe int SubFrames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmpteOffsetEvent.NativeMethodInfoPtr_get_SubFrames_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x00050F00 File Offset: 0x0004F100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956428, XrefRangeEnd = 956458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmpteOffsetEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x00050F58 File Offset: 0x0004F158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956458, XrefRangeEnd = 956461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmpteOffsetEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x00050FD0 File Offset: 0x0004F1D0
		// Note: this type is marked as 'beforefieldinit'.
		static SmpteOffsetEvent()
		{
			Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "SmpteOffsetEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr);
			SmpteOffsetEvent.NativeFieldInfoPtr_hours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, "hours");
			SmpteOffsetEvent.NativeFieldInfoPtr_minutes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, "minutes");
			SmpteOffsetEvent.NativeFieldInfoPtr_seconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, "seconds");
			SmpteOffsetEvent.NativeFieldInfoPtr_frames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, "frames");
			SmpteOffsetEvent.NativeFieldInfoPtr_subFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, "subFrames");
			SmpteOffsetEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, 100665189);
			SmpteOffsetEvent.NativeMethodInfoPtr_get_Hours_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, 100665190);
			SmpteOffsetEvent.NativeMethodInfoPtr_get_Minutes_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, 100665191);
			SmpteOffsetEvent.NativeMethodInfoPtr_get_Seconds_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, 100665192);
			SmpteOffsetEvent.NativeMethodInfoPtr_get_Frames_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, 100665193);
			SmpteOffsetEvent.NativeMethodInfoPtr_get_SubFrames_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, 100665194);
			SmpteOffsetEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, 100665195);
			SmpteOffsetEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmpteOffsetEvent>.NativeClassPtr, 100665196);
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x0004D3A8 File Offset: 0x0004B5A8
		public SmpteOffsetEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060011CF RID: 4559 RVA: 0x00051104 File Offset: 0x0004F304
		// (set) Token: 0x060011D0 RID: 4560 RVA: 0x0005112C File Offset: 0x0004F32C
		public unsafe byte hours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmpteOffsetEvent.NativeFieldInfoPtr_hours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmpteOffsetEvent.NativeFieldInfoPtr_hours)) = value;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x00051150 File Offset: 0x0004F350
		// (set) Token: 0x060011D2 RID: 4562 RVA: 0x00051178 File Offset: 0x0004F378
		public unsafe byte minutes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmpteOffsetEvent.NativeFieldInfoPtr_minutes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmpteOffsetEvent.NativeFieldInfoPtr_minutes)) = value;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x0005119C File Offset: 0x0004F39C
		// (set) Token: 0x060011D4 RID: 4564 RVA: 0x000511C4 File Offset: 0x0004F3C4
		public unsafe byte seconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmpteOffsetEvent.NativeFieldInfoPtr_seconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmpteOffsetEvent.NativeFieldInfoPtr_seconds)) = value;
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x000511E8 File Offset: 0x0004F3E8
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x00051210 File Offset: 0x0004F410
		public unsafe byte frames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmpteOffsetEvent.NativeFieldInfoPtr_frames);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmpteOffsetEvent.NativeFieldInfoPtr_frames)) = value;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x00051234 File Offset: 0x0004F434
		// (set) Token: 0x060011D8 RID: 4568 RVA: 0x0005125C File Offset: 0x0004F45C
		public unsafe byte subFrames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmpteOffsetEvent.NativeFieldInfoPtr_subFrames);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmpteOffsetEvent.NativeFieldInfoPtr_subFrames)) = value;
			}
		}

		// Token: 0x04000E3A RID: 3642
		private static readonly IntPtr NativeFieldInfoPtr_hours;

		// Token: 0x04000E3B RID: 3643
		private static readonly IntPtr NativeFieldInfoPtr_minutes;

		// Token: 0x04000E3C RID: 3644
		private static readonly IntPtr NativeFieldInfoPtr_seconds;

		// Token: 0x04000E3D RID: 3645
		private static readonly IntPtr NativeFieldInfoPtr_frames;

		// Token: 0x04000E3E RID: 3646
		private static readonly IntPtr NativeFieldInfoPtr_subFrames;

		// Token: 0x04000E3F RID: 3647
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0;

		// Token: 0x04000E40 RID: 3648
		private static readonly IntPtr NativeMethodInfoPtr_get_Hours_Public_get_Int32_0;

		// Token: 0x04000E41 RID: 3649
		private static readonly IntPtr NativeMethodInfoPtr_get_Minutes_Public_get_Int32_0;

		// Token: 0x04000E42 RID: 3650
		private static readonly IntPtr NativeMethodInfoPtr_get_Seconds_Public_get_Int32_0;

		// Token: 0x04000E43 RID: 3651
		private static readonly IntPtr NativeMethodInfoPtr_get_Frames_Public_get_Int32_0;

		// Token: 0x04000E44 RID: 3652
		private static readonly IntPtr NativeMethodInfoPtr_get_SubFrames_Public_get_Int32_0;

		// Token: 0x04000E45 RID: 3653
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000E46 RID: 3654
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;
	}
}
