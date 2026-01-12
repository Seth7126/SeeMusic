using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000170 RID: 368
	[Serializable]
	public class LayerMaskParameter : VolumeParameter<LayerMask>
	{
		// Token: 0x06001202 RID: 4610 RVA: 0x00058798 File Offset: 0x00056998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938801, XrefRangeEnd = 938804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LayerMaskParameter(LayerMask value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LayerMaskParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerMaskParameter.NativeMethodInfoPtr__ctor_Public_Void_LayerMask_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x00058808 File Offset: 0x00056A08
		// Note: this type is marked as 'beforefieldinit'.
		static LayerMaskParameter()
		{
			Il2CppClassPointerStore<LayerMaskParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "LayerMaskParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayerMaskParameter>.NativeClassPtr);
			LayerMaskParameter.NativeMethodInfoPtr__ctor_Public_Void_LayerMask_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerMaskParameter>.NativeClassPtr, 100665251);
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00058841 File Offset: 0x00056A41
		public LayerMaskParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D4A RID: 3402
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LayerMask_Boolean_0;
	}
}
