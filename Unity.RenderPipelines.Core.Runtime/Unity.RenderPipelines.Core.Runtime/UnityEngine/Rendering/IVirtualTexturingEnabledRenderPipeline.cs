using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Rendering
{
	// Token: 0x020000AF RID: 175
	public class IVirtualTexturingEnabledRenderPipeline : Il2CppObjectBase
	{
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x000285C0 File Offset: 0x000267C0
		public unsafe virtual bool virtualTexturingEnabled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVirtualTexturingEnabledRenderPipeline.NativeMethodInfoPtr_get_virtualTexturingEnabled_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0002861B File Offset: 0x0002681B
		// Note: this type is marked as 'beforefieldinit'.
		static IVirtualTexturingEnabledRenderPipeline()
		{
			Il2CppClassPointerStore<IVirtualTexturingEnabledRenderPipeline>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "IVirtualTexturingEnabledRenderPipeline");
			IVirtualTexturingEnabledRenderPipeline.NativeMethodInfoPtr_get_virtualTexturingEnabled_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVirtualTexturingEnabledRenderPipeline>.NativeClassPtr, 100664117);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x000252AE File Offset: 0x000234AE
		public IVirtualTexturingEnabledRenderPipeline(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000635 RID: 1589
		private static readonly IntPtr NativeMethodInfoPtr_get_virtualTexturingEnabled_Public_Abstract_Virtual_New_get_Boolean_0;
	}
}
