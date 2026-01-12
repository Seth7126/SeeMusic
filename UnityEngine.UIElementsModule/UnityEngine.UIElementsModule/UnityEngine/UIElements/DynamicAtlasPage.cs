using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x02000250 RID: 592
	public class DynamicAtlasPage : Object
	{
		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x0008E404 File Offset: 0x0008C604
		// (set) Token: 0x06001E2E RID: 7726 RVA: 0x0008E454 File Offset: 0x0008C654
		public unsafe TextureId textureId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_get_textureId_Public_get_TextureId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_set_textureId_Private_set_Void_TextureId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x0008E4A8 File Offset: 0x0008C6A8
		// (set) Token: 0x06001E30 RID: 7728 RVA: 0x0008E500 File Offset: 0x0008C700
		public unsafe RenderTexture atlas
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_get_atlas_Public_get_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_set_atlas_Private_set_Void_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06001E31 RID: 7729 RVA: 0x0008E55C File Offset: 0x0008C75C
		public unsafe RenderTextureFormat format
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_get_format_Public_get_RenderTextureFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x0008E5AC File Offset: 0x0008C7AC
		public unsafe FilterMode filterMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_get_filterMode_Public_get_FilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x0008E5FC File Offset: 0x0008C7FC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 653496, RefRangeEnd = 653500, XrefRangeStart = 653476, XrefRangeEnd = 653496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicAtlasPage(RenderTextureFormat format, FilterMode filterMode, Vector2Int minSize, Vector2Int maxSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref filterMode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr__ctor_Public_Void_RenderTextureFormat_FilterMode_Vector2Int_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x0008E694 File Offset: 0x0008C894
		// (set) Token: 0x06001E35 RID: 7733 RVA: 0x0008E6E4 File Offset: 0x0008C8E4
		public unsafe bool disposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x0008E738 File Offset: 0x0008C938
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 653504, RefRangeEnd = 653506, XrefRangeStart = 653500, XrefRangeEnd = 653504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x0008E77C File Offset: 0x0008C97C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653506, XrefRangeEnd = 653533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicAtlasPage.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x0008E7DC File Offset: 0x0008C9DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 653546, RefRangeEnd = 653547, XrefRangeStart = 653533, XrefRangeEnd = 653546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryAdd(Texture2D image, out UnityEngine.UIElements.UIR.Allocator2D.Alloc2D alloc, out RectInt rect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(image);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rect;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_TryAdd_Public_Boolean_Texture2D_byref_Alloc2D_byref_RectInt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			alloc = ((intPtr4 == 0) ? null : new UnityEngine.UIElements.UIR.Allocator2D.Alloc2D(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x0008E888 File Offset: 0x0008CA88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 653562, RefRangeEnd = 653563, XrefRangeStart = 653547, XrefRangeEnd = 653562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(Texture2D image, RectInt rect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(image);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_Update_Public_Void_Texture2D_RectInt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x0008E8F4 File Offset: 0x0008CAF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 653571, RefRangeEnd = 653572, XrefRangeStart = 653563, XrefRangeEnd = 653571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(UnityEngine.UIElements.UIR.Allocator2D.Alloc2D alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(alloc));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_Remove_Public_Void_Alloc2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x0008E954 File Offset: 0x0008CB54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 653575, RefRangeEnd = 653577, XrefRangeStart = 653572, XrefRangeEnd = 653575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Commit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_Commit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x0008E998 File Offset: 0x0008CB98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 653619, RefRangeEnd = 653620, XrefRangeStart = 653577, XrefRangeEnd = 653619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateAtlasTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_UpdateAtlasTexture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x0008E9DC File Offset: 0x0008CBDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 653634, RefRangeEnd = 653635, XrefRangeStart = 653620, XrefRangeEnd = 653634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTexture CreateAtlasTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasPage.NativeMethodInfoPtr_CreateAtlasTexture_Private_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x0008EA34 File Offset: 0x0008CC34
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicAtlasPage()
		{
			Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DynamicAtlasPage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr);
			DynamicAtlasPage.NativeFieldInfoPtr_field_Private_TextureId_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "<textureId>k__BackingField");
			DynamicAtlasPage.NativeFieldInfoPtr_field_Private_RenderTexture_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "<atlas>k__BackingField");
			DynamicAtlasPage.NativeFieldInfoPtr_field_Private_RenderTextureFormat_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "<format>k__BackingField");
			DynamicAtlasPage.NativeFieldInfoPtr_field_Private_FilterMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "<filterMode>k__BackingField");
			DynamicAtlasPage.NativeFieldInfoPtr_field_Private_Vector2Int_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "<minSize>k__BackingField");
			DynamicAtlasPage.NativeFieldInfoPtr_field_Private_Vector2Int_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "<maxSize>k__BackingField");
			DynamicAtlasPage.NativeFieldInfoPtr_m_1Padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "m_1Padding");
			DynamicAtlasPage.NativeFieldInfoPtr_m_2Padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "m_2Padding");
			DynamicAtlasPage.NativeFieldInfoPtr_m_Allocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "m_Allocator");
			DynamicAtlasPage.NativeFieldInfoPtr_m_Blitter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "m_Blitter");
			DynamicAtlasPage.NativeFieldInfoPtr_m_CurrentSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "m_CurrentSize");
			DynamicAtlasPage.NativeFieldInfoPtr_s_TextureCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "s_TextureCounter");
			DynamicAtlasPage.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, "<disposed>k__BackingField");
			DynamicAtlasPage.NativeMethodInfoPtr_get_textureId_Public_get_TextureId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666814);
			DynamicAtlasPage.NativeMethodInfoPtr_set_textureId_Private_set_Void_TextureId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666815);
			DynamicAtlasPage.NativeMethodInfoPtr_get_atlas_Public_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666816);
			DynamicAtlasPage.NativeMethodInfoPtr_set_atlas_Private_set_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666817);
			DynamicAtlasPage.NativeMethodInfoPtr_get_format_Public_get_RenderTextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666818);
			DynamicAtlasPage.NativeMethodInfoPtr_get_filterMode_Public_get_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666819);
			DynamicAtlasPage.NativeMethodInfoPtr__ctor_Public_Void_RenderTextureFormat_FilterMode_Vector2Int_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666820);
			DynamicAtlasPage.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666821);
			DynamicAtlasPage.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666822);
			DynamicAtlasPage.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666823);
			DynamicAtlasPage.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666824);
			DynamicAtlasPage.NativeMethodInfoPtr_TryAdd_Public_Boolean_Texture2D_byref_Alloc2D_byref_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666825);
			DynamicAtlasPage.NativeMethodInfoPtr_Update_Public_Void_Texture2D_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666826);
			DynamicAtlasPage.NativeMethodInfoPtr_Remove_Public_Void_Alloc2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666827);
			DynamicAtlasPage.NativeMethodInfoPtr_Commit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666828);
			DynamicAtlasPage.NativeMethodInfoPtr_UpdateAtlasTexture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666829);
			DynamicAtlasPage.NativeMethodInfoPtr_CreateAtlasTexture_Private_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasPage>.NativeClassPtr, 100666830);
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x000022B4 File Offset: 0x000004B4
		public DynamicAtlasPage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x0008ECBC File Offset: 0x0008CEBC
		// (set) Token: 0x06001E41 RID: 7745 RVA: 0x0008ECE4 File Offset: 0x0008CEE4
		public unsafe TextureId field_Private_TextureId_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_TextureId_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_TextureId_0)) = value;
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x0008ED08 File Offset: 0x0008CF08
		// (set) Token: 0x06001E43 RID: 7747 RVA: 0x0008ED3C File Offset: 0x0008CF3C
		public unsafe RenderTexture field_Private_RenderTexture_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_RenderTexture_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_RenderTexture_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x0008ED64 File Offset: 0x0008CF64
		// (set) Token: 0x06001E45 RID: 7749 RVA: 0x0008ED8C File Offset: 0x0008CF8C
		public unsafe RenderTextureFormat field_Private_RenderTextureFormat_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_RenderTextureFormat_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_RenderTextureFormat_0)) = value;
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x0008EDB0 File Offset: 0x0008CFB0
		// (set) Token: 0x06001E47 RID: 7751 RVA: 0x0008EDD8 File Offset: 0x0008CFD8
		public unsafe FilterMode field_Private_FilterMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_FilterMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_FilterMode_0)) = value;
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06001E48 RID: 7752 RVA: 0x0008EDFC File Offset: 0x0008CFFC
		// (set) Token: 0x06001E49 RID: 7753 RVA: 0x0008EE24 File Offset: 0x0008D024
		public unsafe Vector2Int field_Private_Vector2Int_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_Vector2Int_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_Vector2Int_0)) = value;
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x0008EE48 File Offset: 0x0008D048
		// (set) Token: 0x06001E4B RID: 7755 RVA: 0x0008EE70 File Offset: 0x0008D070
		public unsafe Vector2Int field_Private_Vector2Int_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_Vector2Int_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_Vector2Int_1)) = value;
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x0008EE94 File Offset: 0x0008D094
		// (set) Token: 0x06001E4D RID: 7757 RVA: 0x0008EEBC File Offset: 0x0008D0BC
		public unsafe int m_1Padding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_m_1Padding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_m_1Padding)) = value;
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06001E4E RID: 7758 RVA: 0x0008EEE0 File Offset: 0x0008D0E0
		// (set) Token: 0x06001E4F RID: 7759 RVA: 0x0008EF08 File Offset: 0x0008D108
		public unsafe int m_2Padding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_m_2Padding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_m_2Padding)) = value;
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06001E50 RID: 7760 RVA: 0x0008EF2C File Offset: 0x0008D12C
		// (set) Token: 0x06001E51 RID: 7761 RVA: 0x0008EF60 File Offset: 0x0008D160
		public unsafe UnityEngine.UIElements.UIR.Allocator2D m_Allocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_m_Allocator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.UIR.Allocator2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_m_Allocator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06001E52 RID: 7762 RVA: 0x0008EF88 File Offset: 0x0008D188
		// (set) Token: 0x06001E53 RID: 7763 RVA: 0x0008EFBC File Offset: 0x0008D1BC
		public unsafe UnityEngine.UIElements.UIR.TextureBlitter m_Blitter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_m_Blitter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.UIR.TextureBlitter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_m_Blitter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06001E54 RID: 7764 RVA: 0x0008EFE4 File Offset: 0x0008D1E4
		// (set) Token: 0x06001E55 RID: 7765 RVA: 0x0008F00C File Offset: 0x0008D20C
		public unsafe Vector2Int m_CurrentSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_m_CurrentSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_m_CurrentSize)) = value;
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06001E56 RID: 7766 RVA: 0x0008F030 File Offset: 0x0008D230
		// (set) Token: 0x06001E57 RID: 7767 RVA: 0x0008F04E File Offset: 0x0008D24E
		public unsafe static int s_TextureCounter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DynamicAtlasPage.NativeFieldInfoPtr_s_TextureCounter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicAtlasPage.NativeFieldInfoPtr_s_TextureCounter, (void*)(&value));
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06001E58 RID: 7768 RVA: 0x0008F060 File Offset: 0x0008D260
		// (set) Token: 0x06001E59 RID: 7769 RVA: 0x0008F088 File Offset: 0x0008D288
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasPage.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x00003789 File Offset: 0x00001989
		public Vector2Int minSize
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06001E5B RID: 7771 RVA: 0x00003789 File Offset: 0x00001989
		public Vector2Int maxSize
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06001E5C RID: 7772 RVA: 0x0008F0A9 File Offset: 0x0008D2A9
		public Vector2Int currentSize
		{
			get
			{
				return this.m_CurrentSize;
			}
		}

		// Token: 0x040014B7 RID: 5303
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureId_0;

		// Token: 0x040014B8 RID: 5304
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTexture_0;

		// Token: 0x040014B9 RID: 5305
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTextureFormat_0;

		// Token: 0x040014BA RID: 5306
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FilterMode_0;

		// Token: 0x040014BB RID: 5307
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2Int_0;

		// Token: 0x040014BC RID: 5308
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2Int_1;

		// Token: 0x040014BD RID: 5309
		private static readonly IntPtr NativeFieldInfoPtr_m_1Padding;

		// Token: 0x040014BE RID: 5310
		private static readonly IntPtr NativeFieldInfoPtr_m_2Padding;

		// Token: 0x040014BF RID: 5311
		private static readonly IntPtr NativeFieldInfoPtr_m_Allocator;

		// Token: 0x040014C0 RID: 5312
		private static readonly IntPtr NativeFieldInfoPtr_m_Blitter;

		// Token: 0x040014C1 RID: 5313
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentSize;

		// Token: 0x040014C2 RID: 5314
		private static readonly IntPtr NativeFieldInfoPtr_s_TextureCounter;

		// Token: 0x040014C3 RID: 5315
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040014C4 RID: 5316
		private static readonly IntPtr NativeMethodInfoPtr_get_textureId_Public_get_TextureId_0;

		// Token: 0x040014C5 RID: 5317
		private static readonly IntPtr NativeMethodInfoPtr_set_textureId_Private_set_Void_TextureId_0;

		// Token: 0x040014C6 RID: 5318
		private static readonly IntPtr NativeMethodInfoPtr_get_atlas_Public_get_RenderTexture_0;

		// Token: 0x040014C7 RID: 5319
		private static readonly IntPtr NativeMethodInfoPtr_set_atlas_Private_set_Void_RenderTexture_0;

		// Token: 0x040014C8 RID: 5320
		private static readonly IntPtr NativeMethodInfoPtr_get_format_Public_get_RenderTextureFormat_0;

		// Token: 0x040014C9 RID: 5321
		private static readonly IntPtr NativeMethodInfoPtr_get_filterMode_Public_get_FilterMode_0;

		// Token: 0x040014CA RID: 5322
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderTextureFormat_FilterMode_Vector2Int_Vector2Int_0;

		// Token: 0x040014CB RID: 5323
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

		// Token: 0x040014CC RID: 5324
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x040014CD RID: 5325
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040014CE RID: 5326
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x040014CF RID: 5327
		private static readonly IntPtr NativeMethodInfoPtr_TryAdd_Public_Boolean_Texture2D_byref_Alloc2D_byref_RectInt_0;

		// Token: 0x040014D0 RID: 5328
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_Texture2D_RectInt_0;

		// Token: 0x040014D1 RID: 5329
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_Alloc2D_0;

		// Token: 0x040014D2 RID: 5330
		private static readonly IntPtr NativeMethodInfoPtr_Commit_Public_Void_0;

		// Token: 0x040014D3 RID: 5331
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAtlasTexture_Private_Void_0;

		// Token: 0x040014D4 RID: 5332
		private static readonly IntPtr NativeMethodInfoPtr_CreateAtlasTexture_Private_RenderTexture_0;
	}
}
