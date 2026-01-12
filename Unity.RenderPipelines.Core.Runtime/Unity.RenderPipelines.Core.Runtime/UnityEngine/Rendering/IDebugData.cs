using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000CC RID: 204
	public class IDebugData : Il2CppObjectBase
	{
		// Token: 0x060009DC RID: 2524 RVA: 0x0002F6B4 File Offset: 0x0002D8B4
		[CallerCount(0)]
		public unsafe virtual Action GetReset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDebugData.NativeMethodInfoPtr_GetReset_Public_Abstract_Virtual_New_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action>(intPtr3) : null;
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0002F715 File Offset: 0x0002D915
		// Note: this type is marked as 'beforefieldinit'.
		static IDebugData()
		{
			Il2CppClassPointerStore<IDebugData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "IDebugData");
			IDebugData.NativeMethodInfoPtr_GetReset_Public_Abstract_Virtual_New_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDebugData>.NativeClassPtr, 100664289);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x000252AE File Offset: 0x000234AE
		public IDebugData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000735 RID: 1845
		private static readonly IntPtr NativeMethodInfoPtr_GetReset_Public_Abstract_Virtual_New_Action_0;
	}
}
