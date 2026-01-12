using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001AA RID: 426
	public class SortPrePunctualLight : Object
	{
		// Token: 0x06001B57 RID: 6999 RVA: 0x00076C9C File Offset: 0x00074E9C
		[CallerCount(0)]
		public unsafe virtual int Compare(DeferredTiler.PrePunctualLight a, DeferredTiler.PrePunctualLight b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortPrePunctualLight.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_PrePunctualLight_PrePunctualLight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x00076D14 File Offset: 0x00074F14
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortPrePunctualLight()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortPrePunctualLight>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortPrePunctualLight.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x00076D60 File Offset: 0x00074F60
		// Note: this type is marked as 'beforefieldinit'.
		static SortPrePunctualLight()
		{
			Il2CppClassPointerStore<SortPrePunctualLight>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "SortPrePunctualLight");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortPrePunctualLight>.NativeClassPtr);
			SortPrePunctualLight.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_PrePunctualLight_PrePunctualLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortPrePunctualLight>.NativeClassPtr, 100665679);
			SortPrePunctualLight.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortPrePunctualLight>.NativeClassPtr, 100665680);
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public SortPrePunctualLight(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001353 RID: 4947
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_PrePunctualLight_PrePunctualLight_0;

		// Token: 0x04001354 RID: 4948
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
