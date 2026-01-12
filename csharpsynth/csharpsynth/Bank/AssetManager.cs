using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace AudioSynthesis.Bank
{
	// Token: 0x02000039 RID: 57
	public class AssetManager : Object
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000B54C File Offset: 0x0000974C
		public unsafe List<PatchAsset> PatchAssetList
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetManager.NativeMethodInfoPtr_get_PatchAssetList_Public_get_List_1_PatchAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<PatchAsset>>(intPtr3) : null;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000B5A4 File Offset: 0x000097A4
		public unsafe List<SampleDataAsset> SampleAssetList
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetManager.NativeMethodInfoPtr_get_SampleAssetList_Public_get_List_1_SampleDataAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<SampleDataAsset>>(intPtr3) : null;
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000B5FC File Offset: 0x000097FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125263, XrefRangeEnd = 1125279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssetManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssetManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000B648 File Offset: 0x00009848
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125287, RefRangeEnd = 1125288, XrefRangeStart = 1125279, XrefRangeEnd = 1125287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PatchAsset FindPatch(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetManager.NativeMethodInfoPtr_FindPatch_Public_PatchAsset_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PatchAsset>(intPtr3) : null;
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000B6B8 File Offset: 0x000098B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125296, RefRangeEnd = 1125297, XrefRangeStart = 1125288, XrefRangeEnd = 1125296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SampleDataAsset FindSample(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetManager.NativeMethodInfoPtr_FindSample_Public_SampleDataAsset_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SampleDataAsset>(intPtr3) : null;
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000B728 File Offset: 0x00009928
		// Note: this type is marked as 'beforefieldinit'.
		static AssetManager()
		{
			Il2CppClassPointerStore<AssetManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank", "AssetManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssetManager>.NativeClassPtr);
			AssetManager.NativeFieldInfoPtr_patchAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssetManager>.NativeClassPtr, "patchAssets");
			AssetManager.NativeFieldInfoPtr_sampleAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssetManager>.NativeClassPtr, "sampleAssets");
			AssetManager.NativeMethodInfoPtr_get_PatchAssetList_Public_get_List_1_PatchAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetManager>.NativeClassPtr, 100663475);
			AssetManager.NativeMethodInfoPtr_get_SampleAssetList_Public_get_List_1_SampleDataAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetManager>.NativeClassPtr, 100663476);
			AssetManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetManager>.NativeClassPtr, 100663477);
			AssetManager.NativeMethodInfoPtr_FindPatch_Public_PatchAsset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetManager>.NativeClassPtr, 100663478);
			AssetManager.NativeMethodInfoPtr_FindSample_Public_SampleDataAsset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetManager>.NativeClassPtr, 100663479);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000245C File Offset: 0x0000065C
		public AssetManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000B7E4 File Offset: 0x000099E4
		// (set) Token: 0x06000255 RID: 597 RVA: 0x0000B818 File Offset: 0x00009A18
		public unsafe List<PatchAsset> patchAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssetManager.NativeFieldInfoPtr_patchAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PatchAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssetManager.NativeFieldInfoPtr_patchAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000B840 File Offset: 0x00009A40
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000B874 File Offset: 0x00009A74
		public unsafe List<SampleDataAsset> sampleAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssetManager.NativeFieldInfoPtr_sampleAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SampleDataAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssetManager.NativeFieldInfoPtr_sampleAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeFieldInfoPtr_patchAssets;

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeFieldInfoPtr_sampleAssets;

		// Token: 0x0400022A RID: 554
		private static readonly IntPtr NativeMethodInfoPtr_get_PatchAssetList_Public_get_List_1_PatchAsset_0;

		// Token: 0x0400022B RID: 555
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleAssetList_Public_get_List_1_SampleDataAsset_0;

		// Token: 0x0400022C RID: 556
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400022D RID: 557
		private static readonly IntPtr NativeMethodInfoPtr_FindPatch_Public_PatchAsset_String_0;

		// Token: 0x0400022E RID: 558
		private static readonly IntPtr NativeMethodInfoPtr_FindSample_Public_SampleDataAsset_String_0;
	}
}
