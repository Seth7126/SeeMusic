using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000315 RID: 789
	public class ShaderInfoStorage<T> : BaseShaderInfoStorage where T : new()
	{
		// Token: 0x060029E2 RID: 10722 RVA: 0x000C4634 File Offset: 0x000C2834
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666961, RefRangeEnd = 666962, XrefRangeStart = 666936, XrefRangeEnd = 666961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShaderInfoStorage(TextureFormat format, Func<Color, T> convert, int initialSize = 64, int maxSize = 4096)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(convert);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderInfoStorage<T>.NativeMethodInfoPtr__ctor_Public_Void_TextureFormat_Func_2_Color_T_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x000C46D0 File Offset: 0x000C28D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666962, XrefRangeEnd = 666971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShaderInfoStorage<T>.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x060029E4 RID: 10724 RVA: 0x000C4730 File Offset: 0x000C2930
		public unsafe override Texture2D texture
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShaderInfoStorage<T>.NativeMethodInfoPtr_get_texture_Public_Virtual_get_Texture2D_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x000C4794 File Offset: 0x000C2994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666971, XrefRangeEnd = 666980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool AllocateRect(int width, int height, out RectInt uvs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &uvs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShaderInfoStorage<T>.NativeMethodInfoPtr_AllocateRect_Public_Virtual_Boolean_Int32_Int32_byref_RectInt_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x000C4828 File Offset: 0x000C2A28
		[CallerCount(0)]
		public unsafe override void SetTexel(int x, int y, Color color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShaderInfoStorage<T>.NativeMethodInfoPtr_SetTexel_Public_Virtual_Void_Int32_Int32_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x000C48B0 File Offset: 0x000C2AB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666980, XrefRangeEnd = 666985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShaderInfoStorage<T>.NativeMethodInfoPtr_UpdateTexture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x000C4900 File Offset: 0x000C2B00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666985, XrefRangeEnd = 667010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateOrExpandTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderInfoStorage<T>.NativeMethodInfoPtr_CreateOrExpandTexture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x000C4944 File Offset: 0x000C2B44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667010, XrefRangeEnd = 667015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CpuBlit(NativeArray<T> src, int srcWidth, int srcHeight, NativeArray<T> dst, int dstWidth, int dstHeight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(src));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcWidth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcHeight;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(dst));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstWidth;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderInfoStorage<T>.NativeMethodInfoPtr_CpuBlit_Private_Static_Void_NativeArray_1_T_Int32_Int32_NativeArray_1_T_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x000C49FC File Offset: 0x000C2BFC
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderInfoStorage()
		{
			Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "ShaderInfoStorage`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr);
			ShaderInfoStorage<T>.NativeFieldInfoPtr_m_InitialSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, "m_InitialSize");
			ShaderInfoStorage<T>.NativeFieldInfoPtr_m_MaxSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, "m_MaxSize");
			ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, "m_Format");
			ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Convert = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, "m_Convert");
			ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Allocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, "m_Allocator");
			ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, "m_Texture");
			ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Texels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, "m_Texels");
			ShaderInfoStorage<T>.NativeMethodInfoPtr__ctor_Public_Void_TextureFormat_Func_2_Color_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, 100668082);
			ShaderInfoStorage<T>.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, 100668083);
			ShaderInfoStorage<T>.NativeMethodInfoPtr_get_texture_Public_Virtual_get_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, 100668084);
			ShaderInfoStorage<T>.NativeMethodInfoPtr_AllocateRect_Public_Virtual_Boolean_Int32_Int32_byref_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, 100668085);
			ShaderInfoStorage<T>.NativeMethodInfoPtr_SetTexel_Public_Virtual_Void_Int32_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, 100668086);
			ShaderInfoStorage<T>.NativeMethodInfoPtr_UpdateTexture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, 100668087);
			ShaderInfoStorage<T>.NativeMethodInfoPtr_CreateOrExpandTexture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, 100668088);
			ShaderInfoStorage<T>.NativeMethodInfoPtr_CpuBlit_Private_Static_Void_NativeArray_1_T_Int32_Int32_NativeArray_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderInfoStorage<T>>.NativeClassPtr, 100668089);
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x000C4B93 File Offset: 0x000C2D93
		public ShaderInfoStorage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x060029EC RID: 10732 RVA: 0x000C4B9C File Offset: 0x000C2D9C
		// (set) Token: 0x060029ED RID: 10733 RVA: 0x000C4BC4 File Offset: 0x000C2DC4
		public unsafe int m_InitialSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_InitialSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_InitialSize)) = value;
			}
		}

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x060029EE RID: 10734 RVA: 0x000C4BE8 File Offset: 0x000C2DE8
		// (set) Token: 0x060029EF RID: 10735 RVA: 0x000C4C10 File Offset: 0x000C2E10
		public unsafe int m_MaxSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_MaxSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_MaxSize)) = value;
			}
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x060029F0 RID: 10736 RVA: 0x000C4C34 File Offset: 0x000C2E34
		// (set) Token: 0x060029F1 RID: 10737 RVA: 0x000C4C5C File Offset: 0x000C2E5C
		public unsafe TextureFormat m_Format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Format)) = value;
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x060029F2 RID: 10738 RVA: 0x000C4C80 File Offset: 0x000C2E80
		// (set) Token: 0x060029F3 RID: 10739 RVA: 0x000C4CB4 File Offset: 0x000C2EB4
		public unsafe Func<Color, T> m_Convert
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Convert);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Color, T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Convert), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x060029F4 RID: 10740 RVA: 0x000C4CDC File Offset: 0x000C2EDC
		// (set) Token: 0x060029F5 RID: 10741 RVA: 0x000C4D10 File Offset: 0x000C2F10
		public unsafe UIRAtlasAllocator m_Allocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Allocator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIRAtlasAllocator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Allocator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x060029F6 RID: 10742 RVA: 0x000C4D38 File Offset: 0x000C2F38
		// (set) Token: 0x060029F7 RID: 10743 RVA: 0x000C4D6C File Offset: 0x000C2F6C
		public unsafe Texture2D m_Texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x060029F8 RID: 10744 RVA: 0x000C4D94 File Offset: 0x000C2F94
		// (set) Token: 0x060029F9 RID: 10745 RVA: 0x000C4DC6 File Offset: 0x000C2FC6
		public NativeArray<T> m_Texels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Texels);
				return new NativeArray<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<T>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShaderInfoStorage<T>.NativeFieldInfoPtr_m_Texels), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<T>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04001D42 RID: 7490
		private static readonly IntPtr NativeFieldInfoPtr_m_InitialSize;

		// Token: 0x04001D43 RID: 7491
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxSize;

		// Token: 0x04001D44 RID: 7492
		private static readonly IntPtr NativeFieldInfoPtr_m_Format;

		// Token: 0x04001D45 RID: 7493
		private static readonly IntPtr NativeFieldInfoPtr_m_Convert;

		// Token: 0x04001D46 RID: 7494
		private static readonly IntPtr NativeFieldInfoPtr_m_Allocator;

		// Token: 0x04001D47 RID: 7495
		private static readonly IntPtr NativeFieldInfoPtr_m_Texture;

		// Token: 0x04001D48 RID: 7496
		private static readonly IntPtr NativeFieldInfoPtr_m_Texels;

		// Token: 0x04001D49 RID: 7497
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureFormat_Func_2_Color_T_Int32_Int32_0;

		// Token: 0x04001D4A RID: 7498
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04001D4B RID: 7499
		private static readonly IntPtr NativeMethodInfoPtr_get_texture_Public_Virtual_get_Texture2D_0;

		// Token: 0x04001D4C RID: 7500
		private static readonly IntPtr NativeMethodInfoPtr_AllocateRect_Public_Virtual_Boolean_Int32_Int32_byref_RectInt_0;

		// Token: 0x04001D4D RID: 7501
		private static readonly IntPtr NativeMethodInfoPtr_SetTexel_Public_Virtual_Void_Int32_Int32_Color_0;

		// Token: 0x04001D4E RID: 7502
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTexture_Public_Virtual_Void_0;

		// Token: 0x04001D4F RID: 7503
		private static readonly IntPtr NativeMethodInfoPtr_CreateOrExpandTexture_Private_Void_0;

		// Token: 0x04001D50 RID: 7504
		private static readonly IntPtr NativeMethodInfoPtr_CpuBlit_Private_Static_Void_NativeArray_1_T_Int32_Int32_NativeArray_1_T_Int32_Int32_0;
	}
}
