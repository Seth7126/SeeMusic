using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x0200017A RID: 378
	[Serializable]
	public class NoInterpFloatParameter : VolumeParameter<float>
	{
		// Token: 0x0600123E RID: 4670 RVA: 0x000598D4 File Offset: 0x00057AD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938831, XrefRangeEnd = 938834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoInterpFloatParameter(float value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoInterpFloatParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoInterpFloatParameter.NativeMethodInfoPtr__ctor_Public_Void_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x00059944 File Offset: 0x00057B44
		// Note: this type is marked as 'beforefieldinit'.
		static NoInterpFloatParameter()
		{
			Il2CppClassPointerStore<NoInterpFloatParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "NoInterpFloatParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoInterpFloatParameter>.NativeClassPtr);
			NoInterpFloatParameter.NativeMethodInfoPtr__ctor_Public_Void_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoInterpFloatParameter>.NativeClassPtr, 100665275);
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x000598C8 File Offset: 0x00057AC8
		public NoInterpFloatParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D6A RID: 3434
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Boolean_0;
	}
}
