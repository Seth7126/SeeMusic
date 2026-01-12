using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x0200018A RID: 394
	[Serializable]
	public class NoInterpVector4Parameter : VolumeParameter<Vector4>
	{
		// Token: 0x060012A9 RID: 4777 RVA: 0x0005B794 File Offset: 0x00059994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938957, XrefRangeEnd = 938960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoInterpVector4Parameter(Vector4 value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoInterpVector4Parameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoInterpVector4Parameter.NativeMethodInfoPtr__ctor_Public_Void_Vector4_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x0005B804 File Offset: 0x00059A04
		// Note: this type is marked as 'beforefieldinit'.
		static NoInterpVector4Parameter()
		{
			Il2CppClassPointerStore<NoInterpVector4Parameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "NoInterpVector4Parameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoInterpVector4Parameter>.NativeClassPtr);
			NoInterpVector4Parameter.NativeMethodInfoPtr__ctor_Public_Void_Vector4_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoInterpVector4Parameter>.NativeClassPtr, 100665314);
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x0005B788 File Offset: 0x00059988
		public NoInterpVector4Parameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DA3 RID: 3491
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector4_Boolean_0;
	}
}
