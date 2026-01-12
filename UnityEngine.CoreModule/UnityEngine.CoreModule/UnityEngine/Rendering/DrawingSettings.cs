using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008DF RID: 2271
	[StructLayout(2)]
	public struct DrawingSettings
	{
		// Token: 0x06002EBB RID: 11963 RVA: 0x00095900 File Offset: 0x00093B00
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 843467, RefRangeEnd = 843472, XrefRangeStart = 843462, XrefRangeEnd = 843467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DrawingSettings(ShaderTagId shaderPassName, SortingSettings sortingSettings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref shaderPassName;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortingSettings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr__ctor_Public_Void_ShaderTagId_SortingSettings_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06002EBC RID: 11964 RVA: 0x00095958 File Offset: 0x00093B58
		// (set) Token: 0x06002EBD RID: 11965 RVA: 0x0009599C File Offset: 0x00093B9C
		public unsafe SortingSettings sortingSettings
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 843472, RefRangeEnd = 843474, XrefRangeStart = 843472, XrefRangeEnd = 843472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_get_sortingSettings_Public_get_SortingSettings_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 843474, RefRangeEnd = 843477, XrefRangeStart = 843474, XrefRangeEnd = 843474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_set_sortingSettings_Public_set_Void_SortingSettings_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06002ECE RID: 11982 RVA: 0x00095FE8 File Offset: 0x000941E8
		// (set) Token: 0x06002EBE RID: 11966 RVA: 0x000959E4 File Offset: 0x00093BE4
		public unsafe PerObjectData perObjectData
		{
			get
			{
				return this.m_PerObjectData;
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 843477, RefRangeEnd = 843483, XrefRangeStart = 843477, XrefRangeEnd = 843477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_set_perObjectData_Public_set_Void_PerObjectData_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06002ECF RID: 11983 RVA: 0x00096000 File Offset: 0x00094200
		// (set) Token: 0x06002EBF RID: 11967 RVA: 0x00095A2C File Offset: 0x00093C2C
		public unsafe bool enableDynamicBatching
		{
			get
			{
				return (this.m_Flags & DrawRendererFlags.EnableDynamicBatching) > DrawRendererFlags.None;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 843483, RefRangeEnd = 843485, XrefRangeStart = 843483, XrefRangeEnd = 843483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_set_enableDynamicBatching_Public_set_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06002ED0 RID: 11984 RVA: 0x00096020 File Offset: 0x00094220
		// (set) Token: 0x06002EC0 RID: 11968 RVA: 0x00095A74 File Offset: 0x00093C74
		public unsafe bool enableInstancing
		{
			get
			{
				return (this.m_Flags & DrawRendererFlags.EnableInstancing) > DrawRendererFlags.None;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 843485, RefRangeEnd = 843487, XrefRangeStart = 843485, XrefRangeEnd = 843485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_set_enableInstancing_Public_set_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06002ED1 RID: 11985 RVA: 0x00096040 File Offset: 0x00094240
		// (set) Token: 0x06002EC1 RID: 11969 RVA: 0x00095ABC File Offset: 0x00093CBC
		public unsafe Material overrideMaterial
		{
			get
			{
				return (this.m_OverrideMaterialInstanceId != 0) ? Object.FindObjectFromInstanceID(this.m_OverrideMaterialInstanceId).TryCast<Material>() : null;
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 843488, RefRangeEnd = 843493, XrefRangeStart = 843487, XrefRangeEnd = 843488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_set_overrideMaterial_Public_set_Void_Material_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06002ED2 RID: 11986 RVA: 0x00096070 File Offset: 0x00094270
		// (set) Token: 0x06002EC2 RID: 11970 RVA: 0x00095B08 File Offset: 0x00093D08
		public unsafe int overrideMaterialPassIndex
		{
			get
			{
				return this.m_OverrideMaterialPassIndex;
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 843493, RefRangeEnd = 843498, XrefRangeStart = 843493, XrefRangeEnd = 843493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_set_overrideMaterialPassIndex_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06002ED3 RID: 11987 RVA: 0x00096088 File Offset: 0x00094288
		// (set) Token: 0x06002EC3 RID: 11971 RVA: 0x00095B50 File Offset: 0x00093D50
		public unsafe Material fallbackMaterial
		{
			get
			{
				return (this.m_fallbackMaterialInstanceId != 0) ? Object.FindObjectFromInstanceID(this.m_fallbackMaterialInstanceId).TryCast<Material>() : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 843499, RefRangeEnd = 843500, XrefRangeStart = 843498, XrefRangeEnd = 843499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_set_fallbackMaterial_Public_set_Void_Material_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06002ED4 RID: 11988 RVA: 0x000960B8 File Offset: 0x000942B8
		// (set) Token: 0x06002EC4 RID: 11972 RVA: 0x00095B9C File Offset: 0x00093D9C
		public unsafe int mainLightIndex
		{
			get
			{
				return this.m_MainLightIndex;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 624158, RefRangeEnd = 624159, XrefRangeStart = 624158, XrefRangeEnd = 624159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_set_mainLightIndex_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x00095BE4 File Offset: 0x00093DE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843504, RefRangeEnd = 843506, XrefRangeStart = 843500, XrefRangeEnd = 843504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShaderTagId GetShaderPassName(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_GetShaderPassName_Public_ShaderTagId_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x00095C38 File Offset: 0x00093E38
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 843510, RefRangeEnd = 843518, XrefRangeStart = 843506, XrefRangeEnd = 843510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetShaderPassName(int index, ShaderTagId shaderPassName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPassName;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_SetShaderPassName_Public_Void_Int32_ShaderTagId_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EC7 RID: 11975 RVA: 0x00095C90 File Offset: 0x00093E90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843528, RefRangeEnd = 843529, XrefRangeStart = 843518, XrefRangeEnd = 843528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(DrawingSettings other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DrawingSettings_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x00095CE4 File Offset: 0x00093EE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843529, XrefRangeEnd = 843535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x00095D3C File Offset: 0x00093F3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843535, XrefRangeEnd = 843536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DrawingSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x00095D80 File Offset: 0x00093F80
		// Note: this type is marked as 'beforefieldinit'.
		static DrawingSettings()
		{
			Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "DrawingSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr);
			DrawingSettings.NativeFieldInfoPtr_maxShaderPasses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, "maxShaderPasses");
			DrawingSettings.NativeFieldInfoPtr_m_SortingSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, "m_SortingSettings");
			DrawingSettings.NativeFieldInfoPtr_shaderPassNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, "shaderPassNames");
			DrawingSettings.NativeFieldInfoPtr_m_PerObjectData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, "m_PerObjectData");
			DrawingSettings.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, "m_Flags");
			DrawingSettings.NativeFieldInfoPtr_m_OverrideMaterialInstanceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, "m_OverrideMaterialInstanceId");
			DrawingSettings.NativeFieldInfoPtr_m_OverrideMaterialPassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, "m_OverrideMaterialPassIndex");
			DrawingSettings.NativeFieldInfoPtr_m_fallbackMaterialInstanceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, "m_fallbackMaterialInstanceId");
			DrawingSettings.NativeFieldInfoPtr_m_MainLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, "m_MainLightIndex");
			DrawingSettings.NativeFieldInfoPtr_m_UseSrpBatcher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, "m_UseSrpBatcher");
			DrawingSettings.NativeMethodInfoPtr__ctor_Public_Void_ShaderTagId_SortingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666667);
			DrawingSettings.NativeMethodInfoPtr_get_sortingSettings_Public_get_SortingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666668);
			DrawingSettings.NativeMethodInfoPtr_set_sortingSettings_Public_set_Void_SortingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666669);
			DrawingSettings.NativeMethodInfoPtr_set_perObjectData_Public_set_Void_PerObjectData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666670);
			DrawingSettings.NativeMethodInfoPtr_set_enableDynamicBatching_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666671);
			DrawingSettings.NativeMethodInfoPtr_set_enableInstancing_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666672);
			DrawingSettings.NativeMethodInfoPtr_set_overrideMaterial_Public_set_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666673);
			DrawingSettings.NativeMethodInfoPtr_set_overrideMaterialPassIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666674);
			DrawingSettings.NativeMethodInfoPtr_set_fallbackMaterial_Public_set_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666675);
			DrawingSettings.NativeMethodInfoPtr_set_mainLightIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666676);
			DrawingSettings.NativeMethodInfoPtr_GetShaderPassName_Public_ShaderTagId_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666677);
			DrawingSettings.NativeMethodInfoPtr_SetShaderPassName_Public_Void_Int32_ShaderTagId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666678);
			DrawingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DrawingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666679);
			DrawingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666680);
			DrawingSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, 100666681);
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x00095FA4 File Offset: 0x000941A4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, ref this));
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06002ECC RID: 11980 RVA: 0x00095FB8 File Offset: 0x000941B8
		// (set) Token: 0x06002ECD RID: 11981 RVA: 0x00095FD6 File Offset: 0x000941D6
		public unsafe static int maxShaderPasses
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DrawingSettings.NativeFieldInfoPtr_maxShaderPasses, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DrawingSettings.NativeFieldInfoPtr_maxShaderPasses, (void*)(&value));
			}
		}

		// Token: 0x06002ED5 RID: 11989 RVA: 0x000960D0 File Offset: 0x000942D0
		public static bool operator ==(DrawingSettings left, DrawingSettings right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002ED6 RID: 11990 RVA: 0x000960EC File Offset: 0x000942EC
		public static bool operator !=(DrawingSettings left, DrawingSettings right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001D04 RID: 7428
		private static readonly IntPtr NativeFieldInfoPtr_maxShaderPasses;

		// Token: 0x04001D05 RID: 7429
		private static readonly IntPtr NativeFieldInfoPtr_m_SortingSettings;

		// Token: 0x04001D06 RID: 7430
		private static readonly IntPtr NativeFieldInfoPtr_shaderPassNames;

		// Token: 0x04001D07 RID: 7431
		private static readonly IntPtr NativeFieldInfoPtr_m_PerObjectData;

		// Token: 0x04001D08 RID: 7432
		private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

		// Token: 0x04001D09 RID: 7433
		private static readonly IntPtr NativeFieldInfoPtr_m_OverrideMaterialInstanceId;

		// Token: 0x04001D0A RID: 7434
		private static readonly IntPtr NativeFieldInfoPtr_m_OverrideMaterialPassIndex;

		// Token: 0x04001D0B RID: 7435
		private static readonly IntPtr NativeFieldInfoPtr_m_fallbackMaterialInstanceId;

		// Token: 0x04001D0C RID: 7436
		private static readonly IntPtr NativeFieldInfoPtr_m_MainLightIndex;

		// Token: 0x04001D0D RID: 7437
		private static readonly IntPtr NativeFieldInfoPtr_m_UseSrpBatcher;

		// Token: 0x04001D0E RID: 7438
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ShaderTagId_SortingSettings_0;

		// Token: 0x04001D0F RID: 7439
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingSettings_Public_get_SortingSettings_0;

		// Token: 0x04001D10 RID: 7440
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingSettings_Public_set_Void_SortingSettings_0;

		// Token: 0x04001D11 RID: 7441
		private static readonly IntPtr NativeMethodInfoPtr_set_perObjectData_Public_set_Void_PerObjectData_0;

		// Token: 0x04001D12 RID: 7442
		private static readonly IntPtr NativeMethodInfoPtr_set_enableDynamicBatching_Public_set_Void_Boolean_0;

		// Token: 0x04001D13 RID: 7443
		private static readonly IntPtr NativeMethodInfoPtr_set_enableInstancing_Public_set_Void_Boolean_0;

		// Token: 0x04001D14 RID: 7444
		private static readonly IntPtr NativeMethodInfoPtr_set_overrideMaterial_Public_set_Void_Material_0;

		// Token: 0x04001D15 RID: 7445
		private static readonly IntPtr NativeMethodInfoPtr_set_overrideMaterialPassIndex_Public_set_Void_Int32_0;

		// Token: 0x04001D16 RID: 7446
		private static readonly IntPtr NativeMethodInfoPtr_set_fallbackMaterial_Public_set_Void_Material_0;

		// Token: 0x04001D17 RID: 7447
		private static readonly IntPtr NativeMethodInfoPtr_set_mainLightIndex_Public_set_Void_Int32_0;

		// Token: 0x04001D18 RID: 7448
		private static readonly IntPtr NativeMethodInfoPtr_GetShaderPassName_Public_ShaderTagId_Int32_0;

		// Token: 0x04001D19 RID: 7449
		private static readonly IntPtr NativeMethodInfoPtr_SetShaderPassName_Public_Void_Int32_ShaderTagId_0;

		// Token: 0x04001D1A RID: 7450
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DrawingSettings_0;

		// Token: 0x04001D1B RID: 7451
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001D1C RID: 7452
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001D1D RID: 7453
		[FieldOffset(0)]
		public SortingSettings m_SortingSettings;

		// Token: 0x04001D1E RID: 7454
		[FieldOffset(224)]
		public DrawingSettings._shaderPassNames_e__FixedBuffer shaderPassNames;

		// Token: 0x04001D1F RID: 7455
		[FieldOffset(288)]
		public PerObjectData m_PerObjectData;

		// Token: 0x04001D20 RID: 7456
		[FieldOffset(292)]
		public DrawRendererFlags m_Flags;

		// Token: 0x04001D21 RID: 7457
		[FieldOffset(296)]
		public int m_OverrideMaterialInstanceId;

		// Token: 0x04001D22 RID: 7458
		[FieldOffset(300)]
		public int m_OverrideMaterialPassIndex;

		// Token: 0x04001D23 RID: 7459
		[FieldOffset(304)]
		public int m_fallbackMaterialInstanceId;

		// Token: 0x04001D24 RID: 7460
		[FieldOffset(308)]
		public int m_MainLightIndex;

		// Token: 0x04001D25 RID: 7461
		[FieldOffset(312)]
		public int m_UseSrpBatcher;

		// Token: 0x04001D26 RID: 7462
		public const int kMaxShaderPasses = 16;

		// Token: 0x020008E0 RID: 2272
		[ObfuscatedName("UnityEngine.Rendering.DrawingSettings/<shaderPassNames>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _shaderPassNames_e__FixedBuffer
		{
			// Token: 0x06002ED7 RID: 11991 RVA: 0x00096109 File Offset: 0x00094309
			// Note: this type is marked as 'beforefieldinit'.
			static _shaderPassNames_e__FixedBuffer()
			{
				Il2CppClassPointerStore<DrawingSettings._shaderPassNames_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DrawingSettings>.NativeClassPtr, "<shaderPassNames>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DrawingSettings._shaderPassNames_e__FixedBuffer>.NativeClassPtr);
				DrawingSettings._shaderPassNames_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DrawingSettings._shaderPassNames_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x06002ED8 RID: 11992 RVA: 0x0009613D File Offset: 0x0009433D
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DrawingSettings._shaderPassNames_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04001D27 RID: 7463
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04001D28 RID: 7464
			[FieldOffset(0)]
			public int FixedElementField;
		}

		// Token: 0x020008E1 RID: 2273
		public struct <shaderPassNames>e__FixedBuffer
		{
		}
	}
}
