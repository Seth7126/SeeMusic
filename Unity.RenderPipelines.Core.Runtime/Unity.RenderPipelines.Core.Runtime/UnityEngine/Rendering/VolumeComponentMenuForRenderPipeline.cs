using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000163 RID: 355
	public class VolumeComponentMenuForRenderPipeline : VolumeComponentMenu
	{
		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x0005556C File Offset: 0x0005376C
		public unsafe Il2CppReferenceArray<Type> pipelineTypes
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponentMenuForRenderPipeline.NativeMethodInfoPtr_get_pipelineTypes_Public_get_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x000555C4 File Offset: 0x000537C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937502, XrefRangeEnd = 937533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumeComponentMenuForRenderPipeline(string menu, Il2CppReferenceArray<Type> pipelineTypes = null)
		{
			if (pipelineTypes == null)
			{
				pipelineTypes = new Il2CppReferenceArray<Type>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumeComponentMenuForRenderPipeline>.NativeClassPtr));
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(menu);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pipelineTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponentMenuForRenderPipeline.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x00055653 File Offset: 0x00053853
		public VolumeComponentMenuForRenderPipeline(string menu, params Type[] pipelineTypes)
			: this(menu, new Il2CppReferenceArray<Type>(pipelineTypes))
		{
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x00055668 File Offset: 0x00053868
		// Note: this type is marked as 'beforefieldinit'.
		static VolumeComponentMenuForRenderPipeline()
		{
			Il2CppClassPointerStore<VolumeComponentMenuForRenderPipeline>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "VolumeComponentMenuForRenderPipeline");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumeComponentMenuForRenderPipeline>.NativeClassPtr);
			VolumeComponentMenuForRenderPipeline.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeComponentMenuForRenderPipeline>.NativeClassPtr, "<pipelineTypes>k__BackingField");
			VolumeComponentMenuForRenderPipeline.NativeMethodInfoPtr_get_pipelineTypes_Public_get_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponentMenuForRenderPipeline>.NativeClassPtr, 100665168);
			VolumeComponentMenuForRenderPipeline.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponentMenuForRenderPipeline>.NativeClassPtr, 100665169);
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x000556D4 File Offset: 0x000538D4
		public VolumeComponentMenuForRenderPipeline(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001170 RID: 4464 RVA: 0x000556E0 File Offset: 0x000538E0
		// (set) Token: 0x06001171 RID: 4465 RVA: 0x00055714 File Offset: 0x00053914
		public unsafe Il2CppReferenceArray<Type> field_Private_Il2CppReferenceArray_1_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponentMenuForRenderPipeline.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponentMenuForRenderPipeline.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CE1 RID: 3297
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000CE2 RID: 3298
		private static readonly IntPtr NativeMethodInfoPtr_get_pipelineTypes_Public_get_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000CE3 RID: 3299
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Type_0;
	}
}
