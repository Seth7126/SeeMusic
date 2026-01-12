using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace NatML.Features
{
	// Token: 0x02000029 RID: 41
	public class IMLCloudFeature : Il2CppObjectBase
	{
		// Token: 0x060001CF RID: 463 RVA: 0x0000A40C File Offset: 0x0000860C
		[CallerCount(0)]
		public unsafe virtual MLCloudFeature Create(MLFeatureType featureType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(featureType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMLCloudFeature.NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_MLCloudFeature_MLFeatureType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MLCloudFeature(intPtr);
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000A479 File Offset: 0x00008679
		// Note: this type is marked as 'beforefieldinit'.
		static IMLCloudFeature()
		{
			Il2CppClassPointerStore<IMLCloudFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Features", "IMLCloudFeature");
			IMLCloudFeature.NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_MLCloudFeature_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMLCloudFeature>.NativeClassPtr, 100663473);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00002501 File Offset: 0x00000701
		public IMLCloudFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_MLCloudFeature_MLFeatureType_0;
	}
}
