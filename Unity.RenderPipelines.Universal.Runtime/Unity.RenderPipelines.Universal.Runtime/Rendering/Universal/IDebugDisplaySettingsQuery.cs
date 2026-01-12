using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000AE RID: 174
	public class IDebugDisplaySettingsQuery : Il2CppObjectBase
	{
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x0002F720 File Offset: 0x0002D920
		public unsafe virtual bool AreAnySettingsActive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDebugDisplaySettingsQuery.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x0002F77C File Offset: 0x0002D97C
		public unsafe virtual bool IsPostProcessingAllowed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDebugDisplaySettingsQuery.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x0002F7D8 File Offset: 0x0002D9D8
		public unsafe virtual bool IsLightingActive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDebugDisplaySettingsQuery.NativeMethodInfoPtr_get_IsLightingActive_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0002F834 File Offset: 0x0002DA34
		[CallerCount(0)]
		public unsafe virtual bool TryGetScreenClearColor(ref Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDebugDisplaySettingsQuery.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Abstract_Virtual_New_Boolean_byref_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0002F8A4 File Offset: 0x0002DAA4
		// Note: this type is marked as 'beforefieldinit'.
		static IDebugDisplaySettingsQuery()
		{
			Il2CppClassPointerStore<IDebugDisplaySettingsQuery>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "IDebugDisplaySettingsQuery");
			IDebugDisplaySettingsQuery.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDebugDisplaySettingsQuery>.NativeClassPtr, 100664349);
			IDebugDisplaySettingsQuery.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDebugDisplaySettingsQuery>.NativeClassPtr, 100664350);
			IDebugDisplaySettingsQuery.NativeMethodInfoPtr_get_IsLightingActive_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDebugDisplaySettingsQuery>.NativeClassPtr, 100664351);
			IDebugDisplaySettingsQuery.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Abstract_Virtual_New_Boolean_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDebugDisplaySettingsQuery>.NativeClassPtr, 100664352);
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00011722 File Offset: 0x0000F922
		public IDebugDisplaySettingsQuery(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000790 RID: 1936
		private static readonly IntPtr NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000791 RID: 1937
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000792 RID: 1938
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLightingActive_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000793 RID: 1939
		private static readonly IntPtr NativeMethodInfoPtr_TryGetScreenClearColor_Public_Abstract_Virtual_New_Boolean_byref_Color_0;
	}
}
