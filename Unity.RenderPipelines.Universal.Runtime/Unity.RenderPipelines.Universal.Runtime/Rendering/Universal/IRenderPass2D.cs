using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200003C RID: 60
	public class IRenderPass2D : Il2CppObjectBase
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00012848 File Offset: 0x00010A48
		public unsafe virtual Renderer2DData rendererData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderPass2D.NativeMethodInfoPtr_get_rendererData_Public_Abstract_Virtual_New_get_Renderer2DData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Renderer2DData>(intPtr3) : null;
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x000128A9 File Offset: 0x00010AA9
		// Note: this type is marked as 'beforefieldinit'.
		static IRenderPass2D()
		{
			Il2CppClassPointerStore<IRenderPass2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "IRenderPass2D");
			IRenderPass2D.NativeMethodInfoPtr_get_rendererData_Public_Abstract_Virtual_New_get_Renderer2DData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderPass2D>.NativeClassPtr, 100663693);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00011722 File Offset: 0x0000F922
		public IRenderPass2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeMethodInfoPtr_get_rendererData_Public_Abstract_Virtual_New_get_Renderer2DData_0;
	}
}
