using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.XR
{
	// Token: 0x0200007A RID: 122
	public class XRMeshSubsystemDescriptor : IntegratedSubsystemDescriptor<XRMeshSubsystem>
	{
		// Token: 0x06000249 RID: 585 RVA: 0x00007894 File Offset: 0x00005A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172309, XrefRangeEnd = 1172312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRMeshSubsystemDescriptor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRMeshSubsystemDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRMeshSubsystemDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x000078DF File Offset: 0x00005ADF
		// Note: this type is marked as 'beforefieldinit'.
		static XRMeshSubsystemDescriptor()
		{
			Il2CppClassPointerStore<XRMeshSubsystemDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "XRMeshSubsystemDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRMeshSubsystemDescriptor>.NativeClassPtr);
			XRMeshSubsystemDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRMeshSubsystemDescriptor>.NativeClassPtr, 100663397);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00007918 File Offset: 0x00005B18
		public XRMeshSubsystemDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
