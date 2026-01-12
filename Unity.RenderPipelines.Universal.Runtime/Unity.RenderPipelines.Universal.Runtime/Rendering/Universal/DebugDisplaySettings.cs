using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200006F RID: 111
	public class DebugDisplaySettings : Object
	{
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x00023350 File Offset: 0x00021550
		public unsafe static DebugDisplaySettings Instance
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 726476, RefRangeEnd = 726488, XrefRangeStart = 726468, XrefRangeEnd = 726476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_get_Instance_Public_Static_get_DebugDisplaySettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettings>(intPtr3) : null;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x00023398 File Offset: 0x00021598
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x000233F0 File Offset: 0x000215F0
		public unsafe DebugDisplaySettingsCommon CommonSettings
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_get_CommonSettings_Private_get_DebugDisplaySettingsCommon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsCommon>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_set_CommonSettings_Private_set_Void_DebugDisplaySettingsCommon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x0002344C File Offset: 0x0002164C
		// (set) Token: 0x0600073A RID: 1850 RVA: 0x000234A4 File Offset: 0x000216A4
		public unsafe DebugDisplaySettingsMaterial MaterialSettings
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_get_MaterialSettings_Internal_get_DebugDisplaySettingsMaterial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_set_MaterialSettings_Private_set_Void_DebugDisplaySettingsMaterial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x00023500 File Offset: 0x00021700
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x00023558 File Offset: 0x00021758
		public unsafe DebugDisplaySettingsRendering RenderingSettings
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_get_RenderingSettings_Internal_get_DebugDisplaySettingsRendering_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_set_RenderingSettings_Private_set_Void_DebugDisplaySettingsRendering_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x000235B4 File Offset: 0x000217B4
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x0002360C File Offset: 0x0002180C
		public unsafe DebugDisplaySettingsLighting LightingSettings
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_get_LightingSettings_Internal_get_DebugDisplaySettingsLighting_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsLighting>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_set_LightingSettings_Private_set_Void_DebugDisplaySettingsLighting_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00023668 File Offset: 0x00021868
		public unsafe virtual bool AreAnySettingsActive
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 726488, RefRangeEnd = 726494, XrefRangeStart = 726488, XrefRangeEnd = 726488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x000236B8 File Offset: 0x000218B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 726495, RefRangeEnd = 726498, XrefRangeStart = 726494, XrefRangeEnd = 726495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryGetScreenClearColor(ref Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x0002371C File Offset: 0x0002191C
		public unsafe virtual bool IsLightingActive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x0002376C File Offset: 0x0002196C
		public unsafe virtual bool IsPostProcessingAllowed
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 726498, RefRangeEnd = 726502, XrefRangeStart = 726498, XrefRangeEnd = 726498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x000237BC File Offset: 0x000219BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 726505, RefRangeEnd = 726509, XrefRangeStart = 726502, XrefRangeEnd = 726505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TData Add<TData>(TData newData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TData).IsValueType)
				{
					TData tdata = newData;
					intPtr = ((tdata is string) ? IL2CPP.ManagedStringToIl2Cpp(tdata as string) : IL2CPP.Il2CppObjectBaseToPtr(tdata as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref newData;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.MethodInfoStoreGeneric_Add_Private_TData_TData_0<TData>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<TData>(intPtr2, false, true);
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00023860 File Offset: 0x00021A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726509, XrefRangeEnd = 726519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugDisplaySettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x000238AC File Offset: 0x00021AAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 726555, RefRangeEnd = 726558, XrefRangeStart = 726519, XrefRangeEnd = 726555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x000238F0 File Offset: 0x00021AF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 726572, RefRangeEnd = 726574, XrefRangeStart = 726558, XrefRangeEnd = 726572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForEach(Action<IDebugDisplaySettingsData> onExecute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onExecute);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.NativeMethodInfoPtr_ForEach_Internal_Void_Action_1_IDebugDisplaySettingsData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0002394C File Offset: 0x00021B4C
		// Note: this type is marked as 'beforefieldinit'.
		static DebugDisplaySettings()
		{
			Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DebugDisplaySettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr);
			DebugDisplaySettings.NativeFieldInfoPtr_m_Settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, "m_Settings");
			DebugDisplaySettings.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, "s_Instance");
			DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsCommon_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, "<CommonSettings>k__BackingField");
			DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, "<MaterialSettings>k__BackingField");
			DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, "<RenderingSettings>k__BackingField");
			DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsLighting_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, "<LightingSettings>k__BackingField");
			DebugDisplaySettings.NativeMethodInfoPtr_get_Instance_Public_Static_get_DebugDisplaySettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664046);
			DebugDisplaySettings.NativeMethodInfoPtr_get_CommonSettings_Private_get_DebugDisplaySettingsCommon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664047);
			DebugDisplaySettings.NativeMethodInfoPtr_set_CommonSettings_Private_set_Void_DebugDisplaySettingsCommon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664048);
			DebugDisplaySettings.NativeMethodInfoPtr_get_MaterialSettings_Internal_get_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664049);
			DebugDisplaySettings.NativeMethodInfoPtr_set_MaterialSettings_Private_set_Void_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664050);
			DebugDisplaySettings.NativeMethodInfoPtr_get_RenderingSettings_Internal_get_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664051);
			DebugDisplaySettings.NativeMethodInfoPtr_set_RenderingSettings_Private_set_Void_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664052);
			DebugDisplaySettings.NativeMethodInfoPtr_get_LightingSettings_Internal_get_DebugDisplaySettingsLighting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664053);
			DebugDisplaySettings.NativeMethodInfoPtr_set_LightingSettings_Private_set_Void_DebugDisplaySettingsLighting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664054);
			DebugDisplaySettings.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664055);
			DebugDisplaySettings.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664056);
			DebugDisplaySettings.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664057);
			DebugDisplaySettings.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664058);
			DebugDisplaySettings.NativeMethodInfoPtr_Add_Private_TData_TData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664059);
			DebugDisplaySettings.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664060);
			DebugDisplaySettings.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664061);
			DebugDisplaySettings.NativeMethodInfoPtr_ForEach_Internal_Void_Action_1_IDebugDisplaySettingsData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, 100664062);
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DebugDisplaySettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x00023B48 File Offset: 0x00021D48
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x00023B7C File Offset: 0x00021D7C
		public unsafe HashSet<IDebugDisplaySettingsData> m_Settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettings.NativeFieldInfoPtr_m_Settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<IDebugDisplaySettingsData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettings.NativeFieldInfoPtr_m_Settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x00023BA4 File Offset: 0x00021DA4
		// (set) Token: 0x0600074C RID: 1868 RVA: 0x00023BCF File Offset: 0x00021DCF
		public unsafe static Lazy<DebugDisplaySettings> s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettings.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lazy<DebugDisplaySettings>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettings.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x00023BE4 File Offset: 0x00021DE4
		// (set) Token: 0x0600074E RID: 1870 RVA: 0x00023C18 File Offset: 0x00021E18
		public unsafe DebugDisplaySettingsCommon field_Private_DebugDisplaySettingsCommon_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsCommon_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsCommon>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsCommon_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00023C40 File Offset: 0x00021E40
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x00023C74 File Offset: 0x00021E74
		public unsafe DebugDisplaySettingsMaterial field_Private_DebugDisplaySettingsMaterial_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsMaterial_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsMaterial_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x00023C9C File Offset: 0x00021E9C
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x00023CD0 File Offset: 0x00021ED0
		public unsafe DebugDisplaySettingsRendering field_Private_DebugDisplaySettingsRendering_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsRendering_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsRendering_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x00023CF8 File Offset: 0x00021EF8
		// (set) Token: 0x06000754 RID: 1876 RVA: 0x00023D2C File Offset: 0x00021F2C
		public unsafe DebugDisplaySettingsLighting field_Private_DebugDisplaySettingsLighting_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsLighting_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsLighting>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettings.NativeFieldInfoPtr_field_Private_DebugDisplaySettingsLighting_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005B0 RID: 1456
		private static readonly IntPtr NativeFieldInfoPtr_m_Settings;

		// Token: 0x040005B1 RID: 1457
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x040005B2 RID: 1458
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugDisplaySettingsCommon_0;

		// Token: 0x040005B3 RID: 1459
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugDisplaySettingsMaterial_0;

		// Token: 0x040005B4 RID: 1460
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugDisplaySettingsRendering_0;

		// Token: 0x040005B5 RID: 1461
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugDisplaySettingsLighting_0;

		// Token: 0x040005B6 RID: 1462
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_DebugDisplaySettings_0;

		// Token: 0x040005B7 RID: 1463
		private static readonly IntPtr NativeMethodInfoPtr_get_CommonSettings_Private_get_DebugDisplaySettingsCommon_0;

		// Token: 0x040005B8 RID: 1464
		private static readonly IntPtr NativeMethodInfoPtr_set_CommonSettings_Private_set_Void_DebugDisplaySettingsCommon_0;

		// Token: 0x040005B9 RID: 1465
		private static readonly IntPtr NativeMethodInfoPtr_get_MaterialSettings_Internal_get_DebugDisplaySettingsMaterial_0;

		// Token: 0x040005BA RID: 1466
		private static readonly IntPtr NativeMethodInfoPtr_set_MaterialSettings_Private_set_Void_DebugDisplaySettingsMaterial_0;

		// Token: 0x040005BB RID: 1467
		private static readonly IntPtr NativeMethodInfoPtr_get_RenderingSettings_Internal_get_DebugDisplaySettingsRendering_0;

		// Token: 0x040005BC RID: 1468
		private static readonly IntPtr NativeMethodInfoPtr_set_RenderingSettings_Private_set_Void_DebugDisplaySettingsRendering_0;

		// Token: 0x040005BD RID: 1469
		private static readonly IntPtr NativeMethodInfoPtr_get_LightingSettings_Internal_get_DebugDisplaySettingsLighting_0;

		// Token: 0x040005BE RID: 1470
		private static readonly IntPtr NativeMethodInfoPtr_set_LightingSettings_Private_set_Void_DebugDisplaySettingsLighting_0;

		// Token: 0x040005BF RID: 1471
		private static readonly IntPtr NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005C0 RID: 1472
		private static readonly IntPtr NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0;

		// Token: 0x040005C1 RID: 1473
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005C2 RID: 1474
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040005C3 RID: 1475
		private static readonly IntPtr NativeMethodInfoPtr_Add_Private_TData_TData_0;

		// Token: 0x040005C4 RID: 1476
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040005C5 RID: 1477
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;

		// Token: 0x040005C6 RID: 1478
		private static readonly IntPtr NativeMethodInfoPtr_ForEach_Internal_Void_Action_1_IDebugDisplaySettingsData_0;

		// Token: 0x02000070 RID: 112
		[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettings/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x06000755 RID: 1877 RVA: 0x00023D54 File Offset: 0x00021F54
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000756 RID: 1878 RVA: 0x00023DA0 File Offset: 0x00021FA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726456, XrefRangeEnd = 726468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DebugDisplaySettings __cctor_b__31_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__31_0_Internal_DebugDisplaySettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettings>(intPtr3) : null;
			}

			// Token: 0x06000757 RID: 1879 RVA: 0x00023DF8 File Offset: 0x00021FF8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664065);
				DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__31_0_Internal_DebugDisplaySettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664066);
			}

			// Token: 0x06000758 RID: 1880 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002B8 RID: 696
			// (get) Token: 0x06000759 RID: 1881 RVA: 0x00023E60 File Offset: 0x00022060
			// (set) Token: 0x0600075A RID: 1882 RVA: 0x00023E8B File Offset: 0x0002208B
			public unsafe static DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettings.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005C7 RID: 1479
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040005C8 RID: 1480
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040005C9 RID: 1481
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__31_0_Internal_DebugDisplaySettings_0;
		}

		// Token: 0x02000071 RID: 113
		private sealed class MethodInfoStoreGeneric_Add_Private_TData_TData_0<TData>
		{
			// Token: 0x040005CA RID: 1482
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DebugDisplaySettings.NativeMethodInfoPtr_Add_Private_TData_TData_0, Il2CppClassPointerStore<DebugDisplaySettings>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TData>.NativeClassPtr)) }))));
		}
	}
}
