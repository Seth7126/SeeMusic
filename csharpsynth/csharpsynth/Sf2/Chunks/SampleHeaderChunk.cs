using System;
using AudioSynthesis.Util.Riff;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2.Chunks
{
	// Token: 0x02000034 RID: 52
	public class SampleHeaderChunk : Chunk
	{
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000AFB0 File Offset: 0x000091B0
		public unsafe Il2CppReferenceArray<SampleHeader> SampleHeaders
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleHeaderChunk.NativeMethodInfoPtr_get_SampleHeaders_Public_get_Il2CppReferenceArray_1_SampleHeader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SampleHeader>>(intPtr3) : null;
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000B008 File Offset: 0x00009208
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125226, RefRangeEnd = 1125227, XrefRangeStart = 1125200, XrefRangeEnd = 1125226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SampleHeaderChunk(string id, int size, BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SampleHeaderChunk>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleHeaderChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000B098 File Offset: 0x00009298
		// Note: this type is marked as 'beforefieldinit'.
		static SampleHeaderChunk()
		{
			Il2CppClassPointerStore<SampleHeaderChunk>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2.Chunks", "SampleHeaderChunk");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SampleHeaderChunk>.NativeClassPtr);
			SampleHeaderChunk.NativeFieldInfoPtr_sampleHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleHeaderChunk>.NativeClassPtr, "sampleHeaders");
			SampleHeaderChunk.NativeMethodInfoPtr_get_SampleHeaders_Public_get_Il2CppReferenceArray_1_SampleHeader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeaderChunk>.NativeClassPtr, 100663470);
			SampleHeaderChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleHeaderChunk>.NativeClassPtr, 100663471);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000353C File Offset: 0x0000173C
		public SampleHeaderChunk(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000B104 File Offset: 0x00009304
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0000B138 File Offset: 0x00009338
		public unsafe Il2CppReferenceArray<SampleHeader> sampleHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeaderChunk.NativeFieldInfoPtr_sampleHeaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SampleHeader>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleHeaderChunk.NativeFieldInfoPtr_sampleHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeFieldInfoPtr_sampleHeaders;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleHeaders_Public_get_Il2CppReferenceArray_1_SampleHeader_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0;
	}
}
