using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x0200016F RID: 367
	[Serializable]
	public class BoolParameter : VolumeParameter<bool>
	{
		// Token: 0x060011FF RID: 4607 RVA: 0x000586E4 File Offset: 0x000568E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 938798, RefRangeEnd = 938801, XrefRangeStart = 938795, XrefRangeEnd = 938798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BoolParameter(bool value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BoolParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoolParameter.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x00058754 File Offset: 0x00056954
		// Note: this type is marked as 'beforefieldinit'.
		static BoolParameter()
		{
			Il2CppClassPointerStore<BoolParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "BoolParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BoolParameter>.NativeClassPtr);
			BoolParameter.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoolParameter>.NativeClassPtr, 100665250);
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x0005878D File Offset: 0x0005698D
		public BoolParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D49 RID: 3401
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0;
	}
}
