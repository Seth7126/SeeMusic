using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x02000008 RID: 8
	public class DynamicAtlas : AtlasBase
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002AC4 File Offset: 0x00000CC4
		public unsafe bool isInitialized
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr_get_isInitialized_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002B14 File Offset: 0x00000D14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620450, XrefRangeEnd = 620455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnAssignedToPanel(IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicAtlas.NativeMethodInfoPtr_OnAssignedToPanel_Protected_Virtual_Void_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002B78 File Offset: 0x00000D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620455, XrefRangeEnd = 620460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnRemovedFromPanel(IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicAtlas.NativeMethodInfoPtr_OnRemovedFromPanel_Protected_Virtual_Void_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002BDC File Offset: 0x00000DDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620460, XrefRangeEnd = 620470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicAtlas.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002C2C File Offset: 0x00000E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620470, XrefRangeEnd = 620484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitPages()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr_InitPages_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002C70 File Offset: 0x00000E70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 620492, RefRangeEnd = 620494, XrefRangeStart = 620484, XrefRangeEnd = 620492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyPages()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr_DestroyPages_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002CB4 File Offset: 0x00000EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620494, XrefRangeEnd = 620529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool TryGetAtlas(VisualElement ve, Texture2D src, out TextureId atlas, out RectInt atlasRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &atlas;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &atlasRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicAtlas.NativeMethodInfoPtr_TryGetAtlas_Public_Virtual_Boolean_VisualElement_Texture2D_byref_TextureId_byref_RectInt_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002D68 File Offset: 0x00000F68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620529, XrefRangeEnd = 620543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ReturnAtlas(VisualElement ve, Texture2D src, TextureId atlas)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atlas;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicAtlas.NativeMethodInfoPtr_ReturnAtlas_Public_Virtual_Void_VisualElement_Texture2D_TextureId_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002DF8 File Offset: 0x00000FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620543, XrefRangeEnd = 620547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnUpdateDynamicTextures(IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicAtlas.NativeMethodInfoPtr_OnUpdateDynamicTextures_Protected_Virtual_Void_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002E5C File Offset: 0x0000105C
		[CallerCount(0)]
		public unsafe static bool IsTextureFormatSupported(TextureFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr_IsTextureFormatSupported_Internal_Static_Boolean_TextureFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002EB0 File Offset: 0x000010B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620547, XrefRangeEnd = 620552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsTextureValid(Texture2D texture, FilterMode atlasFilterMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atlasFilterMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicAtlas.NativeMethodInfoPtr_IsTextureValid_Public_Virtual_New_Boolean_Texture2D_FilterMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003798 File Offset: 0x00001998
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002F38 File Offset: 0x00001138
		public unsafe int minAtlasSize
		{
			get
			{
				return this.m_MinAtlasSize;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 620552, RefRangeEnd = 620553, XrefRangeStart = 620552, XrefRangeEnd = 620552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr_set_minAtlasSize_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000037B0 File Offset: 0x000019B0
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002F8C File Offset: 0x0000118C
		public unsafe int maxAtlasSize
		{
			get
			{
				return this.m_MaxAtlasSize;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 620553, RefRangeEnd = 620554, XrefRangeStart = 620553, XrefRangeEnd = 620553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr_set_maxAtlasSize_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002FE0 File Offset: 0x000011E0
		public unsafe static DynamicAtlasFilters defaultFilters
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 526182, RefRangeEnd = 526185, XrefRangeStart = 526182, XrefRangeEnd = 526185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr_get_defaultFilters_Public_Static_get_DynamicAtlasFilters_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000037C8 File Offset: 0x000019C8
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00003024 File Offset: 0x00001224
		public unsafe DynamicAtlasFilters activeFilters
		{
			get
			{
				return this.m_ActiveFilters;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 620554, RefRangeEnd = 620555, XrefRangeStart = 620554, XrefRangeEnd = 620554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr_set_activeFilters_Public_set_Void_DynamicAtlasFilters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00003078 File Offset: 0x00001278
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000030C8 File Offset: 0x000012C8
		public unsafe int maxSubTextureSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr_get_maxSubTextureSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 620555, RefRangeEnd = 620556, XrefRangeStart = 620555, XrefRangeEnd = 620555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr_set_maxSubTextureSize_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000037E0 File Offset: 0x000019E0
		// (set) Token: 0x06000033 RID: 51 RVA: 0x0000311C File Offset: 0x0000131C
		public unsafe DynamicAtlasCustomFilter customFilter
		{
			get
			{
				return this.m_CustomFilter;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 620558, RefRangeEnd = 620559, XrefRangeStart = 620556, XrefRangeEnd = 620558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr_set_customFilter_Public_set_Void_DynamicAtlasCustomFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003178 File Offset: 0x00001378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620559, XrefRangeEnd = 620583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicAtlas()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000031C4 File Offset: 0x000013C4
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicAtlas()
		{
			Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DynamicAtlas");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr);
			DynamicAtlas.NativeFieldInfoPtr_m_Database = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, "m_Database");
			DynamicAtlas.NativeFieldInfoPtr_m_PointPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, "m_PointPage");
			DynamicAtlas.NativeFieldInfoPtr_m_BilinearPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, "m_BilinearPage");
			DynamicAtlas.NativeFieldInfoPtr_m_ColorSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, "m_ColorSpace");
			DynamicAtlas.NativeFieldInfoPtr_m_Panels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, "m_Panels");
			DynamicAtlas.NativeFieldInfoPtr_m_MinAtlasSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, "m_MinAtlasSize");
			DynamicAtlas.NativeFieldInfoPtr_m_MaxAtlasSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, "m_MaxAtlasSize");
			DynamicAtlas.NativeFieldInfoPtr_m_MaxSubTextureSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, "m_MaxSubTextureSize");
			DynamicAtlas.NativeFieldInfoPtr_m_ActiveFilters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, "m_ActiveFilters");
			DynamicAtlas.NativeFieldInfoPtr_m_CustomFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, "m_CustomFilter");
			DynamicAtlas.NativeMethodInfoPtr_get_isInitialized_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663315);
			DynamicAtlas.NativeMethodInfoPtr_OnAssignedToPanel_Protected_Virtual_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663316);
			DynamicAtlas.NativeMethodInfoPtr_OnRemovedFromPanel_Protected_Virtual_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663317);
			DynamicAtlas.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663318);
			DynamicAtlas.NativeMethodInfoPtr_InitPages_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663319);
			DynamicAtlas.NativeMethodInfoPtr_DestroyPages_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663320);
			DynamicAtlas.NativeMethodInfoPtr_TryGetAtlas_Public_Virtual_Boolean_VisualElement_Texture2D_byref_TextureId_byref_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663321);
			DynamicAtlas.NativeMethodInfoPtr_ReturnAtlas_Public_Virtual_Void_VisualElement_Texture2D_TextureId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663322);
			DynamicAtlas.NativeMethodInfoPtr_OnUpdateDynamicTextures_Protected_Virtual_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663323);
			DynamicAtlas.NativeMethodInfoPtr_IsTextureFormatSupported_Internal_Static_Boolean_TextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663324);
			DynamicAtlas.NativeMethodInfoPtr_IsTextureValid_Public_Virtual_New_Boolean_Texture2D_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663325);
			DynamicAtlas.NativeMethodInfoPtr_set_minAtlasSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663326);
			DynamicAtlas.NativeMethodInfoPtr_set_maxAtlasSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663327);
			DynamicAtlas.NativeMethodInfoPtr_get_defaultFilters_Public_Static_get_DynamicAtlasFilters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663328);
			DynamicAtlas.NativeMethodInfoPtr_set_activeFilters_Public_set_Void_DynamicAtlasFilters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663329);
			DynamicAtlas.NativeMethodInfoPtr_get_maxSubTextureSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663330);
			DynamicAtlas.NativeMethodInfoPtr_set_maxSubTextureSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663331);
			DynamicAtlas.NativeMethodInfoPtr_set_customFilter_Public_set_Void_DynamicAtlasCustomFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663332);
			DynamicAtlas.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, 100663333);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003438 File Offset: 0x00001638
		public DynamicAtlas(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00003444 File Offset: 0x00001644
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00003478 File Offset: 0x00001678
		public unsafe Dictionary<Texture, DynamicAtlas.TextureInfo> m_Database
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_Database);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Texture, DynamicAtlas.TextureInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_Database), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000034A0 File Offset: 0x000016A0
		// (set) Token: 0x0600003A RID: 58 RVA: 0x000034D4 File Offset: 0x000016D4
		public unsafe DynamicAtlasPage m_PointPage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_PointPage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicAtlasPage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_PointPage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000034FC File Offset: 0x000016FC
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00003530 File Offset: 0x00001730
		public unsafe DynamicAtlasPage m_BilinearPage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_BilinearPage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicAtlasPage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_BilinearPage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00003558 File Offset: 0x00001758
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00003580 File Offset: 0x00001780
		public unsafe ColorSpace m_ColorSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_ColorSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_ColorSpace)) = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000035A4 File Offset: 0x000017A4
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000035D8 File Offset: 0x000017D8
		public unsafe List<IPanel> m_Panels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_Panels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IPanel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_Panels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00003600 File Offset: 0x00001800
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00003628 File Offset: 0x00001828
		public unsafe int m_MinAtlasSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_MinAtlasSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_MinAtlasSize)) = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0000364C File Offset: 0x0000184C
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00003674 File Offset: 0x00001874
		public unsafe int m_MaxAtlasSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_MaxAtlasSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_MaxAtlasSize)) = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003698 File Offset: 0x00001898
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000036C0 File Offset: 0x000018C0
		public unsafe int m_MaxSubTextureSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_MaxSubTextureSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_MaxSubTextureSize)) = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000036E4 File Offset: 0x000018E4
		// (set) Token: 0x06000048 RID: 72 RVA: 0x0000370C File Offset: 0x0000190C
		public unsafe DynamicAtlasFilters m_ActiveFilters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_ActiveFilters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_ActiveFilters)) = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003730 File Offset: 0x00001930
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00003764 File Offset: 0x00001964
		public unsafe DynamicAtlasCustomFilter m_CustomFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_CustomFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicAtlasCustomFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.NativeFieldInfoPtr_m_CustomFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003789 File Offset: 0x00001989
		public void SetDirty(Texture2D tex)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr_m_Database;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr_m_PointPage;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr_m_BilinearPage;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorSpace;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeFieldInfoPtr_m_Panels;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeFieldInfoPtr_m_MinAtlasSize;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxAtlasSize;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxSubTextureSize;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveFilters;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeFieldInfoPtr_m_CustomFilter;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_get_isInitialized_Internal_get_Boolean_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_OnAssignedToPanel_Protected_Virtual_Void_IPanel_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_OnRemovedFromPanel_Protected_Virtual_Void_IPanel_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Void_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_InitPages_Private_Void_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_DestroyPages_Private_Void_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_TryGetAtlas_Public_Virtual_Boolean_VisualElement_Texture2D_byref_TextureId_byref_RectInt_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_ReturnAtlas_Public_Virtual_Void_VisualElement_Texture2D_TextureId_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_OnUpdateDynamicTextures_Protected_Virtual_Void_IPanel_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_IsTextureFormatSupported_Internal_Static_Boolean_TextureFormat_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_IsTextureValid_Public_Virtual_New_Boolean_Texture2D_FilterMode_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_set_minAtlasSize_Public_set_Void_Int32_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_set_maxAtlasSize_Public_set_Void_Int32_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultFilters_Public_Static_get_DynamicAtlasFilters_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_set_activeFilters_Public_set_Void_DynamicAtlasFilters_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_get_maxSubTextureSize_Public_get_Int32_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_set_maxSubTextureSize_Public_set_Void_Int32_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_set_customFilter_Public_set_Void_DynamicAtlasCustomFilter_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000009 RID: 9
		public class TextureInfo : UnityEngine.UIElements.UIR.LinkedPoolItem<DynamicAtlas.TextureInfo>
		{
			// Token: 0x06000050 RID: 80 RVA: 0x000037F8 File Offset: 0x000019F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620440, XrefRangeEnd = 620446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static DynamicAtlas.TextureInfo Create()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.TextureInfo.NativeMethodInfoPtr_Create_Private_Static_TextureInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicAtlas.TextureInfo>(intPtr3) : null;
			}

			// Token: 0x06000051 RID: 81 RVA: 0x00003840 File Offset: 0x00001A40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620446, XrefRangeEnd = 620447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Reset(DynamicAtlas.TextureInfo info)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.TextureInfo.NativeMethodInfoPtr_Reset_Private_Static_Void_TextureInfo_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000052 RID: 82 RVA: 0x0000388C File Offset: 0x00001A8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620447, XrefRangeEnd = 620450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TextureInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicAtlas.TextureInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlas.TextureInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000053 RID: 83 RVA: 0x000038D8 File Offset: 0x00001AD8
			// Note: this type is marked as 'beforefieldinit'.
			static TextureInfo()
			{
				Il2CppClassPointerStore<DynamicAtlas.TextureInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicAtlas>.NativeClassPtr, "TextureInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicAtlas.TextureInfo>.NativeClassPtr);
				DynamicAtlas.TextureInfo.NativeFieldInfoPtr_page = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas.TextureInfo>.NativeClassPtr, "page");
				DynamicAtlas.TextureInfo.NativeFieldInfoPtr_counter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas.TextureInfo>.NativeClassPtr, "counter");
				DynamicAtlas.TextureInfo.NativeFieldInfoPtr_alloc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas.TextureInfo>.NativeClassPtr, "alloc");
				DynamicAtlas.TextureInfo.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas.TextureInfo>.NativeClassPtr, "rect");
				DynamicAtlas.TextureInfo.NativeFieldInfoPtr_pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlas.TextureInfo>.NativeClassPtr, "pool");
				DynamicAtlas.TextureInfo.NativeMethodInfoPtr_Create_Private_Static_TextureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas.TextureInfo>.NativeClassPtr, 100663334);
				DynamicAtlas.TextureInfo.NativeMethodInfoPtr_Reset_Private_Static_Void_TextureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas.TextureInfo>.NativeClassPtr, 100663335);
				DynamicAtlas.TextureInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlas.TextureInfo>.NativeClassPtr, 100663336);
			}

			// Token: 0x06000054 RID: 84 RVA: 0x000039A3 File Offset: 0x00001BA3
			public TextureInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x06000055 RID: 85 RVA: 0x000039AC File Offset: 0x00001BAC
			// (set) Token: 0x06000056 RID: 86 RVA: 0x000039E0 File Offset: 0x00001BE0
			public unsafe DynamicAtlasPage page
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.TextureInfo.NativeFieldInfoPtr_page);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicAtlasPage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.TextureInfo.NativeFieldInfoPtr_page), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x06000057 RID: 87 RVA: 0x00003A08 File Offset: 0x00001C08
			// (set) Token: 0x06000058 RID: 88 RVA: 0x00003A30 File Offset: 0x00001C30
			public unsafe int counter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.TextureInfo.NativeFieldInfoPtr_counter);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.TextureInfo.NativeFieldInfoPtr_counter)) = value;
				}
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000059 RID: 89 RVA: 0x00003A54 File Offset: 0x00001C54
			// (set) Token: 0x0600005A RID: 90 RVA: 0x00003A86 File Offset: 0x00001C86
			public UnityEngine.UIElements.UIR.Allocator2D.Alloc2D alloc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.TextureInfo.NativeFieldInfoPtr_alloc);
					return new UnityEngine.UIElements.UIR.Allocator2D.Alloc2D(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UnityEngine.UIElements.UIR.Allocator2D.Alloc2D>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.TextureInfo.NativeFieldInfoPtr_alloc), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UnityEngine.UIElements.UIR.Allocator2D.Alloc2D>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x0600005B RID: 91 RVA: 0x00003ABC File Offset: 0x00001CBC
			// (set) Token: 0x0600005C RID: 92 RVA: 0x00003AE4 File Offset: 0x00001CE4
			public unsafe RectInt rect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.TextureInfo.NativeFieldInfoPtr_rect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlas.TextureInfo.NativeFieldInfoPtr_rect)) = value;
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x0600005D RID: 93 RVA: 0x00003B08 File Offset: 0x00001D08
			// (set) Token: 0x0600005E RID: 94 RVA: 0x00003B33 File Offset: 0x00001D33
			public unsafe static UnityEngine.UIElements.UIR.LinkedPool<DynamicAtlas.TextureInfo> pool
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DynamicAtlas.TextureInfo.NativeFieldInfoPtr_pool, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.UIR.LinkedPool<DynamicAtlas.TextureInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DynamicAtlas.TextureInfo.NativeFieldInfoPtr_pool, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000038 RID: 56
			private static readonly IntPtr NativeFieldInfoPtr_page;

			// Token: 0x04000039 RID: 57
			private static readonly IntPtr NativeFieldInfoPtr_counter;

			// Token: 0x0400003A RID: 58
			private static readonly IntPtr NativeFieldInfoPtr_alloc;

			// Token: 0x0400003B RID: 59
			private static readonly IntPtr NativeFieldInfoPtr_rect;

			// Token: 0x0400003C RID: 60
			private static readonly IntPtr NativeFieldInfoPtr_pool;

			// Token: 0x0400003D RID: 61
			private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Static_TextureInfo_0;

			// Token: 0x0400003E RID: 62
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Static_Void_TextureInfo_0;

			// Token: 0x0400003F RID: 63
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
