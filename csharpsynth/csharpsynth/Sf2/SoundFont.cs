using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000029 RID: 41
	public class SoundFont : Object
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00008FE4 File Offset: 0x000071E4
		public unsafe SoundFontInfo Info
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFont.NativeMethodInfoPtr_get_Info_Public_get_SoundFontInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SoundFontInfo>(intPtr3) : null;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000903C File Offset: 0x0000723C
		public unsafe SoundFontSampleData SampleData
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFont.NativeMethodInfoPtr_get_SampleData_Public_get_SoundFontSampleData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SoundFontSampleData>(intPtr3) : null;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00009094 File Offset: 0x00007294
		public unsafe SoundFontPresets Presets
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFont.NativeMethodInfoPtr_get_Presets_Public_get_SoundFontPresets_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SoundFontPresets>(intPtr3) : null;
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000090EC File Offset: 0x000072EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124703, XrefRangeEnd = 1124705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoundFont(Stream stream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoundFont>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFont.NativeMethodInfoPtr__ctor_Public_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00009150 File Offset: 0x00007350
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1124748, RefRangeEnd = 1124750, XrefRangeStart = 1124705, XrefRangeEnd = 1124748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Load(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFont.NativeMethodInfoPtr_Load_Private_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x000091AC File Offset: 0x000073AC
		// Note: this type is marked as 'beforefieldinit'.
		static SoundFont()
		{
			Il2CppClassPointerStore<SoundFont>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "SoundFont");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoundFont>.NativeClassPtr);
			SoundFont.NativeFieldInfoPtr_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFont>.NativeClassPtr, "info");
			SoundFont.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFont>.NativeClassPtr, "data");
			SoundFont.NativeFieldInfoPtr_presets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFont>.NativeClassPtr, "presets");
			SoundFont.NativeMethodInfoPtr_get_Info_Public_get_SoundFontInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFont>.NativeClassPtr, 100663438);
			SoundFont.NativeMethodInfoPtr_get_SampleData_Public_get_SoundFontSampleData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFont>.NativeClassPtr, 100663439);
			SoundFont.NativeMethodInfoPtr_get_Presets_Public_get_SoundFontPresets_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFont>.NativeClassPtr, 100663440);
			SoundFont.NativeMethodInfoPtr__ctor_Public_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFont>.NativeClassPtr, 100663441);
			SoundFont.NativeMethodInfoPtr_Load_Private_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFont>.NativeClassPtr, 100663442);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000245C File Offset: 0x0000065C
		public SoundFont(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000927C File Offset: 0x0000747C
		// (set) Token: 0x060001BC RID: 444 RVA: 0x000092B0 File Offset: 0x000074B0
		public unsafe SoundFontInfo info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFont.NativeFieldInfoPtr_info);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SoundFontInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFont.NativeFieldInfoPtr_info), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060001BD RID: 445 RVA: 0x000092D8 File Offset: 0x000074D8
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000930C File Offset: 0x0000750C
		public unsafe SoundFontSampleData data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFont.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SoundFontSampleData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFont.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00009334 File Offset: 0x00007534
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00009368 File Offset: 0x00007568
		public unsafe SoundFontPresets presets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFont.NativeFieldInfoPtr_presets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SoundFontPresets>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFont.NativeFieldInfoPtr_presets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeFieldInfoPtr_info;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeFieldInfoPtr_presets;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeMethodInfoPtr_get_Info_Public_get_SoundFontInfo_0;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleData_Public_get_SoundFontSampleData_0;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeMethodInfoPtr_get_Presets_Public_get_SoundFontPresets_0;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_0;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeMethodInfoPtr_Load_Private_Void_Stream_0;
	}
}
