using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000115 RID: 277
	[Serializable]
	public sealed class TonemappingModeParameter : VolumeParameter<TonemappingMode>
	{
		// Token: 0x0600103D RID: 4157 RVA: 0x0004A3C0 File Offset: 0x000485C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734269, XrefRangeEnd = 734272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TonemappingModeParameter(TonemappingMode value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TonemappingModeParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TonemappingModeParameter.NativeMethodInfoPtr__ctor_Public_Void_TonemappingMode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x0004A430 File Offset: 0x00048630
		// Note: this type is marked as 'beforefieldinit'.
		static TonemappingModeParameter()
		{
			Il2CppClassPointerStore<TonemappingModeParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "TonemappingModeParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TonemappingModeParameter>.NativeClassPtr);
			TonemappingModeParameter.NativeMethodInfoPtr__ctor_Public_Void_TonemappingMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TonemappingModeParameter>.NativeClassPtr, 100664871);
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x0004A469 File Offset: 0x00048669
		public TonemappingModeParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B9F RID: 2975
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TonemappingMode_Boolean_0;
	}
}
