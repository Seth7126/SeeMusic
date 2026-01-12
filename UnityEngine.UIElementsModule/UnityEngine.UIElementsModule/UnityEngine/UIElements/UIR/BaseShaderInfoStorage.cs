using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Profiling;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000314 RID: 788
	public class BaseShaderInfoStorage : Object
	{
		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x060029CD RID: 10701 RVA: 0x000C407C File Offset: 0x000C227C
		public unsafe virtual Texture2D texture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseShaderInfoStorage.NativeMethodInfoPtr_get_texture_Public_Abstract_Virtual_New_get_Texture2D_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x000C40E0 File Offset: 0x000C22E0
		[CallerCount(0)]
		public unsafe virtual bool AllocateRect(int width, int height, out RectInt uvs)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseShaderInfoStorage.NativeMethodInfoPtr_AllocateRect_Public_Abstract_Virtual_New_Boolean_Int32_Int32_byref_RectInt_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x000C4174 File Offset: 0x000C2374
		[CallerCount(0)]
		public unsafe virtual void SetTexel(int x, int y, Color color)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseShaderInfoStorage.NativeMethodInfoPtr_SetTexel_Public_Abstract_Virtual_New_Void_Int32_Int32_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x000C41FC File Offset: 0x000C23FC
		[CallerCount(0)]
		public unsafe virtual void UpdateTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseShaderInfoStorage.NativeMethodInfoPtr_UpdateTexture_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x060029D1 RID: 10705 RVA: 0x000C424C File Offset: 0x000C244C
		// (set) Token: 0x060029D2 RID: 10706 RVA: 0x000C429C File Offset: 0x000C249C
		public unsafe bool disposed
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseShaderInfoStorage.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseShaderInfoStorage.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x000C42F0 File Offset: 0x000C24F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666934, RefRangeEnd = 666935, XrefRangeStart = 666917, XrefRangeEnd = 666934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseShaderInfoStorage.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x000C4334 File Offset: 0x000C2534
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666935, RefRangeEnd = 666936, XrefRangeStart = 666935, XrefRangeEnd = 666935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseShaderInfoStorage.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060029D5 RID: 10709 RVA: 0x000C4394 File Offset: 0x000C2594
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseShaderInfoStorage()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseShaderInfoStorage.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029D6 RID: 10710 RVA: 0x000C43E0 File Offset: 0x000C25E0
		// Note: this type is marked as 'beforefieldinit'.
		static BaseShaderInfoStorage()
		{
			Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "BaseShaderInfoStorage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr);
			BaseShaderInfoStorage.NativeFieldInfoPtr_s_TextureCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, "s_TextureCounter");
			BaseShaderInfoStorage.NativeFieldInfoPtr_s_MarkerCopyTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, "s_MarkerCopyTexture");
			BaseShaderInfoStorage.NativeFieldInfoPtr_s_MarkerGetTextureData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, "s_MarkerGetTextureData");
			BaseShaderInfoStorage.NativeFieldInfoPtr_s_MarkerUpdateTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, "s_MarkerUpdateTexture");
			BaseShaderInfoStorage.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, "<disposed>k__BackingField");
			BaseShaderInfoStorage.NativeMethodInfoPtr_get_texture_Public_Abstract_Virtual_New_get_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, 100668072);
			BaseShaderInfoStorage.NativeMethodInfoPtr_AllocateRect_Public_Abstract_Virtual_New_Boolean_Int32_Int32_byref_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, 100668073);
			BaseShaderInfoStorage.NativeMethodInfoPtr_SetTexel_Public_Abstract_Virtual_New_Void_Int32_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, 100668074);
			BaseShaderInfoStorage.NativeMethodInfoPtr_UpdateTexture_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, 100668075);
			BaseShaderInfoStorage.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, 100668076);
			BaseShaderInfoStorage.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, 100668077);
			BaseShaderInfoStorage.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, 100668078);
			BaseShaderInfoStorage.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, 100668079);
			BaseShaderInfoStorage.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseShaderInfoStorage>.NativeClassPtr, 100668080);
		}

		// Token: 0x060029D7 RID: 10711 RVA: 0x000022B4 File Offset: 0x000004B4
		public BaseShaderInfoStorage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x060029D8 RID: 10712 RVA: 0x000C4528 File Offset: 0x000C2728
		// (set) Token: 0x060029D9 RID: 10713 RVA: 0x000C4546 File Offset: 0x000C2746
		public unsafe static int s_TextureCounter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BaseShaderInfoStorage.NativeFieldInfoPtr_s_TextureCounter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseShaderInfoStorage.NativeFieldInfoPtr_s_TextureCounter, (void*)(&value));
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x060029DA RID: 10714 RVA: 0x000C4558 File Offset: 0x000C2758
		// (set) Token: 0x060029DB RID: 10715 RVA: 0x000C4576 File Offset: 0x000C2776
		public unsafe static ProfilerMarker s_MarkerCopyTexture
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(BaseShaderInfoStorage.NativeFieldInfoPtr_s_MarkerCopyTexture, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseShaderInfoStorage.NativeFieldInfoPtr_s_MarkerCopyTexture, (void*)(&value));
			}
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x060029DC RID: 10716 RVA: 0x000C4588 File Offset: 0x000C2788
		// (set) Token: 0x060029DD RID: 10717 RVA: 0x000C45A6 File Offset: 0x000C27A6
		public unsafe static ProfilerMarker s_MarkerGetTextureData
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(BaseShaderInfoStorage.NativeFieldInfoPtr_s_MarkerGetTextureData, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseShaderInfoStorage.NativeFieldInfoPtr_s_MarkerGetTextureData, (void*)(&value));
			}
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x060029DE RID: 10718 RVA: 0x000C45B8 File Offset: 0x000C27B8
		// (set) Token: 0x060029DF RID: 10719 RVA: 0x000C45D6 File Offset: 0x000C27D6
		public unsafe static ProfilerMarker s_MarkerUpdateTexture
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(BaseShaderInfoStorage.NativeFieldInfoPtr_s_MarkerUpdateTexture, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseShaderInfoStorage.NativeFieldInfoPtr_s_MarkerUpdateTexture, (void*)(&value));
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x060029E0 RID: 10720 RVA: 0x000C45E8 File Offset: 0x000C27E8
		// (set) Token: 0x060029E1 RID: 10721 RVA: 0x000C4610 File Offset: 0x000C2810
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseShaderInfoStorage.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseShaderInfoStorage.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04001D34 RID: 7476
		private static readonly IntPtr NativeFieldInfoPtr_s_TextureCounter;

		// Token: 0x04001D35 RID: 7477
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerCopyTexture;

		// Token: 0x04001D36 RID: 7478
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerGetTextureData;

		// Token: 0x04001D37 RID: 7479
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerUpdateTexture;

		// Token: 0x04001D38 RID: 7480
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001D39 RID: 7481
		private static readonly IntPtr NativeMethodInfoPtr_get_texture_Public_Abstract_Virtual_New_get_Texture2D_0;

		// Token: 0x04001D3A RID: 7482
		private static readonly IntPtr NativeMethodInfoPtr_AllocateRect_Public_Abstract_Virtual_New_Boolean_Int32_Int32_byref_RectInt_0;

		// Token: 0x04001D3B RID: 7483
		private static readonly IntPtr NativeMethodInfoPtr_SetTexel_Public_Abstract_Virtual_New_Void_Int32_Int32_Color_0;

		// Token: 0x04001D3C RID: 7484
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTexture_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04001D3D RID: 7485
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

		// Token: 0x04001D3E RID: 7486
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x04001D3F RID: 7487
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001D40 RID: 7488
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001D41 RID: 7489
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
