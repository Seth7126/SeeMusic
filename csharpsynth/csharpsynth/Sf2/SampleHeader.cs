using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000027 RID: 39
	public class SampleHeader : Object
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000862C File Offset: 0x0000682C
		public unsafe string Name
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleHeader.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00008678 File Offset: 0x00006878
		public unsafe int Start
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleHeader.NativeMethodInfoPtr_get_Start_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600018F RID: 399 RVA: 0x000086C8 File Offset: 0x000068C8
		public unsafe int End
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleHeader.NativeMethodInfoPtr_get_End_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00008718 File Offset: 0x00006918
		public unsafe int StartLoop
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleHeader.NativeMethodInfoPtr_get_StartLoop_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00008768 File Offset: 0x00006968
		public unsafe int EndLoop
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleHeader.NativeMethodInfoPtr_get_EndLoop_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000192 RID: 402 RVA: 0x000087B8 File Offset: 0x000069B8
		public unsafe int SampleRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleHeader.NativeMethodInfoPtr_get_SampleRate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00008808 File Offset: 0x00006A08
		public unsafe byte RootKey
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleHeader.NativeMethodInfoPtr_get_RootKey_Public_get_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00008858 File Offset: 0x00006A58
		public unsafe short Tune
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleHeader.NativeMethodInfoPtr_get_Tune_Public_get_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000088A8 File Offset: 0x00006AA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1124693, RefRangeEnd = 1124695, XrefRangeStart = 1124690, XrefRangeEnd = 1124693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SampleHeader(BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleHeader.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000890C File Offset: 0x00006B0C
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SampleHeader.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00008964 File Offset: 0x00006B64
		// Note: this type is marked as 'beforefieldinit'.
		static SampleHeader()
		{
			Il2CppClassPointerStore<SampleHeader>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "SampleHeader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr);
			SampleHeader.NativeFieldInfoPtr_sampleName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, "sampleName");
			SampleHeader.NativeFieldInfoPtr_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, "start");
			SampleHeader.NativeFieldInfoPtr_end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, "end");
			SampleHeader.NativeFieldInfoPtr_startLoop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, "startLoop");
			SampleHeader.NativeFieldInfoPtr_endLoop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, "endLoop");
			SampleHeader.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, "sampleRate");
			SampleHeader.NativeFieldInfoPtr_originalPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, "originalPitch");
			SampleHeader.NativeFieldInfoPtr_pitchCorrection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, "pitchCorrection");
			SampleHeader.NativeFieldInfoPtr_sampleLink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, "sampleLink");
			SampleHeader.NativeFieldInfoPtr_soundFontSampleLink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, "soundFontSampleLink");
			SampleHeader.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, 100663425);
			SampleHeader.NativeMethodInfoPtr_get_Start_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, 100663426);
			SampleHeader.NativeMethodInfoPtr_get_End_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, 100663427);
			SampleHeader.NativeMethodInfoPtr_get_StartLoop_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, 100663428);
			SampleHeader.NativeMethodInfoPtr_get_EndLoop_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, 100663429);
			SampleHeader.NativeMethodInfoPtr_get_SampleRate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, 100663430);
			SampleHeader.NativeMethodInfoPtr_get_RootKey_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, 100663431);
			SampleHeader.NativeMethodInfoPtr_get_Tune_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, 100663432);
			SampleHeader.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, 100663433);
			SampleHeader.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeader>.NativeClassPtr, 100663434);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000245C File Offset: 0x0000065C
		public SampleHeader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00008B24 File Offset: 0x00006D24
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00008B4D File Offset: 0x00006D4D
		public unsafe string sampleName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_sampleName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_sampleName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00008B74 File Offset: 0x00006D74
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00008B9C File Offset: 0x00006D9C
		public unsafe uint start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_start)) = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00008BC0 File Offset: 0x00006DC0
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00008BE8 File Offset: 0x00006DE8
		public unsafe uint end
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_end);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_end)) = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00008C0C File Offset: 0x00006E0C
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00008C34 File Offset: 0x00006E34
		public unsafe uint startLoop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_startLoop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_startLoop)) = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00008C58 File Offset: 0x00006E58
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00008C80 File Offset: 0x00006E80
		public unsafe uint endLoop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_endLoop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_endLoop)) = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00008CA4 File Offset: 0x00006EA4
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00008CCC File Offset: 0x00006ECC
		public unsafe uint sampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_sampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_sampleRate)) = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00008CF0 File Offset: 0x00006EF0
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00008D18 File Offset: 0x00006F18
		public unsafe byte originalPitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_originalPitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_originalPitch)) = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00008D3C File Offset: 0x00006F3C
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00008D64 File Offset: 0x00006F64
		public unsafe sbyte pitchCorrection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_pitchCorrection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_pitchCorrection)) = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00008D88 File Offset: 0x00006F88
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00008DB0 File Offset: 0x00006FB0
		public unsafe ushort sampleLink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_sampleLink);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_sampleLink)) = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00008DD4 File Offset: 0x00006FD4
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00008DFC File Offset: 0x00006FFC
		public unsafe SFSampleLink soundFontSampleLink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_soundFontSampleLink);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeader.NativeFieldInfoPtr_soundFontSampleLink)) = value;
			}
		}

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeFieldInfoPtr_sampleName;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeFieldInfoPtr_start;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeFieldInfoPtr_end;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeFieldInfoPtr_startLoop;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeFieldInfoPtr_endLoop;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeFieldInfoPtr_originalPitch;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeFieldInfoPtr_pitchCorrection;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeFieldInfoPtr_sampleLink;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeFieldInfoPtr_soundFontSampleLink;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr_get_Start_Public_get_Int32_0;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_get_End_Public_get_Int32_0;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_get_StartLoop_Public_get_Int32_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_get_EndLoop_Public_get_Int32_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleRate_Public_get_Int32_0;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr_get_RootKey_Public_get_Byte_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_get_Tune_Public_get_Int16_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
