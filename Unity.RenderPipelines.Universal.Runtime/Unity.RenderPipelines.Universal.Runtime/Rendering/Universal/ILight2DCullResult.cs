using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000035 RID: 53
	public class ILight2DCullResult : Il2CppObjectBase
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00011590 File Offset: 0x0000F790
		public unsafe virtual List<Light2D> visibleLights
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ILight2DCullResult.NativeMethodInfoPtr_get_visibleLights_Public_Abstract_Virtual_New_get_List_1_Light2D_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Light2D>>(intPtr3) : null;
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x000115F4 File Offset: 0x0000F7F4
		[CallerCount(0)]
		public unsafe virtual LightStats GetLightStatsByLayer(int layer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ILight2DCullResult.NativeMethodInfoPtr_GetLightStatsByLayer_Public_Abstract_Virtual_New_LightStats_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00011664 File Offset: 0x0000F864
		[CallerCount(0)]
		public unsafe virtual bool IsSceneLit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ILight2DCullResult.NativeMethodInfoPtr_IsSceneLit_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000116C0 File Offset: 0x0000F8C0
		// Note: this type is marked as 'beforefieldinit'.
		static ILight2DCullResult()
		{
			Il2CppClassPointerStore<ILight2DCullResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ILight2DCullResult");
			ILight2DCullResult.NativeMethodInfoPtr_get_visibleLights_Public_Abstract_Virtual_New_get_List_1_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ILight2DCullResult>.NativeClassPtr, 100663659);
			ILight2DCullResult.NativeMethodInfoPtr_GetLightStatsByLayer_Public_Abstract_Virtual_New_LightStats_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ILight2DCullResult>.NativeClassPtr, 100663660);
			ILight2DCullResult.NativeMethodInfoPtr_IsSceneLit_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ILight2DCullResult>.NativeClassPtr, 100663661);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00011722 File Offset: 0x0000F922
		public ILight2DCullResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeMethodInfoPtr_get_visibleLights_Public_Abstract_Virtual_New_get_List_1_Light2D_0;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeMethodInfoPtr_GetLightStatsByLayer_Public_Abstract_Virtual_New_LightStats_Int32_0;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr_IsSceneLit_Public_Abstract_Virtual_New_Boolean_0;
	}
}
