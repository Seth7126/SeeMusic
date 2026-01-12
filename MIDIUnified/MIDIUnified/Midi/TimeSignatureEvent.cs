using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x02000110 RID: 272
	public class TimeSignatureEvent : MetaEvent
	{
		// Token: 0x060011F5 RID: 4597 RVA: 0x00051BD0 File Offset: 0x0004FDD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956531, XrefRangeEnd = 956532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSignatureEvent(BinaryReader br, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSignatureEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x00051C48 File Offset: 0x0004FE48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956532, XrefRangeEnd = 956533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSignatureEvent(long absoluteTime, int numerator, int denominator, int ticksInMetronomeClick, int no32ndNotesInQuarterNote)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ticksInMetronomeClick;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref no32ndNotesInQuarterNote;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSignatureEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x00051CF4 File Offset: 0x0004FEF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956533, XrefRangeEnd = 956534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSignatureEvent(int numerator, int denominator, int ticksInMetronomeClick, int no32ndNotesInQuarterNote, long absoluteTime)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numerator;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ticksInMetronomeClick;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref no32ndNotesInQuarterNote;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref absoluteTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSignatureEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060011F8 RID: 4600 RVA: 0x00051DA0 File Offset: 0x0004FFA0
		public unsafe int Numerator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSignatureEvent.NativeMethodInfoPtr_get_Numerator_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00051DF0 File Offset: 0x0004FFF0
		public unsafe int Denominator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSignatureEvent.NativeMethodInfoPtr_get_Denominator_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060011FA RID: 4602 RVA: 0x00051E40 File Offset: 0x00050040
		public unsafe int TicksInMetronomeClick
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSignatureEvent.NativeMethodInfoPtr_get_TicksInMetronomeClick_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x00051E90 File Offset: 0x00050090
		public unsafe int No32ndNotesInQuarterNote
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSignatureEvent.NativeMethodInfoPtr_get_No32ndNotesInQuarterNote_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x00051EE0 File Offset: 0x000500E0
		public unsafe string TimeSignature
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956534, XrefRangeEnd = 956559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSignatureEvent.NativeMethodInfoPtr_get_TimeSignature_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x00051F2C File Offset: 0x0005012C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956559, XrefRangeEnd = 956604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeSignatureEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x00051F84 File Offset: 0x00050184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 956604, XrefRangeEnd = 956607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeSignatureEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x00051FFC File Offset: 0x000501FC
		// Note: this type is marked as 'beforefieldinit'.
		static TimeSignatureEvent()
		{
			Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "TimeSignatureEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr);
			TimeSignatureEvent.NativeFieldInfoPtr_numerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, "numerator");
			TimeSignatureEvent.NativeFieldInfoPtr_denominator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, "denominator");
			TimeSignatureEvent.NativeFieldInfoPtr_ticksInMetronomeClick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, "ticksInMetronomeClick");
			TimeSignatureEvent.NativeFieldInfoPtr_no32ndNotesInQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, "no32ndNotesInQuarterNote");
			TimeSignatureEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, 100665213);
			TimeSignatureEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, 100665214);
			TimeSignatureEvent.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, 100665215);
			TimeSignatureEvent.NativeMethodInfoPtr_get_Numerator_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, 100665216);
			TimeSignatureEvent.NativeMethodInfoPtr_get_Denominator_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, 100665217);
			TimeSignatureEvent.NativeMethodInfoPtr_get_TicksInMetronomeClick_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, 100665218);
			TimeSignatureEvent.NativeMethodInfoPtr_get_No32ndNotesInQuarterNote_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, 100665219);
			TimeSignatureEvent.NativeMethodInfoPtr_get_TimeSignature_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, 100665220);
			TimeSignatureEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, 100665221);
			TimeSignatureEvent.NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSignatureEvent>.NativeClassPtr, 100665222);
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x0004D3A8 File Offset: 0x0004B5A8
		public TimeSignatureEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x00052144 File Offset: 0x00050344
		// (set) Token: 0x06001202 RID: 4610 RVA: 0x0005216C File Offset: 0x0005036C
		public unsafe byte numerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSignatureEvent.NativeFieldInfoPtr_numerator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSignatureEvent.NativeFieldInfoPtr_numerator)) = value;
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x00052190 File Offset: 0x00050390
		// (set) Token: 0x06001204 RID: 4612 RVA: 0x000521B8 File Offset: 0x000503B8
		public unsafe byte denominator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSignatureEvent.NativeFieldInfoPtr_denominator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSignatureEvent.NativeFieldInfoPtr_denominator)) = value;
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x000521DC File Offset: 0x000503DC
		// (set) Token: 0x06001206 RID: 4614 RVA: 0x00052204 File Offset: 0x00050404
		public unsafe byte ticksInMetronomeClick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSignatureEvent.NativeFieldInfoPtr_ticksInMetronomeClick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSignatureEvent.NativeFieldInfoPtr_ticksInMetronomeClick)) = value;
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001207 RID: 4615 RVA: 0x00052228 File Offset: 0x00050428
		// (set) Token: 0x06001208 RID: 4616 RVA: 0x00052250 File Offset: 0x00050450
		public unsafe byte no32ndNotesInQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSignatureEvent.NativeFieldInfoPtr_no32ndNotesInQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSignatureEvent.NativeFieldInfoPtr_no32ndNotesInQuarterNote)) = value;
			}
		}

		// Token: 0x04000E5A RID: 3674
		private static readonly IntPtr NativeFieldInfoPtr_numerator;

		// Token: 0x04000E5B RID: 3675
		private static readonly IntPtr NativeFieldInfoPtr_denominator;

		// Token: 0x04000E5C RID: 3676
		private static readonly IntPtr NativeFieldInfoPtr_ticksInMetronomeClick;

		// Token: 0x04000E5D RID: 3677
		private static readonly IntPtr NativeFieldInfoPtr_no32ndNotesInQuarterNote;

		// Token: 0x04000E5E RID: 3678
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_Int32_0;

		// Token: 0x04000E5F RID: 3679
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000E60 RID: 3680
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int64_0;

		// Token: 0x04000E61 RID: 3681
		private static readonly IntPtr NativeMethodInfoPtr_get_Numerator_Public_get_Int32_0;

		// Token: 0x04000E62 RID: 3682
		private static readonly IntPtr NativeMethodInfoPtr_get_Denominator_Public_get_Int32_0;

		// Token: 0x04000E63 RID: 3683
		private static readonly IntPtr NativeMethodInfoPtr_get_TicksInMetronomeClick_Public_get_Int32_0;

		// Token: 0x04000E64 RID: 3684
		private static readonly IntPtr NativeMethodInfoPtr_get_No32ndNotesInQuarterNote_Public_get_Int32_0;

		// Token: 0x04000E65 RID: 3685
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeSignature_Public_get_String_0;

		// Token: 0x04000E66 RID: 3686
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000E67 RID: 3687
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_Void_byref_Int64_BinaryWriter_0;
	}
}
