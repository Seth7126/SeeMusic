using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200011B RID: 283
	public class IPostProcessComponent : Il2CppObjectBase
	{
		// Token: 0x0600106B RID: 4203 RVA: 0x0004AF2C File Offset: 0x0004912C
		[CallerCount(0)]
		public unsafe virtual bool IsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPostProcessComponent.NativeMethodInfoPtr_IsActive_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x0004AF88 File Offset: 0x00049188
		[CallerCount(0)]
		public unsafe virtual bool IsTileCompatible()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPostProcessComponent.NativeMethodInfoPtr_IsTileCompatible_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x0004AFE4 File Offset: 0x000491E4
		// Note: this type is marked as 'beforefieldinit'.
		static IPostProcessComponent()
		{
			Il2CppClassPointerStore<IPostProcessComponent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "IPostProcessComponent");
			IPostProcessComponent.NativeMethodInfoPtr_IsActive_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPostProcessComponent>.NativeClassPtr, 100664886);
			IPostProcessComponent.NativeMethodInfoPtr_IsTileCompatible_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPostProcessComponent>.NativeClassPtr, 100664887);
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x00011722 File Offset: 0x0000F922
		public IPostProcessComponent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000BB7 RID: 2999
		private static readonly IntPtr NativeMethodInfoPtr_IsActive_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000BB8 RID: 3000
		private static readonly IntPtr NativeMethodInfoPtr_IsTileCompatible_Public_Abstract_Virtual_New_Boolean_0;
	}
}
