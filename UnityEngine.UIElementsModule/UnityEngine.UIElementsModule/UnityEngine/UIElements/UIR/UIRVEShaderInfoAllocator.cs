using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000330 RID: 816
	public sealed class UIRVEShaderInfoAllocator : ValueType
	{
		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06002B09 RID: 11017 RVA: 0x000C9BAC File Offset: 0x000C7DAC
		public unsafe static int pageWidth
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_get_pageWidth_Private_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06002B0A RID: 11018 RVA: 0x000C9BF0 File Offset: 0x000C7DF0
		public unsafe static int pageHeight
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_get_pageHeight_Private_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x000C9C34 File Offset: 0x000C7E34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 668350, RefRangeEnd = 668353, XrefRangeStart = 668347, XrefRangeEnd = 668350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2Int AllocToTexelCoord(ref BitmapAllocator32 allocator, BMPAlloc alloc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(allocator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alloc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocToTexelCoord_Private_Static_Vector2Int_byref_BitmapAllocator32_BMPAlloc_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x000C9CA0 File Offset: 0x000C7EA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 668353, XrefRangeEnd = 668356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int AllocToConstantBufferIndex(BMPAlloc alloc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocToConstantBufferIndex_Private_Static_Int32_BMPAlloc_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x000C9CF4 File Offset: 0x000C7EF4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 668369, RefRangeEnd = 668374, XrefRangeStart = 668356, XrefRangeEnd = 668369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AtlasRectMatchesPage(ref BitmapAllocator32 allocator, BMPAlloc defAlloc, RectInt atlasRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(allocator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defAlloc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atlasRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AtlasRectMatchesPage_Private_Static_Boolean_byref_BitmapAllocator32_BMPAlloc_RectInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06002B0E RID: 11022 RVA: 0x000C9D74 File Offset: 0x000C7F74
		public unsafe NativeSlice<Transform3x4> transformConstants
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 668377, RefRangeEnd = 668379, XrefRangeStart = 668374, XrefRangeEnd = 668377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_get_transformConstants_Public_get_NativeSlice_1_Transform3x4_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeSlice<Transform3x4>(intPtr);
			}
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06002B0F RID: 11023 RVA: 0x000C9DC4 File Offset: 0x000C7FC4
		public unsafe NativeSlice<Vector4> clipRectConstants
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 668382, RefRangeEnd = 668384, XrefRangeStart = 668379, XrefRangeEnd = 668382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_get_clipRectConstants_Public_get_NativeSlice_1_Vector4_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeSlice<Vector4>(intPtr);
			}
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06002B10 RID: 11024 RVA: 0x000C9E14 File Offset: 0x000C8014
		public unsafe Texture atlas
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 668390, RefRangeEnd = 668392, XrefRangeStart = 668384, XrefRangeEnd = 668390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_get_atlas_Public_get_Texture_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x000C9E70 File Offset: 0x000C8070
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668463, RefRangeEnd = 668464, XrefRangeStart = 668392, XrefRangeEnd = 668463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Construct()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_Construct_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x000C9EB8 File Offset: 0x000C80B8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 668509, RefRangeEnd = 668514, XrefRangeStart = 668464, XrefRangeEnd = 668509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReallyCreateStorage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_ReallyCreateStorage_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x000C9F00 File Offset: 0x000C8100
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668524, RefRangeEnd = 668525, XrefRangeStart = 668514, XrefRangeEnd = 668524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_Dispose_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x000C9F48 File Offset: 0x000C8148
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668525, RefRangeEnd = 668526, XrefRangeStart = 668525, XrefRangeEnd = 668525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IssuePendingStorageChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_IssuePendingStorageChanges_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x000C9F90 File Offset: 0x000C8190
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668541, RefRangeEnd = 668542, XrefRangeStart = 668526, XrefRangeEnd = 668541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BMPAlloc AllocTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocTransform_Public_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x000C9FE8 File Offset: 0x000C81E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668557, RefRangeEnd = 668558, XrefRangeStart = 668542, XrefRangeEnd = 668557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BMPAlloc AllocClipRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocClipRect_Public_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x000CA040 File Offset: 0x000C8240
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668563, RefRangeEnd = 668564, XrefRangeStart = 668558, XrefRangeEnd = 668563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BMPAlloc AllocOpacity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocOpacity_Public_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B18 RID: 11032 RVA: 0x000CA098 File Offset: 0x000C8298
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 668569, RefRangeEnd = 668575, XrefRangeStart = 668564, XrefRangeEnd = 668569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BMPAlloc AllocColor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocColor_Public_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x000CA0F0 File Offset: 0x000C82F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668580, RefRangeEnd = 668581, XrefRangeStart = 668575, XrefRangeEnd = 668580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BMPAlloc AllocTextCoreSettings(TextCoreSettings settings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref settings;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocTextCoreSettings_Public_BMPAlloc_TextCoreSettings_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x000CA158 File Offset: 0x000C8358
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 668597, RefRangeEnd = 668600, XrefRangeStart = 668581, XrefRangeEnd = 668597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTransformValue(BMPAlloc alloc, Matrix4x4 xform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xform;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_SetTransformValue_Public_Void_BMPAlloc_Matrix4x4_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x000CA1C4 File Offset: 0x000C83C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 668613, RefRangeEnd = 668615, XrefRangeStart = 668600, XrefRangeEnd = 668613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetClipRectValue(BMPAlloc alloc, Vector4 clipRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clipRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_SetClipRectValue_Public_Void_BMPAlloc_Vector4_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x000CA230 File Offset: 0x000C8430
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 668626, RefRangeEnd = 668628, XrefRangeStart = 668615, XrefRangeEnd = 668626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOpacityValue(BMPAlloc alloc, float opacity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_SetOpacityValue_Public_Void_BMPAlloc_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B1D RID: 11037 RVA: 0x000CA29C File Offset: 0x000C849C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 668640, RefRangeEnd = 668647, XrefRangeStart = 668628, XrefRangeEnd = 668640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColorValue(BMPAlloc alloc, Color color, bool isEditorContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isEditorContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_SetColorValue_Public_Void_BMPAlloc_Color_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x000CA31C File Offset: 0x000C851C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 668669, RefRangeEnd = 668671, XrefRangeStart = 668647, XrefRangeEnd = 668669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTextCoreSettingValue(BMPAlloc alloc, TextCoreSettings settings, bool isEditorContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref settings;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isEditorContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_SetTextCoreSettingValue_Public_Void_BMPAlloc_TextCoreSettings_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B1F RID: 11039 RVA: 0x000CA39C File Offset: 0x000C859C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668679, RefRangeEnd = 668680, XrefRangeStart = 668671, XrefRangeEnd = 668679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeTransform(BMPAlloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_FreeTransform_Public_Void_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x000CA3F8 File Offset: 0x000C85F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 668688, RefRangeEnd = 668690, XrefRangeStart = 668680, XrefRangeEnd = 668688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeClipRect(BMPAlloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_FreeClipRect_Public_Void_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B21 RID: 11041 RVA: 0x000CA454 File Offset: 0x000C8654
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668698, RefRangeEnd = 668699, XrefRangeStart = 668690, XrefRangeEnd = 668698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeOpacity(BMPAlloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_FreeOpacity_Public_Void_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B22 RID: 11042 RVA: 0x000CA4B0 File Offset: 0x000C86B0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 668707, RefRangeEnd = 668713, XrefRangeStart = 668699, XrefRangeEnd = 668707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeColor(BMPAlloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_FreeColor_Public_Void_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B23 RID: 11043 RVA: 0x000CA50C File Offset: 0x000C870C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668721, RefRangeEnd = 668722, XrefRangeStart = 668713, XrefRangeEnd = 668721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeTextCoreSettings(BMPAlloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_FreeTextCoreSettings_Public_Void_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x000CA568 File Offset: 0x000C8768
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668736, RefRangeEnd = 668737, XrefRangeStart = 668722, XrefRangeEnd = 668736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 TransformAllocToVertexData(BMPAlloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_TransformAllocToVertexData_Public_Color32_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x000CA5D0 File Offset: 0x000C87D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668751, RefRangeEnd = 668752, XrefRangeStart = 668737, XrefRangeEnd = 668751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 ClipRectAllocToVertexData(BMPAlloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_ClipRectAllocToVertexData_Public_Color32_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B26 RID: 11046 RVA: 0x000CA638 File Offset: 0x000C8838
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668766, RefRangeEnd = 668767, XrefRangeStart = 668752, XrefRangeEnd = 668766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 OpacityAllocToVertexData(BMPAlloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_OpacityAllocToVertexData_Public_Color32_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x000CA6A0 File Offset: 0x000C88A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668781, RefRangeEnd = 668782, XrefRangeStart = 668767, XrefRangeEnd = 668781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 ColorAllocToVertexData(BMPAlloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_ColorAllocToVertexData_Public_Color32_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x000CA708 File Offset: 0x000C8908
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668796, RefRangeEnd = 668797, XrefRangeStart = 668782, XrefRangeEnd = 668796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color32 TextCoreSettingsToVertexData(BMPAlloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRVEShaderInfoAllocator.NativeMethodInfoPtr_TextCoreSettingsToVertexData_Public_Color32_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B29 RID: 11049 RVA: 0x000CA770 File Offset: 0x000C8970
		// Note: this type is marked as 'beforefieldinit'.
		static UIRVEShaderInfoAllocator()
		{
			Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "UIRVEShaderInfoAllocator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr);
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_Storage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "m_Storage");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_TransformAllocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "m_TransformAllocator");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_ClipRectAllocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "m_ClipRectAllocator");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_OpacityAllocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "m_OpacityAllocator");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_ColorAllocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "m_ColorAllocator");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_TextSettingsAllocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "m_TextSettingsAllocator");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_StorageReallyCreated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "m_StorageReallyCreated");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_VertexTexturingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "m_VertexTexturingEnabled");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_Transforms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "m_Transforms");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_ClipRects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "m_ClipRects");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformTexel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "identityTransformTexel");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_infiniteClipRectTexel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "infiniteClipRectTexel");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_fullOpacityTexel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "fullOpacityTexel");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_clearColorTexel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "clearColorTexel");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_defaultTextCoreSettingsTexel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "defaultTextCoreSettingsTexel");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "identityTransformValue");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformRow0Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "identityTransformRow0Value");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformRow1Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "identityTransformRow1Value");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformRow2Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "identityTransformRow2Value");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_infiniteClipRectValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "infiniteClipRectValue");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_fullOpacityValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "fullOpacityValue");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_clearColorValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "clearColorValue");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_defaultTextCoreSettingsValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "defaultTextCoreSettingsValue");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "identityTransform");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_infiniteClipRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "infiniteClipRect");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_fullOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "fullOpacity");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_clearColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "clearColor");
			UIRVEShaderInfoAllocator.NativeFieldInfoPtr_defaultTextCoreSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, "defaultTextCoreSettings");
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_get_pageWidth_Private_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668188);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_get_pageHeight_Private_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668189);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocToTexelCoord_Private_Static_Vector2Int_byref_BitmapAllocator32_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668190);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocToConstantBufferIndex_Private_Static_Int32_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668191);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AtlasRectMatchesPage_Private_Static_Boolean_byref_BitmapAllocator32_BMPAlloc_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668192);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_get_transformConstants_Public_get_NativeSlice_1_Transform3x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668193);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_get_clipRectConstants_Public_get_NativeSlice_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668194);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_get_atlas_Public_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668195);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_Construct_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668196);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_ReallyCreateStorage_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668197);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_Dispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668198);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_IssuePendingStorageChanges_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668199);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocTransform_Public_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668200);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocClipRect_Public_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668201);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocOpacity_Public_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668202);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocColor_Public_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668203);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_AllocTextCoreSettings_Public_BMPAlloc_TextCoreSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668204);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_SetTransformValue_Public_Void_BMPAlloc_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668205);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_SetClipRectValue_Public_Void_BMPAlloc_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668206);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_SetOpacityValue_Public_Void_BMPAlloc_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668207);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_SetColorValue_Public_Void_BMPAlloc_Color_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668208);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_SetTextCoreSettingValue_Public_Void_BMPAlloc_TextCoreSettings_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668209);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_FreeTransform_Public_Void_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668210);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_FreeClipRect_Public_Void_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668211);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_FreeOpacity_Public_Void_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668212);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_FreeColor_Public_Void_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668213);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_FreeTextCoreSettings_Public_Void_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668214);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_TransformAllocToVertexData_Public_Color32_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668215);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_ClipRectAllocToVertexData_Public_Color32_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668216);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_OpacityAllocToVertexData_Public_Color32_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668217);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_ColorAllocToVertexData_Public_Color32_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668218);
			UIRVEShaderInfoAllocator.NativeMethodInfoPtr_TextCoreSettingsToVertexData_Public_Color32_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, 100668219);
		}

		// Token: 0x06002B2A RID: 11050 RVA: 0x0000679C File Offset: 0x0000499C
		public UIRVEShaderInfoAllocator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x000CAC50 File Offset: 0x000C8E50
		public UIRVEShaderInfoAllocator()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr))
		{
		}

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06002B2C RID: 11052 RVA: 0x000CAC64 File Offset: 0x000C8E64
		// (set) Token: 0x06002B2D RID: 11053 RVA: 0x000CAC98 File Offset: 0x000C8E98
		public unsafe BaseShaderInfoStorage m_Storage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_Storage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseShaderInfoStorage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_Storage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06002B2E RID: 11054 RVA: 0x000CACC0 File Offset: 0x000C8EC0
		// (set) Token: 0x06002B2F RID: 11055 RVA: 0x000CACF2 File Offset: 0x000C8EF2
		public BitmapAllocator32 m_TransformAllocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_TransformAllocator);
				return new BitmapAllocator32(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_TransformAllocator), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06002B30 RID: 11056 RVA: 0x000CAD28 File Offset: 0x000C8F28
		// (set) Token: 0x06002B31 RID: 11057 RVA: 0x000CAD5A File Offset: 0x000C8F5A
		public BitmapAllocator32 m_ClipRectAllocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_ClipRectAllocator);
				return new BitmapAllocator32(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_ClipRectAllocator), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06002B32 RID: 11058 RVA: 0x000CAD90 File Offset: 0x000C8F90
		// (set) Token: 0x06002B33 RID: 11059 RVA: 0x000CADC2 File Offset: 0x000C8FC2
		public BitmapAllocator32 m_OpacityAllocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_OpacityAllocator);
				return new BitmapAllocator32(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_OpacityAllocator), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06002B34 RID: 11060 RVA: 0x000CADF8 File Offset: 0x000C8FF8
		// (set) Token: 0x06002B35 RID: 11061 RVA: 0x000CAE2A File Offset: 0x000C902A
		public BitmapAllocator32 m_ColorAllocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_ColorAllocator);
				return new BitmapAllocator32(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_ColorAllocator), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06002B36 RID: 11062 RVA: 0x000CAE60 File Offset: 0x000C9060
		// (set) Token: 0x06002B37 RID: 11063 RVA: 0x000CAE92 File Offset: 0x000C9092
		public BitmapAllocator32 m_TextSettingsAllocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_TextSettingsAllocator);
				return new BitmapAllocator32(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_TextSettingsAllocator), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06002B38 RID: 11064 RVA: 0x000CAEC8 File Offset: 0x000C90C8
		// (set) Token: 0x06002B39 RID: 11065 RVA: 0x000CAEF0 File Offset: 0x000C90F0
		public unsafe bool m_StorageReallyCreated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_StorageReallyCreated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_StorageReallyCreated)) = value;
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06002B3A RID: 11066 RVA: 0x000CAF14 File Offset: 0x000C9114
		// (set) Token: 0x06002B3B RID: 11067 RVA: 0x000CAF3C File Offset: 0x000C913C
		public unsafe bool m_VertexTexturingEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_VertexTexturingEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_VertexTexturingEnabled)) = value;
			}
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06002B3C RID: 11068 RVA: 0x000CAF60 File Offset: 0x000C9160
		// (set) Token: 0x06002B3D RID: 11069 RVA: 0x000CAF92 File Offset: 0x000C9192
		public NativeArray<Transform3x4> m_Transforms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_Transforms);
				return new NativeArray<Transform3x4>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<Transform3x4>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_Transforms), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<Transform3x4>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06002B3E RID: 11070 RVA: 0x000CAFC8 File Offset: 0x000C91C8
		// (set) Token: 0x06002B3F RID: 11071 RVA: 0x000CAFFA File Offset: 0x000C91FA
		public NativeArray<Vector4> m_ClipRects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_ClipRects);
				return new NativeArray<Vector4>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<Vector4>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_m_ClipRects), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<Vector4>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06002B40 RID: 11072 RVA: 0x000CB030 File Offset: 0x000C9230
		// (set) Token: 0x06002B41 RID: 11073 RVA: 0x000CB04E File Offset: 0x000C924E
		public unsafe static Vector2Int identityTransformTexel
		{
			get
			{
				Vector2Int vector2Int;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformTexel, (void*)(&vector2Int));
				return vector2Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformTexel, (void*)(&value));
			}
		}

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06002B42 RID: 11074 RVA: 0x000CB060 File Offset: 0x000C9260
		// (set) Token: 0x06002B43 RID: 11075 RVA: 0x000CB07E File Offset: 0x000C927E
		public unsafe static Vector2Int infiniteClipRectTexel
		{
			get
			{
				Vector2Int vector2Int;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_infiniteClipRectTexel, (void*)(&vector2Int));
				return vector2Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_infiniteClipRectTexel, (void*)(&value));
			}
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06002B44 RID: 11076 RVA: 0x000CB090 File Offset: 0x000C9290
		// (set) Token: 0x06002B45 RID: 11077 RVA: 0x000CB0AE File Offset: 0x000C92AE
		public unsafe static Vector2Int fullOpacityTexel
		{
			get
			{
				Vector2Int vector2Int;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_fullOpacityTexel, (void*)(&vector2Int));
				return vector2Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_fullOpacityTexel, (void*)(&value));
			}
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06002B46 RID: 11078 RVA: 0x000CB0C0 File Offset: 0x000C92C0
		// (set) Token: 0x06002B47 RID: 11079 RVA: 0x000CB0DE File Offset: 0x000C92DE
		public unsafe static Vector2Int clearColorTexel
		{
			get
			{
				Vector2Int vector2Int;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_clearColorTexel, (void*)(&vector2Int));
				return vector2Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_clearColorTexel, (void*)(&value));
			}
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06002B48 RID: 11080 RVA: 0x000CB0F0 File Offset: 0x000C92F0
		// (set) Token: 0x06002B49 RID: 11081 RVA: 0x000CB10E File Offset: 0x000C930E
		public unsafe static Vector2Int defaultTextCoreSettingsTexel
		{
			get
			{
				Vector2Int vector2Int;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_defaultTextCoreSettingsTexel, (void*)(&vector2Int));
				return vector2Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_defaultTextCoreSettingsTexel, (void*)(&value));
			}
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06002B4A RID: 11082 RVA: 0x000CB120 File Offset: 0x000C9320
		// (set) Token: 0x06002B4B RID: 11083 RVA: 0x000CB13E File Offset: 0x000C933E
		public unsafe static Matrix4x4 identityTransformValue
		{
			get
			{
				Matrix4x4 matrix4x;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformValue, (void*)(&matrix4x));
				return matrix4x;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformValue, (void*)(&value));
			}
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06002B4C RID: 11084 RVA: 0x000CB150 File Offset: 0x000C9350
		// (set) Token: 0x06002B4D RID: 11085 RVA: 0x000CB16E File Offset: 0x000C936E
		public unsafe static Vector4 identityTransformRow0Value
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformRow0Value, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformRow0Value, (void*)(&value));
			}
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06002B4E RID: 11086 RVA: 0x000CB180 File Offset: 0x000C9380
		// (set) Token: 0x06002B4F RID: 11087 RVA: 0x000CB19E File Offset: 0x000C939E
		public unsafe static Vector4 identityTransformRow1Value
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformRow1Value, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformRow1Value, (void*)(&value));
			}
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06002B50 RID: 11088 RVA: 0x000CB1B0 File Offset: 0x000C93B0
		// (set) Token: 0x06002B51 RID: 11089 RVA: 0x000CB1CE File Offset: 0x000C93CE
		public unsafe static Vector4 identityTransformRow2Value
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformRow2Value, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransformRow2Value, (void*)(&value));
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06002B52 RID: 11090 RVA: 0x000CB1E0 File Offset: 0x000C93E0
		// (set) Token: 0x06002B53 RID: 11091 RVA: 0x000CB1FE File Offset: 0x000C93FE
		public unsafe static Vector4 infiniteClipRectValue
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_infiniteClipRectValue, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_infiniteClipRectValue, (void*)(&value));
			}
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06002B54 RID: 11092 RVA: 0x000CB210 File Offset: 0x000C9410
		// (set) Token: 0x06002B55 RID: 11093 RVA: 0x000CB22E File Offset: 0x000C942E
		public unsafe static Vector4 fullOpacityValue
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_fullOpacityValue, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_fullOpacityValue, (void*)(&value));
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06002B56 RID: 11094 RVA: 0x000CB240 File Offset: 0x000C9440
		// (set) Token: 0x06002B57 RID: 11095 RVA: 0x000CB25E File Offset: 0x000C945E
		public unsafe static Vector4 clearColorValue
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_clearColorValue, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_clearColorValue, (void*)(&value));
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06002B58 RID: 11096 RVA: 0x000CB270 File Offset: 0x000C9470
		// (set) Token: 0x06002B59 RID: 11097 RVA: 0x000CB28E File Offset: 0x000C948E
		public unsafe static TextCoreSettings defaultTextCoreSettingsValue
		{
			get
			{
				TextCoreSettings textCoreSettings;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_defaultTextCoreSettingsValue, (void*)(&textCoreSettings));
				return textCoreSettings;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_defaultTextCoreSettingsValue, (void*)(&value));
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x000CB2A0 File Offset: 0x000C94A0
		// (set) Token: 0x06002B5B RID: 11099 RVA: 0x000CB2BE File Offset: 0x000C94BE
		public unsafe static BMPAlloc identityTransform
		{
			get
			{
				BMPAlloc bmpalloc;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransform, (void*)(&bmpalloc));
				return bmpalloc;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_identityTransform, (void*)(&value));
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06002B5C RID: 11100 RVA: 0x000CB2D0 File Offset: 0x000C94D0
		// (set) Token: 0x06002B5D RID: 11101 RVA: 0x000CB2EE File Offset: 0x000C94EE
		public unsafe static BMPAlloc infiniteClipRect
		{
			get
			{
				BMPAlloc bmpalloc;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_infiniteClipRect, (void*)(&bmpalloc));
				return bmpalloc;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_infiniteClipRect, (void*)(&value));
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06002B5E RID: 11102 RVA: 0x000CB300 File Offset: 0x000C9500
		// (set) Token: 0x06002B5F RID: 11103 RVA: 0x000CB31E File Offset: 0x000C951E
		public unsafe static BMPAlloc fullOpacity
		{
			get
			{
				BMPAlloc bmpalloc;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_fullOpacity, (void*)(&bmpalloc));
				return bmpalloc;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_fullOpacity, (void*)(&value));
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06002B60 RID: 11104 RVA: 0x000CB330 File Offset: 0x000C9530
		// (set) Token: 0x06002B61 RID: 11105 RVA: 0x000CB34E File Offset: 0x000C954E
		public unsafe static BMPAlloc clearColor
		{
			get
			{
				BMPAlloc bmpalloc;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_clearColor, (void*)(&bmpalloc));
				return bmpalloc;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_clearColor, (void*)(&value));
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06002B62 RID: 11106 RVA: 0x000CB360 File Offset: 0x000C9560
		// (set) Token: 0x06002B63 RID: 11107 RVA: 0x000CB37E File Offset: 0x000C957E
		public unsafe static BMPAlloc defaultTextCoreSettings
		{
			get
			{
				BMPAlloc bmpalloc;
				IL2CPP.il2cpp_field_static_get_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_defaultTextCoreSettings, (void*)(&bmpalloc));
				return bmpalloc;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRVEShaderInfoAllocator.NativeFieldInfoPtr_defaultTextCoreSettings, (void*)(&value));
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06002B64 RID: 11108 RVA: 0x000CB390 File Offset: 0x000C9590
		public bool internalAtlasCreated
		{
			get
			{
				return this.m_StorageReallyCreated;
			}
		}

		// Token: 0x04001E11 RID: 7697
		private static readonly IntPtr NativeFieldInfoPtr_m_Storage;

		// Token: 0x04001E12 RID: 7698
		private static readonly IntPtr NativeFieldInfoPtr_m_TransformAllocator;

		// Token: 0x04001E13 RID: 7699
		private static readonly IntPtr NativeFieldInfoPtr_m_ClipRectAllocator;

		// Token: 0x04001E14 RID: 7700
		private static readonly IntPtr NativeFieldInfoPtr_m_OpacityAllocator;

		// Token: 0x04001E15 RID: 7701
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorAllocator;

		// Token: 0x04001E16 RID: 7702
		private static readonly IntPtr NativeFieldInfoPtr_m_TextSettingsAllocator;

		// Token: 0x04001E17 RID: 7703
		private static readonly IntPtr NativeFieldInfoPtr_m_StorageReallyCreated;

		// Token: 0x04001E18 RID: 7704
		private static readonly IntPtr NativeFieldInfoPtr_m_VertexTexturingEnabled;

		// Token: 0x04001E19 RID: 7705
		private static readonly IntPtr NativeFieldInfoPtr_m_Transforms;

		// Token: 0x04001E1A RID: 7706
		private static readonly IntPtr NativeFieldInfoPtr_m_ClipRects;

		// Token: 0x04001E1B RID: 7707
		private static readonly IntPtr NativeFieldInfoPtr_identityTransformTexel;

		// Token: 0x04001E1C RID: 7708
		private static readonly IntPtr NativeFieldInfoPtr_infiniteClipRectTexel;

		// Token: 0x04001E1D RID: 7709
		private static readonly IntPtr NativeFieldInfoPtr_fullOpacityTexel;

		// Token: 0x04001E1E RID: 7710
		private static readonly IntPtr NativeFieldInfoPtr_clearColorTexel;

		// Token: 0x04001E1F RID: 7711
		private static readonly IntPtr NativeFieldInfoPtr_defaultTextCoreSettingsTexel;

		// Token: 0x04001E20 RID: 7712
		private static readonly IntPtr NativeFieldInfoPtr_identityTransformValue;

		// Token: 0x04001E21 RID: 7713
		private static readonly IntPtr NativeFieldInfoPtr_identityTransformRow0Value;

		// Token: 0x04001E22 RID: 7714
		private static readonly IntPtr NativeFieldInfoPtr_identityTransformRow1Value;

		// Token: 0x04001E23 RID: 7715
		private static readonly IntPtr NativeFieldInfoPtr_identityTransformRow2Value;

		// Token: 0x04001E24 RID: 7716
		private static readonly IntPtr NativeFieldInfoPtr_infiniteClipRectValue;

		// Token: 0x04001E25 RID: 7717
		private static readonly IntPtr NativeFieldInfoPtr_fullOpacityValue;

		// Token: 0x04001E26 RID: 7718
		private static readonly IntPtr NativeFieldInfoPtr_clearColorValue;

		// Token: 0x04001E27 RID: 7719
		private static readonly IntPtr NativeFieldInfoPtr_defaultTextCoreSettingsValue;

		// Token: 0x04001E28 RID: 7720
		private static readonly IntPtr NativeFieldInfoPtr_identityTransform;

		// Token: 0x04001E29 RID: 7721
		private static readonly IntPtr NativeFieldInfoPtr_infiniteClipRect;

		// Token: 0x04001E2A RID: 7722
		private static readonly IntPtr NativeFieldInfoPtr_fullOpacity;

		// Token: 0x04001E2B RID: 7723
		private static readonly IntPtr NativeFieldInfoPtr_clearColor;

		// Token: 0x04001E2C RID: 7724
		private static readonly IntPtr NativeFieldInfoPtr_defaultTextCoreSettings;

		// Token: 0x04001E2D RID: 7725
		private static readonly IntPtr NativeMethodInfoPtr_get_pageWidth_Private_Static_get_Int32_0;

		// Token: 0x04001E2E RID: 7726
		private static readonly IntPtr NativeMethodInfoPtr_get_pageHeight_Private_Static_get_Int32_0;

		// Token: 0x04001E2F RID: 7727
		private static readonly IntPtr NativeMethodInfoPtr_AllocToTexelCoord_Private_Static_Vector2Int_byref_BitmapAllocator32_BMPAlloc_0;

		// Token: 0x04001E30 RID: 7728
		private static readonly IntPtr NativeMethodInfoPtr_AllocToConstantBufferIndex_Private_Static_Int32_BMPAlloc_0;

		// Token: 0x04001E31 RID: 7729
		private static readonly IntPtr NativeMethodInfoPtr_AtlasRectMatchesPage_Private_Static_Boolean_byref_BitmapAllocator32_BMPAlloc_RectInt_0;

		// Token: 0x04001E32 RID: 7730
		private static readonly IntPtr NativeMethodInfoPtr_get_transformConstants_Public_get_NativeSlice_1_Transform3x4_0;

		// Token: 0x04001E33 RID: 7731
		private static readonly IntPtr NativeMethodInfoPtr_get_clipRectConstants_Public_get_NativeSlice_1_Vector4_0;

		// Token: 0x04001E34 RID: 7732
		private static readonly IntPtr NativeMethodInfoPtr_get_atlas_Public_get_Texture_0;

		// Token: 0x04001E35 RID: 7733
		private static readonly IntPtr NativeMethodInfoPtr_Construct_Public_Void_0;

		// Token: 0x04001E36 RID: 7734
		private static readonly IntPtr NativeMethodInfoPtr_ReallyCreateStorage_Private_Void_0;

		// Token: 0x04001E37 RID: 7735
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_0;

		// Token: 0x04001E38 RID: 7736
		private static readonly IntPtr NativeMethodInfoPtr_IssuePendingStorageChanges_Public_Void_0;

		// Token: 0x04001E39 RID: 7737
		private static readonly IntPtr NativeMethodInfoPtr_AllocTransform_Public_BMPAlloc_0;

		// Token: 0x04001E3A RID: 7738
		private static readonly IntPtr NativeMethodInfoPtr_AllocClipRect_Public_BMPAlloc_0;

		// Token: 0x04001E3B RID: 7739
		private static readonly IntPtr NativeMethodInfoPtr_AllocOpacity_Public_BMPAlloc_0;

		// Token: 0x04001E3C RID: 7740
		private static readonly IntPtr NativeMethodInfoPtr_AllocColor_Public_BMPAlloc_0;

		// Token: 0x04001E3D RID: 7741
		private static readonly IntPtr NativeMethodInfoPtr_AllocTextCoreSettings_Public_BMPAlloc_TextCoreSettings_0;

		// Token: 0x04001E3E RID: 7742
		private static readonly IntPtr NativeMethodInfoPtr_SetTransformValue_Public_Void_BMPAlloc_Matrix4x4_0;

		// Token: 0x04001E3F RID: 7743
		private static readonly IntPtr NativeMethodInfoPtr_SetClipRectValue_Public_Void_BMPAlloc_Vector4_0;

		// Token: 0x04001E40 RID: 7744
		private static readonly IntPtr NativeMethodInfoPtr_SetOpacityValue_Public_Void_BMPAlloc_Single_0;

		// Token: 0x04001E41 RID: 7745
		private static readonly IntPtr NativeMethodInfoPtr_SetColorValue_Public_Void_BMPAlloc_Color_Boolean_0;

		// Token: 0x04001E42 RID: 7746
		private static readonly IntPtr NativeMethodInfoPtr_SetTextCoreSettingValue_Public_Void_BMPAlloc_TextCoreSettings_Boolean_0;

		// Token: 0x04001E43 RID: 7747
		private static readonly IntPtr NativeMethodInfoPtr_FreeTransform_Public_Void_BMPAlloc_0;

		// Token: 0x04001E44 RID: 7748
		private static readonly IntPtr NativeMethodInfoPtr_FreeClipRect_Public_Void_BMPAlloc_0;

		// Token: 0x04001E45 RID: 7749
		private static readonly IntPtr NativeMethodInfoPtr_FreeOpacity_Public_Void_BMPAlloc_0;

		// Token: 0x04001E46 RID: 7750
		private static readonly IntPtr NativeMethodInfoPtr_FreeColor_Public_Void_BMPAlloc_0;

		// Token: 0x04001E47 RID: 7751
		private static readonly IntPtr NativeMethodInfoPtr_FreeTextCoreSettings_Public_Void_BMPAlloc_0;

		// Token: 0x04001E48 RID: 7752
		private static readonly IntPtr NativeMethodInfoPtr_TransformAllocToVertexData_Public_Color32_BMPAlloc_0;

		// Token: 0x04001E49 RID: 7753
		private static readonly IntPtr NativeMethodInfoPtr_ClipRectAllocToVertexData_Public_Color32_BMPAlloc_0;

		// Token: 0x04001E4A RID: 7754
		private static readonly IntPtr NativeMethodInfoPtr_OpacityAllocToVertexData_Public_Color32_BMPAlloc_0;

		// Token: 0x04001E4B RID: 7755
		private static readonly IntPtr NativeMethodInfoPtr_ColorAllocToVertexData_Public_Color32_BMPAlloc_0;

		// Token: 0x04001E4C RID: 7756
		private static readonly IntPtr NativeMethodInfoPtr_TextCoreSettingsToVertexData_Public_Color32_BMPAlloc_0;
	}
}
