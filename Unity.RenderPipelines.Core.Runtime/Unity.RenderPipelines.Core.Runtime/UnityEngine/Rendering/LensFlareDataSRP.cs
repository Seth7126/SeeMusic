using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x0200010A RID: 266
	[Serializable]
	public sealed class LensFlareDataSRP : ScriptableObject
	{
		// Token: 0x06000CC5 RID: 3269 RVA: 0x0003CAD0 File Offset: 0x0003ACD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932149, XrefRangeEnd = 932151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LensFlareDataSRP()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LensFlareDataSRP>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataSRP.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0003CB1C File Offset: 0x0003AD1C
		// Note: this type is marked as 'beforefieldinit'.
		static LensFlareDataSRP()
		{
			Il2CppClassPointerStore<LensFlareDataSRP>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "LensFlareDataSRP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LensFlareDataSRP>.NativeClassPtr);
			LensFlareDataSRP.NativeFieldInfoPtr_elements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataSRP>.NativeClassPtr, "elements");
			LensFlareDataSRP.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataSRP>.NativeClassPtr, 100664592);
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0000C200 File Offset: 0x0000A400
		public LensFlareDataSRP(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0003CB74 File Offset: 0x0003AD74
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x0003CBA8 File Offset: 0x0003ADA8
		public unsafe Il2CppReferenceArray<LensFlareDataElementSRP> elements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataSRP.NativeFieldInfoPtr_elements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<LensFlareDataElementSRP>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataSRP.NativeFieldInfoPtr_elements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000944 RID: 2372
		private static readonly IntPtr NativeFieldInfoPtr_elements;

		// Token: 0x04000945 RID: 2373
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
