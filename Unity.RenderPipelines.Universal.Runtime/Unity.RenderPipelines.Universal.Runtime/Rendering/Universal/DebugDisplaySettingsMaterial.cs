using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200007E RID: 126
	public class DebugDisplaySettingsMaterial : Object
	{
		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x000255A0 File Offset: 0x000237A0
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x000255F0 File Offset: 0x000237F0
		public unsafe DebugDisplaySettingsMaterial.AlbedoDebugValidationPreset albedoDebugValidationPreset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_albedoDebugValidationPreset_Internal_get_AlbedoDebugValidationPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_set_albedoDebugValidationPreset_Internal_set_Void_AlbedoDebugValidationPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00025644 File Offset: 0x00023844
		// (set) Token: 0x060007BB RID: 1979 RVA: 0x00025694 File Offset: 0x00023894
		public unsafe float AlbedoHueTolerance
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_AlbedoHueTolerance_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 727815, RefRangeEnd = 727816, XrefRangeStart = 727815, XrefRangeEnd = 727815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_set_AlbedoHueTolerance_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x000256E8 File Offset: 0x000238E8
		// (set) Token: 0x060007BD RID: 1981 RVA: 0x00025738 File Offset: 0x00023938
		public unsafe float AlbedoSaturationTolerance
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_AlbedoSaturationTolerance_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 727816, RefRangeEnd = 727817, XrefRangeStart = 727816, XrefRangeEnd = 727816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_set_AlbedoSaturationTolerance_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x0002578C File Offset: 0x0002398C
		// (set) Token: 0x060007BF RID: 1983 RVA: 0x000257DC File Offset: 0x000239DC
		public unsafe DebugMaterialMode DebugMaterialModeData
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_DebugMaterialModeData_Internal_get_DebugMaterialMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_set_DebugMaterialModeData_Private_set_Void_DebugMaterialMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x00025830 File Offset: 0x00023A30
		// (set) Token: 0x060007C1 RID: 1985 RVA: 0x00025880 File Offset: 0x00023A80
		public unsafe DebugVertexAttributeMode DebugVertexAttributeIndexData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_DebugVertexAttributeIndexData_Internal_get_DebugVertexAttributeMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_set_DebugVertexAttributeIndexData_Private_set_Void_DebugVertexAttributeMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x000258D4 File Offset: 0x00023AD4
		public unsafe virtual bool AreAnySettingsActive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00025924 File Offset: 0x00023B24
		public unsafe virtual bool IsPostProcessingAllowed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x00025974 File Offset: 0x00023B74
		public unsafe virtual bool IsLightingActive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x000259C4 File Offset: 0x00023BC4
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryGetScreenClearColor(ref Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x00025A28 File Offset: 0x00023C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727817, XrefRangeEnd = 727821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDebugDisplaySettingsPanelDisposable>(intPtr3) : null;
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00025A80 File Offset: 0x00023C80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 727894, RefRangeEnd = 727895, XrefRangeStart = 727821, XrefRangeEnd = 727894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugDisplaySettingsMaterial()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00025ACC File Offset: 0x00023CCC
		// Note: this type is marked as 'beforefieldinit'.
		static DebugDisplaySettingsMaterial()
		{
			Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DebugDisplaySettingsMaterial");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr);
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoDebugValidationPresetData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "m_AlbedoDebugValidationPresetData");
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoDebugValidationPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "m_AlbedoDebugValidationPreset");
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_AlbedoMinLuminance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "AlbedoMinLuminance");
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_AlbedoMaxLuminance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "AlbedoMaxLuminance");
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoHueTolerance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "m_AlbedoHueTolerance");
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoSaturationTolerance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "m_AlbedoSaturationTolerance");
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_AlbedoCompareColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "AlbedoCompareColor");
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_MetallicMinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "MetallicMinValue");
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_MetallicMaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "MetallicMaxValue");
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_MaterialValidationMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "MaterialValidationMode");
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_field_Private_DebugMaterialMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "<DebugMaterialModeData>k__BackingField");
			DebugDisplaySettingsMaterial.NativeFieldInfoPtr_field_Private_DebugVertexAttributeMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "<DebugVertexAttributeIndexData>k__BackingField");
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_albedoDebugValidationPreset_Internal_get_AlbedoDebugValidationPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664109);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_set_albedoDebugValidationPreset_Internal_set_Void_AlbedoDebugValidationPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664110);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_AlbedoHueTolerance_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664111);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_set_AlbedoHueTolerance_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664112);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_AlbedoSaturationTolerance_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664113);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_set_AlbedoSaturationTolerance_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664114);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_DebugMaterialModeData_Internal_get_DebugMaterialMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664115);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_set_DebugMaterialModeData_Private_set_Void_DebugMaterialMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664116);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_DebugVertexAttributeIndexData_Internal_get_DebugVertexAttributeMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664117);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_set_DebugVertexAttributeIndexData_Private_set_Void_DebugVertexAttributeMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664118);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664119);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664120);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664121);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664122);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664123);
			DebugDisplaySettingsMaterial.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, 100664124);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DebugDisplaySettingsMaterial(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x00025D2C File Offset: 0x00023F2C
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x00025D60 File Offset: 0x00023F60
		public unsafe Il2CppReferenceArray<DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData> m_AlbedoDebugValidationPresetData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoDebugValidationPresetData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoDebugValidationPresetData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x00025D88 File Offset: 0x00023F88
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x00025DB0 File Offset: 0x00023FB0
		public unsafe DebugDisplaySettingsMaterial.AlbedoDebugValidationPreset m_AlbedoDebugValidationPreset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoDebugValidationPreset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoDebugValidationPreset)) = value;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x00025DD4 File Offset: 0x00023FD4
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x00025DFC File Offset: 0x00023FFC
		public unsafe float AlbedoMinLuminance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_AlbedoMinLuminance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_AlbedoMinLuminance)) = value;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x00025E20 File Offset: 0x00024020
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x00025E48 File Offset: 0x00024048
		public unsafe float AlbedoMaxLuminance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_AlbedoMaxLuminance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_AlbedoMaxLuminance)) = value;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00025E6C File Offset: 0x0002406C
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x00025E94 File Offset: 0x00024094
		public unsafe float m_AlbedoHueTolerance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoHueTolerance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoHueTolerance)) = value;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00025EB8 File Offset: 0x000240B8
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x00025EE0 File Offset: 0x000240E0
		public unsafe float m_AlbedoSaturationTolerance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoSaturationTolerance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_m_AlbedoSaturationTolerance)) = value;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x00025F04 File Offset: 0x00024104
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x00025F2C File Offset: 0x0002412C
		public unsafe Color AlbedoCompareColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_AlbedoCompareColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_AlbedoCompareColor)) = value;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x00025F50 File Offset: 0x00024150
		// (set) Token: 0x060007D9 RID: 2009 RVA: 0x00025F78 File Offset: 0x00024178
		public unsafe float MetallicMinValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_MetallicMinValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_MetallicMinValue)) = value;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x00025F9C File Offset: 0x0002419C
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x00025FC4 File Offset: 0x000241C4
		public unsafe float MetallicMaxValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_MetallicMaxValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_MetallicMaxValue)) = value;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x00025FE8 File Offset: 0x000241E8
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x00026010 File Offset: 0x00024210
		public unsafe DebugMaterialValidationMode MaterialValidationMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_MaterialValidationMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_MaterialValidationMode)) = value;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x00026034 File Offset: 0x00024234
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x0002605C File Offset: 0x0002425C
		public unsafe DebugMaterialMode field_Private_DebugMaterialMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_field_Private_DebugMaterialMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_field_Private_DebugMaterialMode_0)) = value;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00026080 File Offset: 0x00024280
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x000260A8 File Offset: 0x000242A8
		public unsafe DebugVertexAttributeMode field_Private_DebugVertexAttributeMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_field_Private_DebugVertexAttributeMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.NativeFieldInfoPtr_field_Private_DebugVertexAttributeMode_0)) = value;
			}
		}

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeFieldInfoPtr_m_AlbedoDebugValidationPresetData;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeFieldInfoPtr_m_AlbedoDebugValidationPreset;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeFieldInfoPtr_AlbedoMinLuminance;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeFieldInfoPtr_AlbedoMaxLuminance;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeFieldInfoPtr_m_AlbedoHueTolerance;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeFieldInfoPtr_m_AlbedoSaturationTolerance;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeFieldInfoPtr_AlbedoCompareColor;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeFieldInfoPtr_MetallicMinValue;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeFieldInfoPtr_MetallicMaxValue;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeFieldInfoPtr_MaterialValidationMode;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugMaterialMode_0;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugVertexAttributeMode_0;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeMethodInfoPtr_get_albedoDebugValidationPreset_Internal_get_AlbedoDebugValidationPreset_0;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeMethodInfoPtr_set_albedoDebugValidationPreset_Internal_set_Void_AlbedoDebugValidationPreset_0;

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeMethodInfoPtr_get_AlbedoHueTolerance_Internal_get_Single_0;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeMethodInfoPtr_set_AlbedoHueTolerance_Private_set_Void_Single_0;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeMethodInfoPtr_get_AlbedoSaturationTolerance_Internal_get_Single_0;

		// Token: 0x04000611 RID: 1553
		private static readonly IntPtr NativeMethodInfoPtr_set_AlbedoSaturationTolerance_Private_set_Void_Single_0;

		// Token: 0x04000612 RID: 1554
		private static readonly IntPtr NativeMethodInfoPtr_get_DebugMaterialModeData_Internal_get_DebugMaterialMode_0;

		// Token: 0x04000613 RID: 1555
		private static readonly IntPtr NativeMethodInfoPtr_set_DebugMaterialModeData_Private_set_Void_DebugMaterialMode_0;

		// Token: 0x04000614 RID: 1556
		private static readonly IntPtr NativeMethodInfoPtr_get_DebugVertexAttributeIndexData_Internal_get_DebugVertexAttributeMode_0;

		// Token: 0x04000615 RID: 1557
		private static readonly IntPtr NativeMethodInfoPtr_set_DebugVertexAttributeIndexData_Private_set_Void_DebugVertexAttributeMode_0;

		// Token: 0x04000616 RID: 1558
		private static readonly IntPtr NativeMethodInfoPtr_get_AreAnySettingsActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000617 RID: 1559
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPostProcessingAllowed_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLightingActive_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeMethodInfoPtr_TryGetScreenClearColor_Public_Virtual_Final_New_Boolean_byref_Color_0;

		// Token: 0x0400061A RID: 1562
		private static readonly IntPtr NativeMethodInfoPtr_CreatePanel_Public_Virtual_Final_New_IDebugDisplaySettingsPanelDisposable_0;

		// Token: 0x0400061B RID: 1563
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200007F RID: 127
		public enum AlbedoDebugValidationPreset
		{
			// Token: 0x0400061D RID: 1565
			DefaultLuminance,
			// Token: 0x0400061E RID: 1566
			BlackAcrylicPaint,
			// Token: 0x0400061F RID: 1567
			DarkSoil,
			// Token: 0x04000620 RID: 1568
			WornAsphalt,
			// Token: 0x04000621 RID: 1569
			DryClaySoil,
			// Token: 0x04000622 RID: 1570
			GreenGrass,
			// Token: 0x04000623 RID: 1571
			OldConcrete,
			// Token: 0x04000624 RID: 1572
			RedClayTile,
			// Token: 0x04000625 RID: 1573
			DrySand,
			// Token: 0x04000626 RID: 1574
			NewConcrete,
			// Token: 0x04000627 RID: 1575
			WhiteAcrylicPaint,
			// Token: 0x04000628 RID: 1576
			FreshSnow,
			// Token: 0x04000629 RID: 1577
			BlueSky,
			// Token: 0x0400062A RID: 1578
			Foliage
		}

		// Token: 0x02000080 RID: 128
		public sealed class AlbedoDebugValidationPresetData : ValueType
		{
			// Token: 0x060007E2 RID: 2018 RVA: 0x000260CC File Offset: 0x000242CC
			// Note: this type is marked as 'beforefieldinit'.
			static AlbedoDebugValidationPresetData()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "AlbedoDebugValidationPresetData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData>.NativeClassPtr);
				DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData>.NativeClassPtr, "name");
				DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData>.NativeClassPtr, "color");
				DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_minLuminance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData>.NativeClassPtr, "minLuminance");
				DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_maxLuminance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData>.NativeClassPtr, "maxLuminance");
			}

			// Token: 0x060007E3 RID: 2019 RVA: 0x0001105C File Offset: 0x0000F25C
			public AlbedoDebugValidationPresetData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060007E4 RID: 2020 RVA: 0x00026147 File Offset: 0x00024347
			public AlbedoDebugValidationPresetData()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData>.NativeClassPtr))
			{
			}

			// Token: 0x170002E6 RID: 742
			// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0002615C File Offset: 0x0002435C
			// (set) Token: 0x060007E6 RID: 2022 RVA: 0x00026185 File Offset: 0x00024385
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002E7 RID: 743
			// (get) Token: 0x060007E7 RID: 2023 RVA: 0x000261AC File Offset: 0x000243AC
			// (set) Token: 0x060007E8 RID: 2024 RVA: 0x000261D4 File Offset: 0x000243D4
			public unsafe Color color
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_color);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_color)) = value;
				}
			}

			// Token: 0x170002E8 RID: 744
			// (get) Token: 0x060007E9 RID: 2025 RVA: 0x000261F8 File Offset: 0x000243F8
			// (set) Token: 0x060007EA RID: 2026 RVA: 0x00026220 File Offset: 0x00024420
			public unsafe float minLuminance
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_minLuminance);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_minLuminance)) = value;
				}
			}

			// Token: 0x170002E9 RID: 745
			// (get) Token: 0x060007EB RID: 2027 RVA: 0x00026244 File Offset: 0x00024444
			// (set) Token: 0x060007EC RID: 2028 RVA: 0x0002626C File Offset: 0x0002446C
			public unsafe float maxLuminance
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_maxLuminance);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.AlbedoDebugValidationPresetData.NativeFieldInfoPtr_maxLuminance)) = value;
				}
			}

			// Token: 0x0400062B RID: 1579
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x0400062C RID: 1580
			private static readonly IntPtr NativeFieldInfoPtr_color;

			// Token: 0x0400062D RID: 1581
			private static readonly IntPtr NativeFieldInfoPtr_minLuminance;

			// Token: 0x0400062E RID: 1582
			private static readonly IntPtr NativeFieldInfoPtr_maxLuminance;
		}

		// Token: 0x02000081 RID: 129
		public static class Strings : Object
		{
			// Token: 0x060007ED RID: 2029 RVA: 0x00026290 File Offset: 0x00024490
			// Note: this type is marked as 'beforefieldinit'.
			static Strings()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "Strings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr);
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoSettingsContainerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "AlbedoSettingsContainerName");
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MetallicSettingsContainerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "MetallicSettingsContainerName");
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MaterialOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "MaterialOverride");
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_VertexAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "VertexAttribute");
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MaterialValidationMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "MaterialValidationMode");
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_ValidationPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "ValidationPreset");
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoMinLuminance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "AlbedoMinLuminance");
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoMaxLuminance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "AlbedoMaxLuminance");
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoHueTolerance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "AlbedoHueTolerance");
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoSaturationTolerance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "AlbedoSaturationTolerance");
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MetallicMinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "MetallicMinValue");
				DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MetallicMaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.Strings>.NativeClassPtr, "MetallicMaxValue");
			}

			// Token: 0x060007EE RID: 2030 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public Strings(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002EA RID: 746
			// (get) Token: 0x060007EF RID: 2031 RVA: 0x000263AC File Offset: 0x000245AC
			// (set) Token: 0x060007F0 RID: 2032 RVA: 0x000263CC File Offset: 0x000245CC
			public unsafe static string AlbedoSettingsContainerName
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoSettingsContainerName, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoSettingsContainerName, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002EB RID: 747
			// (get) Token: 0x060007F1 RID: 2033 RVA: 0x000263E4 File Offset: 0x000245E4
			// (set) Token: 0x060007F2 RID: 2034 RVA: 0x00026404 File Offset: 0x00024604
			public unsafe static string MetallicSettingsContainerName
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MetallicSettingsContainerName, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MetallicSettingsContainerName, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002EC RID: 748
			// (get) Token: 0x060007F3 RID: 2035 RVA: 0x0002641C File Offset: 0x0002461C
			// (set) Token: 0x060007F4 RID: 2036 RVA: 0x0002645F File Offset: 0x0002465F
			public unsafe static DebugUI.Widget.NameAndTooltip MaterialOverride
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MaterialOverride, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MaterialOverride, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x170002ED RID: 749
			// (get) Token: 0x060007F5 RID: 2037 RVA: 0x0002647C File Offset: 0x0002467C
			// (set) Token: 0x060007F6 RID: 2038 RVA: 0x000264BF File Offset: 0x000246BF
			public unsafe static DebugUI.Widget.NameAndTooltip VertexAttribute
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_VertexAttribute, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_VertexAttribute, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x170002EE RID: 750
			// (get) Token: 0x060007F7 RID: 2039 RVA: 0x000264DC File Offset: 0x000246DC
			// (set) Token: 0x060007F8 RID: 2040 RVA: 0x0002651F File Offset: 0x0002471F
			public unsafe static DebugUI.Widget.NameAndTooltip MaterialValidationMode
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MaterialValidationMode, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MaterialValidationMode, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x170002EF RID: 751
			// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0002653C File Offset: 0x0002473C
			// (set) Token: 0x060007FA RID: 2042 RVA: 0x0002657F File Offset: 0x0002477F
			public unsafe static DebugUI.Widget.NameAndTooltip ValidationPreset
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_ValidationPreset, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_ValidationPreset, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x170002F0 RID: 752
			// (get) Token: 0x060007FB RID: 2043 RVA: 0x0002659C File Offset: 0x0002479C
			// (set) Token: 0x060007FC RID: 2044 RVA: 0x000265DF File Offset: 0x000247DF
			public unsafe static DebugUI.Widget.NameAndTooltip AlbedoMinLuminance
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoMinLuminance, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoMinLuminance, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x170002F1 RID: 753
			// (get) Token: 0x060007FD RID: 2045 RVA: 0x000265FC File Offset: 0x000247FC
			// (set) Token: 0x060007FE RID: 2046 RVA: 0x0002663F File Offset: 0x0002483F
			public unsafe static DebugUI.Widget.NameAndTooltip AlbedoMaxLuminance
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoMaxLuminance, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoMaxLuminance, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x170002F2 RID: 754
			// (get) Token: 0x060007FF RID: 2047 RVA: 0x0002665C File Offset: 0x0002485C
			// (set) Token: 0x06000800 RID: 2048 RVA: 0x0002669F File Offset: 0x0002489F
			public unsafe static DebugUI.Widget.NameAndTooltip AlbedoHueTolerance
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoHueTolerance, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoHueTolerance, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x170002F3 RID: 755
			// (get) Token: 0x06000801 RID: 2049 RVA: 0x000266BC File Offset: 0x000248BC
			// (set) Token: 0x06000802 RID: 2050 RVA: 0x000266FF File Offset: 0x000248FF
			public unsafe static DebugUI.Widget.NameAndTooltip AlbedoSaturationTolerance
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoSaturationTolerance, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_AlbedoSaturationTolerance, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x170002F4 RID: 756
			// (get) Token: 0x06000803 RID: 2051 RVA: 0x0002671C File Offset: 0x0002491C
			// (set) Token: 0x06000804 RID: 2052 RVA: 0x0002675F File Offset: 0x0002495F
			public unsafe static DebugUI.Widget.NameAndTooltip MetallicMinValue
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MetallicMinValue, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MetallicMinValue, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x170002F5 RID: 757
			// (get) Token: 0x06000805 RID: 2053 RVA: 0x0002677C File Offset: 0x0002497C
			// (set) Token: 0x06000806 RID: 2054 RVA: 0x000267BF File Offset: 0x000249BF
			public unsafe static DebugUI.Widget.NameAndTooltip MetallicMaxValue
			{
				get
				{
					IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, (UIntPtr)0)];
					IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MetallicMaxValue, intPtr);
					return new DebugUI.Widget.NameAndTooltip(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DebugUI.Widget.NameAndTooltip>.NativeClassPtr, intPtr));
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.Strings.NativeFieldInfoPtr_MetallicMaxValue, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
				}
			}

			// Token: 0x0400062F RID: 1583
			private static readonly IntPtr NativeFieldInfoPtr_AlbedoSettingsContainerName;

			// Token: 0x04000630 RID: 1584
			private static readonly IntPtr NativeFieldInfoPtr_MetallicSettingsContainerName;

			// Token: 0x04000631 RID: 1585
			private static readonly IntPtr NativeFieldInfoPtr_MaterialOverride;

			// Token: 0x04000632 RID: 1586
			private static readonly IntPtr NativeFieldInfoPtr_VertexAttribute;

			// Token: 0x04000633 RID: 1587
			private static readonly IntPtr NativeFieldInfoPtr_MaterialValidationMode;

			// Token: 0x04000634 RID: 1588
			private static readonly IntPtr NativeFieldInfoPtr_ValidationPreset;

			// Token: 0x04000635 RID: 1589
			private static readonly IntPtr NativeFieldInfoPtr_AlbedoMinLuminance;

			// Token: 0x04000636 RID: 1590
			private static readonly IntPtr NativeFieldInfoPtr_AlbedoMaxLuminance;

			// Token: 0x04000637 RID: 1591
			private static readonly IntPtr NativeFieldInfoPtr_AlbedoHueTolerance;

			// Token: 0x04000638 RID: 1592
			private static readonly IntPtr NativeFieldInfoPtr_AlbedoSaturationTolerance;

			// Token: 0x04000639 RID: 1593
			private static readonly IntPtr NativeFieldInfoPtr_MetallicMinValue;

			// Token: 0x0400063A RID: 1594
			private static readonly IntPtr NativeFieldInfoPtr_MetallicMaxValue;
		}

		// Token: 0x02000082 RID: 130
		public static class WidgetFactory : Object
		{
			// Token: 0x06000807 RID: 2055 RVA: 0x000267DC File Offset: 0x000249DC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 727200, RefRangeEnd = 727202, XrefRangeStart = 727142, XrefRangeEnd = 727200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateMaterialOverride(DebugDisplaySettingsMaterial data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateMaterialOverride_Internal_Static_Widget_DebugDisplaySettingsMaterial_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x06000808 RID: 2056 RVA: 0x0002683C File Offset: 0x00024A3C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 727260, RefRangeEnd = 727261, XrefRangeStart = 727202, XrefRangeEnd = 727260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateVertexAttribute(DebugDisplaySettingsMaterial data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateVertexAttribute_Internal_Static_Widget_DebugDisplaySettingsMaterial_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x06000809 RID: 2057 RVA: 0x0002689C File Offset: 0x00024A9C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 727334, RefRangeEnd = 727335, XrefRangeStart = 727261, XrefRangeEnd = 727334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateMaterialValidationMode(DebugDisplaySettingsMaterial data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateMaterialValidationMode_Internal_Static_Widget_DebugDisplaySettingsMaterial_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x0600080A RID: 2058 RVA: 0x000268FC File Offset: 0x00024AFC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 727408, RefRangeEnd = 727409, XrefRangeStart = 727335, XrefRangeEnd = 727408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateAlbedoPreset(DebugDisplaySettingsMaterial data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateAlbedoPreset_Internal_Static_Widget_DebugDisplaySettingsMaterial_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x0600080B RID: 2059 RVA: 0x0002695C File Offset: 0x00024B5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727409, XrefRangeEnd = 727439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateAlbedoMinLuminance(DebugDisplaySettingsMaterial data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateAlbedoMinLuminance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x0600080C RID: 2060 RVA: 0x000269BC File Offset: 0x00024BBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727439, XrefRangeEnd = 727469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateAlbedoMaxLuminance(DebugDisplaySettingsMaterial data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateAlbedoMaxLuminance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x0600080D RID: 2061 RVA: 0x00026A1C File Offset: 0x00024C1C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 727506, RefRangeEnd = 727507, XrefRangeStart = 727469, XrefRangeEnd = 727506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateAlbedoHueTolerance(DebugDisplaySettingsMaterial data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateAlbedoHueTolerance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x0600080E RID: 2062 RVA: 0x00026A7C File Offset: 0x00024C7C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 727544, RefRangeEnd = 727545, XrefRangeStart = 727507, XrefRangeEnd = 727544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateAlbedoSaturationTolerance(DebugDisplaySettingsMaterial data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateAlbedoSaturationTolerance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x0600080F RID: 2063 RVA: 0x00026ADC File Offset: 0x00024CDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727545, XrefRangeEnd = 727575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateMetallicMinValue(DebugDisplaySettingsMaterial data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateMetallicMinValue_Internal_Static_Widget_DebugDisplaySettingsMaterial_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x06000810 RID: 2064 RVA: 0x00026B3C File Offset: 0x00024D3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727575, XrefRangeEnd = 727605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DebugUI.Widget CreateMetallicMaxValue(DebugDisplaySettingsMaterial data)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateMetallicMaxValue_Internal_Static_Widget_DebugDisplaySettingsMaterial_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
				}
			}

			// Token: 0x06000811 RID: 2065 RVA: 0x00026B9C File Offset: 0x00024D9C
			// Note: this type is marked as 'beforefieldinit'.
			static WidgetFactory()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "WidgetFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr);
				DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateMaterialOverride_Internal_Static_Widget_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, 100664126);
				DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateVertexAttribute_Internal_Static_Widget_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, 100664127);
				DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateMaterialValidationMode_Internal_Static_Widget_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, 100664128);
				DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateAlbedoPreset_Internal_Static_Widget_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, 100664129);
				DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateAlbedoMinLuminance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, 100664130);
				DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateAlbedoMaxLuminance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, 100664131);
				DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateAlbedoHueTolerance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, 100664132);
				DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateAlbedoSaturationTolerance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, 100664133);
				DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateMetallicMinValue_Internal_Static_Widget_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, 100664134);
				DebugDisplaySettingsMaterial.WidgetFactory.NativeMethodInfoPtr_CreateMetallicMaxValue_Internal_Static_Widget_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, 100664135);
			}

			// Token: 0x06000812 RID: 2066 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public WidgetFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400063B RID: 1595
			private static readonly IntPtr NativeMethodInfoPtr_CreateMaterialOverride_Internal_Static_Widget_DebugDisplaySettingsMaterial_0;

			// Token: 0x0400063C RID: 1596
			private static readonly IntPtr NativeMethodInfoPtr_CreateVertexAttribute_Internal_Static_Widget_DebugDisplaySettingsMaterial_0;

			// Token: 0x0400063D RID: 1597
			private static readonly IntPtr NativeMethodInfoPtr_CreateMaterialValidationMode_Internal_Static_Widget_DebugDisplaySettingsMaterial_0;

			// Token: 0x0400063E RID: 1598
			private static readonly IntPtr NativeMethodInfoPtr_CreateAlbedoPreset_Internal_Static_Widget_DebugDisplaySettingsMaterial_0;

			// Token: 0x0400063F RID: 1599
			private static readonly IntPtr NativeMethodInfoPtr_CreateAlbedoMinLuminance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0;

			// Token: 0x04000640 RID: 1600
			private static readonly IntPtr NativeMethodInfoPtr_CreateAlbedoMaxLuminance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0;

			// Token: 0x04000641 RID: 1601
			private static readonly IntPtr NativeMethodInfoPtr_CreateAlbedoHueTolerance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0;

			// Token: 0x04000642 RID: 1602
			private static readonly IntPtr NativeMethodInfoPtr_CreateAlbedoSaturationTolerance_Internal_Static_Widget_DebugDisplaySettingsMaterial_0;

			// Token: 0x04000643 RID: 1603
			private static readonly IntPtr NativeMethodInfoPtr_CreateMetallicMinValue_Internal_Static_Widget_DebugDisplaySettingsMaterial_0;

			// Token: 0x04000644 RID: 1604
			private static readonly IntPtr NativeMethodInfoPtr_CreateMetallicMaxValue_Internal_Static_Widget_DebugDisplaySettingsMaterial_0;

			// Token: 0x02000083 RID: 131
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/WidgetFactory/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0 : Object
			{
				// Token: 0x06000813 RID: 2067 RVA: 0x00026C90 File Offset: 0x00024E90
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000814 RID: 2068 RVA: 0x00026CDC File Offset: 0x00024EDC
				[CallerCount(0)]
				public unsafe int _CreateMaterialOverride_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMaterialOverride_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000815 RID: 2069 RVA: 0x00026D2C File Offset: 0x00024F2C
				[CallerCount(0)]
				public unsafe int _CreateMaterialOverride_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMaterialOverride_b__2_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000816 RID: 2070 RVA: 0x00026D7C File Offset: 0x00024F7C
				[CallerCount(0)]
				public unsafe void _CreateMaterialOverride_b__3(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMaterialOverride_b__3_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000817 RID: 2071 RVA: 0x00026DD0 File Offset: 0x00024FD0
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass0_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr, "data");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr, 100664136);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMaterialOverride_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr, 100664137);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMaterialOverride_b__2_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr, 100664138);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeMethodInfoPtr__CreateMaterialOverride_b__3_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0>.NativeClassPtr, 100664139);
				}

				// Token: 0x06000818 RID: 2072 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002F6 RID: 758
				// (get) Token: 0x06000819 RID: 2073 RVA: 0x00026E60 File Offset: 0x00025060
				// (set) Token: 0x0600081A RID: 2074 RVA: 0x00026E94 File Offset: 0x00025094
				public unsafe DebugDisplaySettingsMaterial data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn0.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000645 RID: 1605
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000646 RID: 1606
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000647 RID: 1607
				private static readonly IntPtr NativeMethodInfoPtr__CreateMaterialOverride_b__0_Internal_Int32_0;

				// Token: 0x04000648 RID: 1608
				private static readonly IntPtr NativeMethodInfoPtr__CreateMaterialOverride_b__2_Internal_Int32_0;

				// Token: 0x04000649 RID: 1609
				private static readonly IntPtr NativeMethodInfoPtr__CreateMaterialOverride_b__3_Internal_Void_Int32_0;
			}

			// Token: 0x02000084 RID: 132
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/WidgetFactory/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique : Object
			{
				// Token: 0x0600081B RID: 2075 RVA: 0x00026EBC File Offset: 0x000250BC
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600081C RID: 2076 RVA: 0x00026F08 File Offset: 0x00025108
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreateMaterialOverride_b__0_1(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateMaterialOverride_b__0_1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600081D RID: 2077 RVA: 0x00026F5C File Offset: 0x0002515C
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreateVertexAttribute_b__1_1(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateVertexAttribute_b__1_1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600081E RID: 2078 RVA: 0x00026FB0 File Offset: 0x000251B0
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreateMaterialValidationMode_b__2_1(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateMaterialValidationMode_b__2_1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600081F RID: 2079 RVA: 0x00027004 File Offset: 0x00025204
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726963, XrefRangeEnd = 726969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreateMaterialValidationMode_b__2_4(DebugUI.Field<int> _, int _)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateMaterialValidationMode_b__2_4_Internal_Void_Field_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000820 RID: 2080 RVA: 0x00027070 File Offset: 0x00025270
				[CallerCount(14744)]
				[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreateAlbedoPreset_b__3_1(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateAlbedoPreset_b__3_1_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000821 RID: 2081 RVA: 0x000270C4 File Offset: 0x000252C4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 726969, XrefRangeEnd = 726975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void _CreateAlbedoPreset_b__3_4(DebugUI.Field<int> _, int _)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateAlbedoPreset_b__3_4_Internal_Void_Field_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000822 RID: 2082 RVA: 0x00027130 File Offset: 0x00025330
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, "<>9");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__0_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, "<>9__0_1");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__1_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, "<>9__1_1");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, "<>9__2_1");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__2_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, "<>9__2_4");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__3_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, "<>9__3_1");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__3_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, "<>9__3_4");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, 100664141);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateMaterialOverride_b__0_1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, 100664142);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateVertexAttribute_b__1_1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, 100664143);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateMaterialValidationMode_b__2_1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, 100664144);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateMaterialValidationMode_b__2_4_Internal_Void_Field_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, 100664145);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateAlbedoPreset_b__3_1_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, 100664146);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeMethodInfoPtr__CreateAlbedoPreset_b__3_4_Internal_Void_Field_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>.NativeClassPtr, 100664147);
				}

				// Token: 0x06000823 RID: 2083 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002F7 RID: 759
				// (get) Token: 0x06000824 RID: 2084 RVA: 0x00027274 File Offset: 0x00025474
				// (set) Token: 0x06000825 RID: 2085 RVA: 0x0002729F File Offset: 0x0002549F
				public unsafe static DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002F8 RID: 760
				// (get) Token: 0x06000826 RID: 2086 RVA: 0x000272B4 File Offset: 0x000254B4
				// (set) Token: 0x06000827 RID: 2087 RVA: 0x000272DF File Offset: 0x000254DF
				public unsafe static Action<int> __9__0_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__0_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__0_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002F9 RID: 761
				// (get) Token: 0x06000828 RID: 2088 RVA: 0x000272F4 File Offset: 0x000254F4
				// (set) Token: 0x06000829 RID: 2089 RVA: 0x0002731F File Offset: 0x0002551F
				public unsafe static Action<int> __9__1_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__1_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__1_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002FA RID: 762
				// (get) Token: 0x0600082A RID: 2090 RVA: 0x00027334 File Offset: 0x00025534
				// (set) Token: 0x0600082B RID: 2091 RVA: 0x0002735F File Offset: 0x0002555F
				public unsafe static Action<int> __9__2_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__2_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__2_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002FB RID: 763
				// (get) Token: 0x0600082C RID: 2092 RVA: 0x00027374 File Offset: 0x00025574
				// (set) Token: 0x0600082D RID: 2093 RVA: 0x0002739F File Offset: 0x0002559F
				public unsafe static Action<DebugUI.Field<int>, int> __9__2_4
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__2_4, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DebugUI.Field<int>, int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__2_4, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002FC RID: 764
				// (get) Token: 0x0600082E RID: 2094 RVA: 0x000273B4 File Offset: 0x000255B4
				// (set) Token: 0x0600082F RID: 2095 RVA: 0x000273DF File Offset: 0x000255DF
				public unsafe static Action<int> __9__3_1
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__3_1, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__3_1, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170002FD RID: 765
				// (get) Token: 0x06000830 RID: 2096 RVA: 0x000273F4 File Offset: 0x000255F4
				// (set) Token: 0x06000831 RID: 2097 RVA: 0x0002741F File Offset: 0x0002561F
				public unsafe static Action<DebugUI.Field<int>, int> __9__3_4
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__3_4, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DebugUI.Field<int>, int>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedObAc1In2Ac1InFiAcUnique.NativeFieldInfoPtr___9__3_4, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400064A RID: 1610
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x0400064B RID: 1611
				private static readonly IntPtr NativeFieldInfoPtr___9__0_1;

				// Token: 0x0400064C RID: 1612
				private static readonly IntPtr NativeFieldInfoPtr___9__1_1;

				// Token: 0x0400064D RID: 1613
				private static readonly IntPtr NativeFieldInfoPtr___9__2_1;

				// Token: 0x0400064E RID: 1614
				private static readonly IntPtr NativeFieldInfoPtr___9__2_4;

				// Token: 0x0400064F RID: 1615
				private static readonly IntPtr NativeFieldInfoPtr___9__3_1;

				// Token: 0x04000650 RID: 1616
				private static readonly IntPtr NativeFieldInfoPtr___9__3_4;

				// Token: 0x04000651 RID: 1617
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000652 RID: 1618
				private static readonly IntPtr NativeMethodInfoPtr__CreateMaterialOverride_b__0_1_Internal_Void_Int32_0;

				// Token: 0x04000653 RID: 1619
				private static readonly IntPtr NativeMethodInfoPtr__CreateVertexAttribute_b__1_1_Internal_Void_Int32_0;

				// Token: 0x04000654 RID: 1620
				private static readonly IntPtr NativeMethodInfoPtr__CreateMaterialValidationMode_b__2_1_Internal_Void_Int32_0;

				// Token: 0x04000655 RID: 1621
				private static readonly IntPtr NativeMethodInfoPtr__CreateMaterialValidationMode_b__2_4_Internal_Void_Field_1_Int32_Int32_0;

				// Token: 0x04000656 RID: 1622
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoPreset_b__3_1_Internal_Void_Int32_0;

				// Token: 0x04000657 RID: 1623
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoPreset_b__3_4_Internal_Void_Field_1_Int32_Int32_0;
			}

			// Token: 0x02000085 RID: 133
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/WidgetFactory/<>c__DisplayClass1_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1 : Object
			{
				// Token: 0x06000832 RID: 2098 RVA: 0x00027434 File Offset: 0x00025634
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000833 RID: 2099 RVA: 0x00027480 File Offset: 0x00025680
				[CallerCount(0)]
				public unsafe int _CreateVertexAttribute_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateVertexAttribute_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000834 RID: 2100 RVA: 0x000274D0 File Offset: 0x000256D0
				[CallerCount(0)]
				public unsafe int _CreateVertexAttribute_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateVertexAttribute_b__2_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000835 RID: 2101 RVA: 0x00027520 File Offset: 0x00025720
				[CallerCount(0)]
				public unsafe void _CreateVertexAttribute_b__3(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateVertexAttribute_b__3_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000836 RID: 2102 RVA: 0x00027574 File Offset: 0x00025774
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass1_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr, "data");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr, 100664148);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateVertexAttribute_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr, 100664149);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateVertexAttribute_b__2_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr, 100664150);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeMethodInfoPtr__CreateVertexAttribute_b__3_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1>.NativeClassPtr, 100664151);
				}

				// Token: 0x06000837 RID: 2103 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002FE RID: 766
				// (get) Token: 0x06000838 RID: 2104 RVA: 0x00027604 File Offset: 0x00025804
				// (set) Token: 0x06000839 RID: 2105 RVA: 0x00027638 File Offset: 0x00025838
				public unsafe DebugDisplaySettingsMaterial data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn1.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000658 RID: 1624
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000659 RID: 1625
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400065A RID: 1626
				private static readonly IntPtr NativeMethodInfoPtr__CreateVertexAttribute_b__0_Internal_Int32_0;

				// Token: 0x0400065B RID: 1627
				private static readonly IntPtr NativeMethodInfoPtr__CreateVertexAttribute_b__2_Internal_Int32_0;

				// Token: 0x0400065C RID: 1628
				private static readonly IntPtr NativeMethodInfoPtr__CreateVertexAttribute_b__3_Internal_Void_Int32_0;
			}

			// Token: 0x02000086 RID: 134
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/WidgetFactory/<>c__DisplayClass2_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2 : Object
			{
				// Token: 0x0600083A RID: 2106 RVA: 0x00027660 File Offset: 0x00025860
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600083B RID: 2107 RVA: 0x000276AC File Offset: 0x000258AC
				[CallerCount(0)]
				public unsafe int _CreateMaterialValidationMode_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreateMaterialValidationMode_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600083C RID: 2108 RVA: 0x000276FC File Offset: 0x000258FC
				[CallerCount(0)]
				public unsafe int _CreateMaterialValidationMode_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreateMaterialValidationMode_b__2_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600083D RID: 2109 RVA: 0x0002774C File Offset: 0x0002594C
				[CallerCount(0)]
				public unsafe void _CreateMaterialValidationMode_b__3(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreateMaterialValidationMode_b__3_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600083E RID: 2110 RVA: 0x000277A0 File Offset: 0x000259A0
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass2_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr, "data");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr, 100664152);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreateMaterialValidationMode_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr, 100664153);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreateMaterialValidationMode_b__2_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr, 100664154);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeMethodInfoPtr__CreateMaterialValidationMode_b__3_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2>.NativeClassPtr, 100664155);
				}

				// Token: 0x0600083F RID: 2111 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170002FF RID: 767
				// (get) Token: 0x06000840 RID: 2112 RVA: 0x00027830 File Offset: 0x00025A30
				// (set) Token: 0x06000841 RID: 2113 RVA: 0x00027864 File Offset: 0x00025A64
				public unsafe DebugDisplaySettingsMaterial data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn2.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400065D RID: 1629
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x0400065E RID: 1630
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400065F RID: 1631
				private static readonly IntPtr NativeMethodInfoPtr__CreateMaterialValidationMode_b__0_Internal_Int32_0;

				// Token: 0x04000660 RID: 1632
				private static readonly IntPtr NativeMethodInfoPtr__CreateMaterialValidationMode_b__2_Internal_Int32_0;

				// Token: 0x04000661 RID: 1633
				private static readonly IntPtr NativeMethodInfoPtr__CreateMaterialValidationMode_b__3_Internal_Void_Int32_0;
			}

			// Token: 0x02000087 RID: 135
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/WidgetFactory/<>c__DisplayClass3_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3 : Object
			{
				// Token: 0x06000842 RID: 2114 RVA: 0x0002788C File Offset: 0x00025A8C
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000843 RID: 2115 RVA: 0x000278D8 File Offset: 0x00025AD8
				[CallerCount(167)]
				[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 726975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe int _CreateAlbedoPreset_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreateAlbedoPreset_b__0_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000844 RID: 2116 RVA: 0x00027928 File Offset: 0x00025B28
				[CallerCount(167)]
				[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe int _CreateAlbedoPreset_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreateAlbedoPreset_b__2_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000845 RID: 2117 RVA: 0x00027978 File Offset: 0x00025B78
				[CallerCount(0)]
				public unsafe void _CreateAlbedoPreset_b__3(int value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreateAlbedoPreset_b__3_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000846 RID: 2118 RVA: 0x000279CC File Offset: 0x00025BCC
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass3_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr, "data");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr, 100664156);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreateAlbedoPreset_b__0_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr, 100664157);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreateAlbedoPreset_b__2_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr, 100664158);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeMethodInfoPtr__CreateAlbedoPreset_b__3_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3>.NativeClassPtr, 100664159);
				}

				// Token: 0x06000847 RID: 2119 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000300 RID: 768
				// (get) Token: 0x06000848 RID: 2120 RVA: 0x00027A5C File Offset: 0x00025C5C
				// (set) Token: 0x06000849 RID: 2121 RVA: 0x00027A90 File Offset: 0x00025C90
				public unsafe DebugDisplaySettingsMaterial data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoInvaInVoIn3.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000662 RID: 1634
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000663 RID: 1635
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000664 RID: 1636
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoPreset_b__0_Internal_Int32_0;

				// Token: 0x04000665 RID: 1637
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoPreset_b__2_Internal_Int32_0;

				// Token: 0x04000666 RID: 1638
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoPreset_b__3_Internal_Void_Int32_0;
			}

			// Token: 0x02000088 RID: 136
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/WidgetFactory/<>c__DisplayClass4_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0 : Object
			{
				// Token: 0x0600084A RID: 2122 RVA: 0x00027AB8 File Offset: 0x00025CB8
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600084B RID: 2123 RVA: 0x00027B04 File Offset: 0x00025D04
				[CallerCount(0)]
				public unsafe float _CreateAlbedoMinLuminance_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__CreateAlbedoMinLuminance_b__0_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600084C RID: 2124 RVA: 0x00027B54 File Offset: 0x00025D54
				[CallerCount(0)]
				public unsafe void _CreateAlbedoMinLuminance_b__1(float value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__CreateAlbedoMinLuminance_b__1_Internal_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600084D RID: 2125 RVA: 0x00027BA8 File Offset: 0x00025DA8
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass4_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr, "data");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr, 100664160);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__CreateAlbedoMinLuminance_b__0_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr, 100664161);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeMethodInfoPtr__CreateAlbedoMinLuminance_b__1_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0>.NativeClassPtr, 100664162);
				}

				// Token: 0x0600084E RID: 2126 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000301 RID: 769
				// (get) Token: 0x0600084F RID: 2127 RVA: 0x00027C24 File Offset: 0x00025E24
				// (set) Token: 0x06000850 RID: 2128 RVA: 0x00027C58 File Offset: 0x00025E58
				public unsafe DebugDisplaySettingsMaterial data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi0.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000667 RID: 1639
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000668 RID: 1640
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000669 RID: 1641
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoMinLuminance_b__0_Internal_Single_0;

				// Token: 0x0400066A RID: 1642
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoMinLuminance_b__1_Internal_Void_Single_0;
			}

			// Token: 0x02000089 RID: 137
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/WidgetFactory/<>c__DisplayClass5_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1 : Object
			{
				// Token: 0x06000851 RID: 2129 RVA: 0x00027C80 File Offset: 0x00025E80
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000852 RID: 2130 RVA: 0x00027CCC File Offset: 0x00025ECC
				[CallerCount(0)]
				public unsafe float _CreateAlbedoMaxLuminance_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__CreateAlbedoMaxLuminance_b__0_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000853 RID: 2131 RVA: 0x00027D1C File Offset: 0x00025F1C
				[CallerCount(0)]
				public unsafe void _CreateAlbedoMaxLuminance_b__1(float value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__CreateAlbedoMaxLuminance_b__1_Internal_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000854 RID: 2132 RVA: 0x00027D70 File Offset: 0x00025F70
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass5_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr, "data");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr, 100664163);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__CreateAlbedoMaxLuminance_b__0_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr, 100664164);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeMethodInfoPtr__CreateAlbedoMaxLuminance_b__1_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1>.NativeClassPtr, 100664165);
				}

				// Token: 0x06000855 RID: 2133 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000302 RID: 770
				// (get) Token: 0x06000856 RID: 2134 RVA: 0x00027DEC File Offset: 0x00025FEC
				// (set) Token: 0x06000857 RID: 2135 RVA: 0x00027E20 File Offset: 0x00026020
				public unsafe DebugDisplaySettingsMaterial data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi1.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400066B RID: 1643
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x0400066C RID: 1644
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400066D RID: 1645
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoMaxLuminance_b__0_Internal_Single_0;

				// Token: 0x0400066E RID: 1646
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoMaxLuminance_b__1_Internal_Void_Single_0;
			}

			// Token: 0x0200008A RID: 138
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/WidgetFactory/<>c__DisplayClass6_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0 : Object
			{
				// Token: 0x06000858 RID: 2136 RVA: 0x00027E48 File Offset: 0x00026048
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000859 RID: 2137 RVA: 0x00027E94 File Offset: 0x00026094
				[CallerCount(0)]
				public unsafe float _CreateAlbedoHueTolerance_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0.NativeMethodInfoPtr__CreateAlbedoHueTolerance_b__0_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600085A RID: 2138 RVA: 0x00027EE4 File Offset: 0x000260E4
				[CallerCount(0)]
				public unsafe void _CreateAlbedoHueTolerance_b__1(float value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0.NativeMethodInfoPtr__CreateAlbedoHueTolerance_b__1_Internal_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600085B RID: 2139 RVA: 0x00027F38 File Offset: 0x00026138
				[CallerCount(0)]
				public unsafe bool _CreateAlbedoHueTolerance_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0.NativeMethodInfoPtr__CreateAlbedoHueTolerance_b__2_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600085C RID: 2140 RVA: 0x00027F88 File Offset: 0x00026188
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass6_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0>.NativeClassPtr);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0>.NativeClassPtr, "data");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0>.NativeClassPtr, 100664166);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0.NativeMethodInfoPtr__CreateAlbedoHueTolerance_b__0_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0>.NativeClassPtr, 100664167);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0.NativeMethodInfoPtr__CreateAlbedoHueTolerance_b__1_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0>.NativeClassPtr, 100664168);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0.NativeMethodInfoPtr__CreateAlbedoHueTolerance_b__2_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0>.NativeClassPtr, 100664169);
				}

				// Token: 0x0600085D RID: 2141 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000303 RID: 771
				// (get) Token: 0x0600085E RID: 2142 RVA: 0x00028018 File Offset: 0x00026218
				// (set) Token: 0x0600085F RID: 2143 RVA: 0x0002804C File Offset: 0x0002624C
				public unsafe DebugDisplaySettingsMaterial data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi0.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400066F RID: 1647
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000670 RID: 1648
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000671 RID: 1649
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoHueTolerance_b__0_Internal_Single_0;

				// Token: 0x04000672 RID: 1650
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoHueTolerance_b__1_Internal_Void_Single_0;

				// Token: 0x04000673 RID: 1651
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoHueTolerance_b__2_Internal_Boolean_0;
			}

			// Token: 0x0200008B RID: 139
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/WidgetFactory/<>c__DisplayClass7_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1 : Object
			{
				// Token: 0x06000860 RID: 2144 RVA: 0x00028074 File Offset: 0x00026274
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000861 RID: 2145 RVA: 0x000280C0 File Offset: 0x000262C0
				[CallerCount(0)]
				public unsafe float _CreateAlbedoSaturationTolerance_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1.NativeMethodInfoPtr__CreateAlbedoSaturationTolerance_b__0_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000862 RID: 2146 RVA: 0x00028110 File Offset: 0x00026310
				[CallerCount(0)]
				public unsafe void _CreateAlbedoSaturationTolerance_b__1(float value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1.NativeMethodInfoPtr__CreateAlbedoSaturationTolerance_b__1_Internal_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000863 RID: 2147 RVA: 0x00028164 File Offset: 0x00026364
				[CallerCount(0)]
				public unsafe bool _CreateAlbedoSaturationTolerance_b__2()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1.NativeMethodInfoPtr__CreateAlbedoSaturationTolerance_b__2_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000864 RID: 2148 RVA: 0x000281B4 File Offset: 0x000263B4
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass7_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1>.NativeClassPtr);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1>.NativeClassPtr, "data");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1>.NativeClassPtr, 100664170);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1.NativeMethodInfoPtr__CreateAlbedoSaturationTolerance_b__0_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1>.NativeClassPtr, 100664171);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1.NativeMethodInfoPtr__CreateAlbedoSaturationTolerance_b__1_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1>.NativeClassPtr, 100664172);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1.NativeMethodInfoPtr__CreateAlbedoSaturationTolerance_b__2_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1>.NativeClassPtr, 100664173);
				}

				// Token: 0x06000865 RID: 2149 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000304 RID: 772
				// (get) Token: 0x06000866 RID: 2150 RVA: 0x00028244 File Offset: 0x00026444
				// (set) Token: 0x06000867 RID: 2151 RVA: 0x00028278 File Offset: 0x00026478
				public unsafe DebugDisplaySettingsMaterial data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoBoSi1.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000674 RID: 1652
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000675 RID: 1653
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000676 RID: 1654
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoSaturationTolerance_b__0_Internal_Single_0;

				// Token: 0x04000677 RID: 1655
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoSaturationTolerance_b__1_Internal_Void_Single_0;

				// Token: 0x04000678 RID: 1656
				private static readonly IntPtr NativeMethodInfoPtr__CreateAlbedoSaturationTolerance_b__2_Internal_Boolean_0;
			}

			// Token: 0x0200008C RID: 140
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/WidgetFactory/<>c__DisplayClass8_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2 : Object
			{
				// Token: 0x06000868 RID: 2152 RVA: 0x000282A0 File Offset: 0x000264A0
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000869 RID: 2153 RVA: 0x000282EC File Offset: 0x000264EC
				[CallerCount(0)]
				public unsafe float _CreateMetallicMinValue_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2.NativeMethodInfoPtr__CreateMetallicMinValue_b__0_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600086A RID: 2154 RVA: 0x0002833C File Offset: 0x0002653C
				[CallerCount(0)]
				public unsafe void _CreateMetallicMinValue_b__1(float value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2.NativeMethodInfoPtr__CreateMetallicMinValue_b__1_Internal_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600086B RID: 2155 RVA: 0x00028390 File Offset: 0x00026590
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass8_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2>.NativeClassPtr);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2>.NativeClassPtr, "data");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2>.NativeClassPtr, 100664174);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2.NativeMethodInfoPtr__CreateMetallicMinValue_b__0_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2>.NativeClassPtr, 100664175);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2.NativeMethodInfoPtr__CreateMetallicMinValue_b__1_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2>.NativeClassPtr, 100664176);
				}

				// Token: 0x0600086C RID: 2156 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000305 RID: 773
				// (get) Token: 0x0600086D RID: 2157 RVA: 0x0002840C File Offset: 0x0002660C
				// (set) Token: 0x0600086E RID: 2158 RVA: 0x00028440 File Offset: 0x00026640
				public unsafe DebugDisplaySettingsMaterial data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi2.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000679 RID: 1657
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x0400067A RID: 1658
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400067B RID: 1659
				private static readonly IntPtr NativeMethodInfoPtr__CreateMetallicMinValue_b__0_Internal_Single_0;

				// Token: 0x0400067C RID: 1660
				private static readonly IntPtr NativeMethodInfoPtr__CreateMetallicMinValue_b__1_Internal_Void_Single_0;
			}

			// Token: 0x0200008D RID: 141
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/WidgetFactory/<>c__DisplayClass9_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3 : Object
			{
				// Token: 0x0600086F RID: 2159 RVA: 0x00028468 File Offset: 0x00026668
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000870 RID: 2160 RVA: 0x000284B4 File Offset: 0x000266B4
				[CallerCount(0)]
				public unsafe float _CreateMetallicMaxValue_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3.NativeMethodInfoPtr__CreateMetallicMaxValue_b__0_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000871 RID: 2161 RVA: 0x00028504 File Offset: 0x00026704
				[CallerCount(0)]
				public unsafe void _CreateMetallicMaxValue_b__1(float value)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3.NativeMethodInfoPtr__CreateMetallicMaxValue_b__1_Internal_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000872 RID: 2162 RVA: 0x00028558 File Offset: 0x00026758
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory>.NativeClassPtr, "<>c__DisplayClass9_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3>.NativeClassPtr);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3>.NativeClassPtr, "data");
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3>.NativeClassPtr, 100664177);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3.NativeMethodInfoPtr__CreateMetallicMaxValue_b__0_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3>.NativeClassPtr, 100664178);
					DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3.NativeMethodInfoPtr__CreateMetallicMaxValue_b__1_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3>.NativeClassPtr, 100664179);
				}

				// Token: 0x06000873 RID: 2163 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000306 RID: 774
				// (get) Token: 0x06000874 RID: 2164 RVA: 0x000285D4 File Offset: 0x000267D4
				// (set) Token: 0x06000875 RID: 2165 RVA: 0x00028608 File Offset: 0x00026808
				public unsafe DebugDisplaySettingsMaterial data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.WidgetFactory.ObjectCompilerGeneratedNPrivateSealedDedaVoSivaVoSi3.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400067D RID: 1661
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x0400067E RID: 1662
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400067F RID: 1663
				private static readonly IntPtr NativeMethodInfoPtr__CreateMetallicMaxValue_b__0_Internal_Single_0;

				// Token: 0x04000680 RID: 1664
				private static readonly IntPtr NativeMethodInfoPtr__CreateMetallicMaxValue_b__1_Internal_Void_Single_0;
			}
		}

		// Token: 0x0200008E RID: 142
		public class SettingsPanel : DebugDisplaySettingsPanel
		{
			// Token: 0x17000307 RID: 775
			// (get) Token: 0x06000876 RID: 2166 RVA: 0x00028630 File Offset: 0x00026830
			public unsafe override string PanelName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727605, XrefRangeEnd = 727607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugDisplaySettingsMaterial.SettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000877 RID: 2167 RVA: 0x00028688 File Offset: 0x00026888
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 727814, RefRangeEnd = 727815, XrefRangeStart = 727607, XrefRangeEnd = 727814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SettingsPanel(DebugDisplaySettingsMaterial data)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.SettingsPanel.NativeMethodInfoPtr__ctor_Public_Void_DebugDisplaySettingsMaterial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000878 RID: 2168 RVA: 0x000286EC File Offset: 0x000268EC
			// Note: this type is marked as 'beforefieldinit'.
			static SettingsPanel()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial>.NativeClassPtr, "SettingsPanel");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel>.NativeClassPtr);
				DebugDisplaySettingsMaterial.SettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel>.NativeClassPtr, 100664180);
				DebugDisplaySettingsMaterial.SettingsPanel.NativeMethodInfoPtr__ctor_Public_Void_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel>.NativeClassPtr, 100664181);
			}

			// Token: 0x06000879 RID: 2169 RVA: 0x000244B3 File Offset: 0x000226B3
			public SettingsPanel(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000681 RID: 1665
			private static readonly IntPtr NativeMethodInfoPtr_get_PanelName_Public_Virtual_get_String_0;

			// Token: 0x04000682 RID: 1666
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DebugDisplaySettingsMaterial_0;

			// Token: 0x0200008F RID: 143
			[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsMaterial/SettingsPanel/<>c__DisplayClass2_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDedaUnique : Object
			{
				// Token: 0x0600087A RID: 2170 RVA: 0x00028740 File Offset: 0x00026940
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDedaUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600087B RID: 2171 RVA: 0x0002878C File Offset: 0x0002698C
				[CallerCount(0)]
				public unsafe bool __ctor_b__0()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600087C RID: 2172 RVA: 0x000287DC File Offset: 0x000269DC
				[CallerCount(0)]
				public unsafe bool __ctor_b__1()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0600087D RID: 2173 RVA: 0x0002882C File Offset: 0x00026A2C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDedaUnique()
				{
					Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel>.NativeClassPtr, "<>c__DisplayClass2_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr);
					DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr, "data");
					DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr, 100664182);
					DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr, 100664183);
					DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique>.NativeClassPtr, 100664184);
				}

				// Token: 0x0600087E RID: 2174 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedDedaUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000308 RID: 776
				// (get) Token: 0x0600087F RID: 2175 RVA: 0x000288A8 File Offset: 0x00026AA8
				// (set) Token: 0x06000880 RID: 2176 RVA: 0x000288DC File Offset: 0x00026ADC
				public unsafe DebugDisplaySettingsMaterial data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeFieldInfoPtr_data);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsMaterial.SettingsPanel.ObjectCompilerGeneratedNPrivateSealedDedaUnique.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000683 RID: 1667
				private static readonly IntPtr NativeFieldInfoPtr_data;

				// Token: 0x04000684 RID: 1668
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000685 RID: 1669
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_0;

				// Token: 0x04000686 RID: 1670
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__1_Internal_Boolean_0;
			}
		}
	}
}
