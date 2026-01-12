using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2
{
	// Token: 0x0200002C RID: 44
	public class SoundFontSampleData : Object
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00009DA4 File Offset: 0x00007FA4
		public unsafe int BitsPerSample
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFontSampleData.NativeMethodInfoPtr_get_BitsPerSample_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00009DF4 File Offset: 0x00007FF4
		public unsafe Il2CppStructArray<byte> SampleData
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFontSampleData.NativeMethodInfoPtr_get_SampleData_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00009E4C File Offset: 0x0000804C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125067, RefRangeEnd = 1125068, XrefRangeStart = 1125023, XrefRangeEnd = 1125067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoundFontSampleData(BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoundFontSampleData>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFontSampleData.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00009EB0 File Offset: 0x000080B0
		// Note: this type is marked as 'beforefieldinit'.
		static SoundFontSampleData()
		{
			Il2CppClassPointerStore<SoundFontSampleData>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "SoundFontSampleData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoundFontSampleData>.NativeClassPtr);
			SoundFontSampleData.NativeFieldInfoPtr_samples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontSampleData>.NativeClassPtr, "samples");
			SoundFontSampleData.NativeFieldInfoPtr_bitsPerSample = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontSampleData>.NativeClassPtr, "bitsPerSample");
			SoundFontSampleData.NativeMethodInfoPtr_get_BitsPerSample_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontSampleData>.NativeClassPtr, 100663451);
			SoundFontSampleData.NativeMethodInfoPtr_get_SampleData_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontSampleData>.NativeClassPtr, 100663452);
			SoundFontSampleData.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontSampleData>.NativeClassPtr, 100663453);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000245C File Offset: 0x0000065C
		public SoundFontSampleData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00009F44 File Offset: 0x00008144
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00009F78 File Offset: 0x00008178
		public unsafe Il2CppStructArray<byte> samples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontSampleData.NativeFieldInfoPtr_samples);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontSampleData.NativeFieldInfoPtr_samples), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00009FA0 File Offset: 0x000081A0
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x00009FC8 File Offset: 0x000081C8
		public unsafe int bitsPerSample
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontSampleData.NativeFieldInfoPtr_bitsPerSample);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontSampleData.NativeFieldInfoPtr_bitsPerSample)) = value;
			}
		}

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeFieldInfoPtr_samples;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeFieldInfoPtr_bitsPerSample;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_get_BitsPerSample_Public_get_Int32_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleData_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;
	}
}
