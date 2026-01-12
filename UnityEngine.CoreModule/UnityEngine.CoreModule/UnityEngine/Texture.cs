using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x02000440 RID: 1088
	public class Texture : Object
	{
		// Token: 0x06001465 RID: 5221 RVA: 0x00037EF4 File Offset: 0x000360F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769134, XrefRangeEnd = 769138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Texture>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x00037F40 File Offset: 0x00036140
		public unsafe int mipmapCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 769140, RefRangeEnd = 769141, XrefRangeStart = 769138, XrefRangeEnd = 769140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_get_mipmapCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06001467 RID: 5223 RVA: 0x00037F90 File Offset: 0x00036190
		public unsafe virtual UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769141, XrefRangeEnd = 769145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture.NativeMethodInfoPtr_get_graphicsFormat_Public_Virtual_New_get_GraphicsFormat_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x00037FEC File Offset: 0x000361EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769145, XrefRangeEnd = 769147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDataWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_GetDataWidth_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0003803C File Offset: 0x0003623C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769147, XrefRangeEnd = 769149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDataHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_GetDataHeight_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x0003808C File Offset: 0x0003628C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769149, XrefRangeEnd = 769151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.Rendering.TextureDimension GetDimension()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_GetDimension_Private_TextureDimension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x000380DC File Offset: 0x000362DC
		// (set) Token: 0x0600146C RID: 5228 RVA: 0x00038138 File Offset: 0x00036338
		public unsafe virtual int width
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture.NativeMethodInfoPtr_get_width_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769151, XrefRangeEnd = 769157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture.NativeMethodInfoPtr_set_width_Public_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600146D RID: 5229 RVA: 0x00038198 File Offset: 0x00036398
		// (set) Token: 0x0600146E RID: 5230 RVA: 0x000381F4 File Offset: 0x000363F4
		public unsafe virtual int height
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture.NativeMethodInfoPtr_get_height_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769157, XrefRangeEnd = 769163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture.NativeMethodInfoPtr_set_height_Public_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x0600146F RID: 5231 RVA: 0x00038254 File Offset: 0x00036454
		// (set) Token: 0x06001470 RID: 5232 RVA: 0x000382B0 File Offset: 0x000364B0
		public unsafe virtual UnityEngine.Rendering.TextureDimension dimension
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture.NativeMethodInfoPtr_get_dimension_Public_Virtual_New_get_TextureDimension_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769163, XrefRangeEnd = 769169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture.NativeMethodInfoPtr_set_dimension_Public_Virtual_New_set_Void_TextureDimension_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x00038310 File Offset: 0x00036510
		public unsafe virtual bool isReadable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769169, XrefRangeEnd = 769171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Texture.NativeMethodInfoPtr_get_isReadable_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06001472 RID: 5234 RVA: 0x0003836C File Offset: 0x0003656C
		// (set) Token: 0x06001473 RID: 5235 RVA: 0x000383BC File Offset: 0x000365BC
		public unsafe TextureWrapMode wrapMode
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 769173, RefRangeEnd = 769178, XrefRangeStart = 769171, XrefRangeEnd = 769173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_get_wrapMode_Public_get_TextureWrapMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(98)]
			[CachedScanResults(RefRangeStart = 769180, RefRangeEnd = 769278, XrefRangeStart = 769178, XrefRangeEnd = 769180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_set_wrapMode_Public_set_Void_TextureWrapMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x000390B4 File Offset: 0x000372B4
		// (set) Token: 0x06001474 RID: 5236 RVA: 0x00038410 File Offset: 0x00036610
		public unsafe TextureWrapMode wrapModeU
		{
			get
			{
				return Texture.get_wrapModeUDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 769280, RefRangeEnd = 769282, XrefRangeStart = 769278, XrefRangeEnd = 769280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_set_wrapModeU_Public_set_Void_TextureWrapMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x000390C6 File Offset: 0x000372C6
		// (set) Token: 0x06001475 RID: 5237 RVA: 0x00038464 File Offset: 0x00036664
		public unsafe TextureWrapMode wrapModeV
		{
			get
			{
				return Texture.get_wrapModeVDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 769284, RefRangeEnd = 769286, XrefRangeStart = 769282, XrefRangeEnd = 769284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_set_wrapModeV_Public_set_Void_TextureWrapMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06001495 RID: 5269 RVA: 0x000390D8 File Offset: 0x000372D8
		// (set) Token: 0x06001476 RID: 5238 RVA: 0x000384B8 File Offset: 0x000366B8
		public unsafe TextureWrapMode wrapModeW
		{
			get
			{
				return Texture.get_wrapModeWDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 769288, RefRangeEnd = 769290, XrefRangeStart = 769286, XrefRangeEnd = 769288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_set_wrapModeW_Public_set_Void_TextureWrapMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06001477 RID: 5239 RVA: 0x0003850C File Offset: 0x0003670C
		// (set) Token: 0x06001478 RID: 5240 RVA: 0x0003855C File Offset: 0x0003675C
		public unsafe FilterMode filterMode
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 769292, RefRangeEnd = 769296, XrefRangeStart = 769290, XrefRangeEnd = 769292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_get_filterMode_Public_get_FilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(121)]
			[CachedScanResults(RefRangeStart = 769298, RefRangeEnd = 769419, XrefRangeStart = 769296, XrefRangeEnd = 769298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_set_filterMode_Public_set_Void_FilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06001479 RID: 5241 RVA: 0x000385B0 File Offset: 0x000367B0
		// (set) Token: 0x0600147A RID: 5242 RVA: 0x00038600 File Offset: 0x00036800
		public unsafe int anisoLevel
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 769421, RefRangeEnd = 769423, XrefRangeStart = 769419, XrefRangeEnd = 769421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_get_anisoLevel_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 769425, RefRangeEnd = 769431, XrefRangeStart = 769423, XrefRangeEnd = 769425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_set_anisoLevel_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06001496 RID: 5270 RVA: 0x000390EA File Offset: 0x000372EA
		// (set) Token: 0x0600147B RID: 5243 RVA: 0x00038654 File Offset: 0x00036854
		public unsafe float mipMapBias
		{
			get
			{
				return Texture.get_mipMapBiasDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 769433, RefRangeEnd = 769437, XrefRangeStart = 769431, XrefRangeEnd = 769433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_set_mipMapBias_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600147C RID: 5244 RVA: 0x000386A8 File Offset: 0x000368A8
		public unsafe Vector2 texelSize
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 769439, RefRangeEnd = 769441, XrefRangeStart = 769437, XrefRangeEnd = 769439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_get_texelSize_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x000386F8 File Offset: 0x000368F8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 769443, RefRangeEnd = 769456, XrefRangeStart = 769441, XrefRangeEnd = 769443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr GetNativeTexturePtr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_GetNativeTexturePtr_Public_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600147E RID: 5246 RVA: 0x00038748 File Offset: 0x00036948
		public unsafe uint updateCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 769458, RefRangeEnd = 769459, XrefRangeStart = 769456, XrefRangeEnd = 769458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_get_updateCount_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x00038798 File Offset: 0x00036998
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 769461, RefRangeEnd = 769463, XrefRangeStart = 769459, XrefRangeEnd = 769461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IncrementUpdateCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_IncrementUpdateCount_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x000387DC File Offset: 0x000369DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769463, XrefRangeEnd = 769465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Internal_GetActiveTextureColorSpace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_Internal_GetActiveTextureColorSpace_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06001481 RID: 5249 RVA: 0x0003882C File Offset: 0x00036A2C
		public unsafe ColorSpace activeTextureColorSpace
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 769467, RefRangeEnd = 769468, XrefRangeStart = 769465, XrefRangeEnd = 769467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_get_activeTextureColorSpace_Internal_get_ColorSpace_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x0003887C File Offset: 0x00036A7C
		[CallerCount(0)]
		public unsafe TextureColorSpace GetTextureColorSpace(bool linear)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref linear;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_GetTextureColorSpace_Internal_TextureColorSpace_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x000388E0 File Offset: 0x00036AE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769468, XrefRangeEnd = 769472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureColorSpace GetTextureColorSpace(UnityEngine.Experimental.Rendering.GraphicsFormat format)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_GetTextureColorSpace_Internal_TextureColorSpace_GraphicsFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x00038944 File Offset: 0x00036B44
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 769492, RefRangeEnd = 769503, XrefRangeStart = 769472, XrefRangeEnd = 769492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateFormat(TextureFormat format)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_TextureFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x000389A8 File Offset: 0x00036BA8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 769515, RefRangeEnd = 769529, XrefRangeStart = 769503, XrefRangeEnd = 769515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.FormatUsage usage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref usage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_GraphicsFormat_FormatUsage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x00038A20 File Offset: 0x00036C20
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 769537, RefRangeEnd = 769546, XrefRangeStart = 769529, XrefRangeEnd = 769537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityException CreateNonReadableException(Texture t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_CreateNonReadableException_Internal_UnityException_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityException>(intPtr3) : null;
			}
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x00038A90 File Offset: 0x00036C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769546, XrefRangeEnd = 769552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityException CreateNativeArrayLengthOverflowException()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_CreateNativeArrayLengthOverflowException_Internal_UnityException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityException>(intPtr3) : null;
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x00038AE8 File Offset: 0x00036CE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769552, XrefRangeEnd = 769554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_texelSize_Injected(out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture.NativeMethodInfoPtr_get_texelSize_Injected_Private_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x00038B40 File Offset: 0x00036D40
		// Note: this type is marked as 'beforefieldinit'.
		static Texture()
		{
			Il2CppClassPointerStore<Texture>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Texture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Texture>.NativeClassPtr);
			Texture.NativeFieldInfoPtr_GenerateAllMips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture>.NativeClassPtr, "GenerateAllMips");
			Texture.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664468);
			Texture.NativeMethodInfoPtr_get_mipmapCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664469);
			Texture.NativeMethodInfoPtr_get_graphicsFormat_Public_Virtual_New_get_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664470);
			Texture.NativeMethodInfoPtr_GetDataWidth_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664471);
			Texture.NativeMethodInfoPtr_GetDataHeight_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664472);
			Texture.NativeMethodInfoPtr_GetDimension_Private_TextureDimension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664473);
			Texture.NativeMethodInfoPtr_get_width_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664474);
			Texture.NativeMethodInfoPtr_set_width_Public_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664475);
			Texture.NativeMethodInfoPtr_get_height_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664476);
			Texture.NativeMethodInfoPtr_set_height_Public_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664477);
			Texture.NativeMethodInfoPtr_get_dimension_Public_Virtual_New_get_TextureDimension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664478);
			Texture.NativeMethodInfoPtr_set_dimension_Public_Virtual_New_set_Void_TextureDimension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664479);
			Texture.NativeMethodInfoPtr_get_isReadable_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664480);
			Texture.NativeMethodInfoPtr_get_wrapMode_Public_get_TextureWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664481);
			Texture.NativeMethodInfoPtr_set_wrapMode_Public_set_Void_TextureWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664482);
			Texture.NativeMethodInfoPtr_set_wrapModeU_Public_set_Void_TextureWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664483);
			Texture.NativeMethodInfoPtr_set_wrapModeV_Public_set_Void_TextureWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664484);
			Texture.NativeMethodInfoPtr_set_wrapModeW_Public_set_Void_TextureWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664485);
			Texture.NativeMethodInfoPtr_get_filterMode_Public_get_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664486);
			Texture.NativeMethodInfoPtr_set_filterMode_Public_set_Void_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664487);
			Texture.NativeMethodInfoPtr_get_anisoLevel_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664488);
			Texture.NativeMethodInfoPtr_set_anisoLevel_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664489);
			Texture.NativeMethodInfoPtr_set_mipMapBias_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664490);
			Texture.NativeMethodInfoPtr_get_texelSize_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664491);
			Texture.NativeMethodInfoPtr_GetNativeTexturePtr_Public_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664492);
			Texture.NativeMethodInfoPtr_get_updateCount_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664493);
			Texture.NativeMethodInfoPtr_IncrementUpdateCount_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664494);
			Texture.NativeMethodInfoPtr_Internal_GetActiveTextureColorSpace_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664495);
			Texture.NativeMethodInfoPtr_get_activeTextureColorSpace_Internal_get_ColorSpace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664496);
			Texture.NativeMethodInfoPtr_GetTextureColorSpace_Internal_TextureColorSpace_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664497);
			Texture.NativeMethodInfoPtr_GetTextureColorSpace_Internal_TextureColorSpace_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664498);
			Texture.NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_TextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664499);
			Texture.NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_GraphicsFormat_FormatUsage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664500);
			Texture.NativeMethodInfoPtr_CreateNonReadableException_Internal_UnityException_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664501);
			Texture.NativeMethodInfoPtr_CreateNativeArrayLengthOverflowException_Internal_UnityException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664502);
			Texture.NativeMethodInfoPtr_get_texelSize_Injected_Private_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture>.NativeClassPtr, 100664504);
			Texture.get_masterTextureLimitDelegateField = IL2CPP.ResolveICall<Texture.get_masterTextureLimitDelegate>("UnityEngine.Texture::get_masterTextureLimit");
			Texture.set_masterTextureLimitDelegateField = IL2CPP.ResolveICall<Texture.set_masterTextureLimitDelegate>("UnityEngine.Texture::set_masterTextureLimit");
			Texture.get_anisotropicFilteringDelegateField = IL2CPP.ResolveICall<Texture.get_anisotropicFilteringDelegate>("UnityEngine.Texture::get_anisotropicFiltering");
			Texture.set_anisotropicFilteringDelegateField = IL2CPP.ResolveICall<Texture.set_anisotropicFilteringDelegate>("UnityEngine.Texture::set_anisotropicFiltering");
			Texture.SetGlobalAnisotropicFilteringLimitsDelegateField = IL2CPP.ResolveICall<Texture.SetGlobalAnisotropicFilteringLimitsDelegate>("UnityEngine.Texture::SetGlobalAnisotropicFilteringLimits");
			Texture.get_isNativeTextureDelegateField = IL2CPP.ResolveICall<Texture.get_isNativeTextureDelegate>("UnityEngine.Texture::get_isNativeTexture");
			Texture.get_wrapModeUDelegateField = IL2CPP.ResolveICall<Texture.get_wrapModeUDelegate>("UnityEngine.Texture::get_wrapModeU");
			Texture.get_wrapModeVDelegateField = IL2CPP.ResolveICall<Texture.get_wrapModeVDelegate>("UnityEngine.Texture::get_wrapModeV");
			Texture.get_wrapModeWDelegateField = IL2CPP.ResolveICall<Texture.get_wrapModeWDelegate>("UnityEngine.Texture::get_wrapModeW");
			Texture.get_mipMapBiasDelegateField = IL2CPP.ResolveICall<Texture.get_mipMapBiasDelegate>("UnityEngine.Texture::get_mipMapBias");
			Texture.Internal_GetStoredColorSpaceDelegateField = IL2CPP.ResolveICall<Texture.Internal_GetStoredColorSpaceDelegate>("UnityEngine.Texture::Internal_GetStoredColorSpace");
			Texture.get_totalTextureMemoryDelegateField = IL2CPP.ResolveICall<Texture.get_totalTextureMemoryDelegate>("UnityEngine.Texture::get_totalTextureMemory");
			Texture.get_desiredTextureMemoryDelegateField = IL2CPP.ResolveICall<Texture.get_desiredTextureMemoryDelegate>("UnityEngine.Texture::get_desiredTextureMemory");
			Texture.get_targetTextureMemoryDelegateField = IL2CPP.ResolveICall<Texture.get_targetTextureMemoryDelegate>("UnityEngine.Texture::get_targetTextureMemory");
			Texture.get_currentTextureMemoryDelegateField = IL2CPP.ResolveICall<Texture.get_currentTextureMemoryDelegate>("UnityEngine.Texture::get_currentTextureMemory");
			Texture.get_nonStreamingTextureMemoryDelegateField = IL2CPP.ResolveICall<Texture.get_nonStreamingTextureMemoryDelegate>("UnityEngine.Texture::get_nonStreamingTextureMemory");
			Texture.get_streamingMipmapUploadCountDelegateField = IL2CPP.ResolveICall<Texture.get_streamingMipmapUploadCountDelegate>("UnityEngine.Texture::get_streamingMipmapUploadCount");
			Texture.get_streamingRendererCountDelegateField = IL2CPP.ResolveICall<Texture.get_streamingRendererCountDelegate>("UnityEngine.Texture::get_streamingRendererCount");
			Texture.get_streamingTextureCountDelegateField = IL2CPP.ResolveICall<Texture.get_streamingTextureCountDelegate>("UnityEngine.Texture::get_streamingTextureCount");
			Texture.get_nonStreamingTextureCountDelegateField = IL2CPP.ResolveICall<Texture.get_nonStreamingTextureCountDelegate>("UnityEngine.Texture::get_nonStreamingTextureCount");
			Texture.get_streamingTexturePendingLoadCountDelegateField = IL2CPP.ResolveICall<Texture.get_streamingTexturePendingLoadCountDelegate>("UnityEngine.Texture::get_streamingTexturePendingLoadCount");
			Texture.get_streamingTextureLoadingCountDelegateField = IL2CPP.ResolveICall<Texture.get_streamingTextureLoadingCountDelegate>("UnityEngine.Texture::get_streamingTextureLoadingCount");
			Texture.SetStreamingTextureMaterialDebugPropertiesDelegateField = IL2CPP.ResolveICall<Texture.SetStreamingTextureMaterialDebugPropertiesDelegate>("UnityEngine.Texture::SetStreamingTextureMaterialDebugProperties");
			Texture.get_streamingTextureForceLoadAllDelegateField = IL2CPP.ResolveICall<Texture.get_streamingTextureForceLoadAllDelegate>("UnityEngine.Texture::get_streamingTextureForceLoadAll");
			Texture.set_streamingTextureForceLoadAllDelegateField = IL2CPP.ResolveICall<Texture.set_streamingTextureForceLoadAllDelegate>("UnityEngine.Texture::set_streamingTextureForceLoadAll");
			Texture.get_streamingTextureDiscardUnusedMipsDelegateField = IL2CPP.ResolveICall<Texture.get_streamingTextureDiscardUnusedMipsDelegate>("UnityEngine.Texture::get_streamingTextureDiscardUnusedMips");
			Texture.set_streamingTextureDiscardUnusedMipsDelegateField = IL2CPP.ResolveICall<Texture.set_streamingTextureDiscardUnusedMipsDelegate>("UnityEngine.Texture::set_streamingTextureDiscardUnusedMips");
			Texture.get_allowThreadedTextureCreationDelegateField = IL2CPP.ResolveICall<Texture.get_allowThreadedTextureCreationDelegate>("UnityEngine.Texture::get_allowThreadedTextureCreation");
			Texture.set_allowThreadedTextureCreationDelegateField = IL2CPP.ResolveICall<Texture.set_allowThreadedTextureCreationDelegate>("UnityEngine.Texture::set_allowThreadedTextureCreation");
			Texture.GetPixelDataSizeDelegateField = IL2CPP.ResolveICall<Texture.GetPixelDataSizeDelegate>("UnityEngine.Texture::GetPixelDataSize");
			Texture.GetPixelDataOffsetDelegateField = IL2CPP.ResolveICall<Texture.GetPixelDataOffsetDelegate>("UnityEngine.Texture::GetPixelDataOffset");
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public Texture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600148B RID: 5259 RVA: 0x00039028 File Offset: 0x00037228
		// (set) Token: 0x0600148C RID: 5260 RVA: 0x00039046 File Offset: 0x00037246
		public unsafe static int GenerateAllMips
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Texture.NativeFieldInfoPtr_GenerateAllMips, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Texture.NativeFieldInfoPtr_GenerateAllMips, (void*)(&value));
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600148D RID: 5261 RVA: 0x00039056 File Offset: 0x00037256
		// (set) Token: 0x0600148E RID: 5262 RVA: 0x00039062 File Offset: 0x00037262
		public static int masterTextureLimit
		{
			get
			{
				return Texture.get_masterTextureLimitDelegateField();
			}
			set
			{
				Texture.set_masterTextureLimitDelegateField(value);
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x0600148F RID: 5263 RVA: 0x00039072 File Offset: 0x00037272
		// (set) Token: 0x06001490 RID: 5264 RVA: 0x0003907E File Offset: 0x0003727E
		public static AnisotropicFiltering anisotropicFiltering
		{
			get
			{
				return Texture.get_anisotropicFilteringDelegateField();
			}
			set
			{
				Texture.set_anisotropicFilteringDelegateField(value);
			}
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x0003908E File Offset: 0x0003728E
		public static void SetGlobalAnisotropicFilteringLimits(int forcedMin, int globalMax)
		{
			Texture.SetGlobalAnisotropicFilteringLimitsDelegateField(forcedMin, globalMax);
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001492 RID: 5266 RVA: 0x000390A2 File Offset: 0x000372A2
		public bool isNativeTexture
		{
			get
			{
				return Texture.get_isNativeTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x000390FC File Offset: 0x000372FC
		public int GetNativeTextureID()
		{
			return (int)this.GetNativeTexturePtr();
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x00039119 File Offset: 0x00037319
		public TextureColorSpace Internal_GetStoredColorSpace()
		{
			return Texture.Internal_GetStoredColorSpaceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x0003912C File Offset: 0x0003732C
		public bool isDataSRGB
		{
			get
			{
				return this.Internal_GetStoredColorSpace() == TextureColorSpace.sRGB;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x00039147 File Offset: 0x00037347
		public static ulong totalTextureMemory
		{
			get
			{
				return Texture.get_totalTextureMemoryDelegateField();
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600149B RID: 5275 RVA: 0x00039153 File Offset: 0x00037353
		public static ulong desiredTextureMemory
		{
			get
			{
				return Texture.get_desiredTextureMemoryDelegateField();
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x0003915F File Offset: 0x0003735F
		public static ulong targetTextureMemory
		{
			get
			{
				return Texture.get_targetTextureMemoryDelegateField();
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600149D RID: 5277 RVA: 0x0003916B File Offset: 0x0003736B
		public static ulong currentTextureMemory
		{
			get
			{
				return Texture.get_currentTextureMemoryDelegateField();
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600149E RID: 5278 RVA: 0x00039177 File Offset: 0x00037377
		public static ulong nonStreamingTextureMemory
		{
			get
			{
				return Texture.get_nonStreamingTextureMemoryDelegateField();
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x00039183 File Offset: 0x00037383
		public static ulong streamingMipmapUploadCount
		{
			get
			{
				return Texture.get_streamingMipmapUploadCountDelegateField();
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x0003918F File Offset: 0x0003738F
		public static ulong streamingRendererCount
		{
			get
			{
				return Texture.get_streamingRendererCountDelegateField();
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060014A1 RID: 5281 RVA: 0x0003919B File Offset: 0x0003739B
		public static ulong streamingTextureCount
		{
			get
			{
				return Texture.get_streamingTextureCountDelegateField();
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060014A2 RID: 5282 RVA: 0x000391A7 File Offset: 0x000373A7
		public static ulong nonStreamingTextureCount
		{
			get
			{
				return Texture.get_nonStreamingTextureCountDelegateField();
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060014A3 RID: 5283 RVA: 0x000391B3 File Offset: 0x000373B3
		public static ulong streamingTexturePendingLoadCount
		{
			get
			{
				return Texture.get_streamingTexturePendingLoadCountDelegateField();
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060014A4 RID: 5284 RVA: 0x000391BF File Offset: 0x000373BF
		public static ulong streamingTextureLoadingCount
		{
			get
			{
				return Texture.get_streamingTextureLoadingCountDelegateField();
			}
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x000391CB File Offset: 0x000373CB
		public static void SetStreamingTextureMaterialDebugProperties()
		{
			Texture.SetStreamingTextureMaterialDebugPropertiesDelegateField();
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060014A6 RID: 5286 RVA: 0x000391D7 File Offset: 0x000373D7
		// (set) Token: 0x060014A7 RID: 5287 RVA: 0x000391E3 File Offset: 0x000373E3
		public static bool streamingTextureForceLoadAll
		{
			get
			{
				return Texture.get_streamingTextureForceLoadAllDelegateField();
			}
			set
			{
				Texture.set_streamingTextureForceLoadAllDelegateField(value);
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060014A8 RID: 5288 RVA: 0x000391F3 File Offset: 0x000373F3
		// (set) Token: 0x060014A9 RID: 5289 RVA: 0x000391FF File Offset: 0x000373FF
		public static bool streamingTextureDiscardUnusedMips
		{
			get
			{
				return Texture.get_streamingTextureDiscardUnusedMipsDelegateField();
			}
			set
			{
				Texture.set_streamingTextureDiscardUnusedMipsDelegateField(value);
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060014AA RID: 5290 RVA: 0x0003920F File Offset: 0x0003740F
		// (set) Token: 0x060014AB RID: 5291 RVA: 0x0003921B File Offset: 0x0003741B
		public static bool allowThreadedTextureCreation
		{
			get
			{
				return Texture.get_allowThreadedTextureCreationDelegateField();
			}
			set
			{
				Texture.set_allowThreadedTextureCreationDelegateField(value);
			}
		}

		// Token: 0x060014AC RID: 5292 RVA: 0x0003922B File Offset: 0x0003742B
		public ulong GetPixelDataSize(int mipLevel, [Optional] int element)
		{
			return Texture.GetPixelDataSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), mipLevel, element);
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x00039245 File Offset: 0x00037445
		public ulong GetPixelDataOffset(int mipLevel, [Optional] int element)
		{
			return Texture.GetPixelDataOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), mipLevel, element);
		}

		// Token: 0x060014AE RID: 5294 RVA: 0x00039260 File Offset: 0x00037460
		public bool ValidateFormat(RenderTextureFormat format)
		{
			bool flag = SystemInfo.SupportsRenderTextureFormat(format);
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				Debug.LogError(string.Format("RenderTexture creation failed. '{0}' is not supported on this platform. Use 'SystemInfo.SupportsRenderTextureFormat' C# API to check format support.", format.ToString()), this);
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x04000B58 RID: 2904
		private static readonly IntPtr NativeFieldInfoPtr_GenerateAllMips;

		// Token: 0x04000B59 RID: 2905
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000B5A RID: 2906
		private static readonly IntPtr NativeMethodInfoPtr_get_mipmapCount_Public_get_Int32_0;

		// Token: 0x04000B5B RID: 2907
		private static readonly IntPtr NativeMethodInfoPtr_get_graphicsFormat_Public_Virtual_New_get_GraphicsFormat_0;

		// Token: 0x04000B5C RID: 2908
		private static readonly IntPtr NativeMethodInfoPtr_GetDataWidth_Private_Int32_0;

		// Token: 0x04000B5D RID: 2909
		private static readonly IntPtr NativeMethodInfoPtr_GetDataHeight_Private_Int32_0;

		// Token: 0x04000B5E RID: 2910
		private static readonly IntPtr NativeMethodInfoPtr_GetDimension_Private_TextureDimension_0;

		// Token: 0x04000B5F RID: 2911
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_Virtual_New_get_Int32_0;

		// Token: 0x04000B60 RID: 2912
		private static readonly IntPtr NativeMethodInfoPtr_set_width_Public_Virtual_New_set_Void_Int32_0;

		// Token: 0x04000B61 RID: 2913
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_Virtual_New_get_Int32_0;

		// Token: 0x04000B62 RID: 2914
		private static readonly IntPtr NativeMethodInfoPtr_set_height_Public_Virtual_New_set_Void_Int32_0;

		// Token: 0x04000B63 RID: 2915
		private static readonly IntPtr NativeMethodInfoPtr_get_dimension_Public_Virtual_New_get_TextureDimension_0;

		// Token: 0x04000B64 RID: 2916
		private static readonly IntPtr NativeMethodInfoPtr_set_dimension_Public_Virtual_New_set_Void_TextureDimension_0;

		// Token: 0x04000B65 RID: 2917
		private static readonly IntPtr NativeMethodInfoPtr_get_isReadable_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000B66 RID: 2918
		private static readonly IntPtr NativeMethodInfoPtr_get_wrapMode_Public_get_TextureWrapMode_0;

		// Token: 0x04000B67 RID: 2919
		private static readonly IntPtr NativeMethodInfoPtr_set_wrapMode_Public_set_Void_TextureWrapMode_0;

		// Token: 0x04000B68 RID: 2920
		private static readonly IntPtr NativeMethodInfoPtr_set_wrapModeU_Public_set_Void_TextureWrapMode_0;

		// Token: 0x04000B69 RID: 2921
		private static readonly IntPtr NativeMethodInfoPtr_set_wrapModeV_Public_set_Void_TextureWrapMode_0;

		// Token: 0x04000B6A RID: 2922
		private static readonly IntPtr NativeMethodInfoPtr_set_wrapModeW_Public_set_Void_TextureWrapMode_0;

		// Token: 0x04000B6B RID: 2923
		private static readonly IntPtr NativeMethodInfoPtr_get_filterMode_Public_get_FilterMode_0;

		// Token: 0x04000B6C RID: 2924
		private static readonly IntPtr NativeMethodInfoPtr_set_filterMode_Public_set_Void_FilterMode_0;

		// Token: 0x04000B6D RID: 2925
		private static readonly IntPtr NativeMethodInfoPtr_get_anisoLevel_Public_get_Int32_0;

		// Token: 0x04000B6E RID: 2926
		private static readonly IntPtr NativeMethodInfoPtr_set_anisoLevel_Public_set_Void_Int32_0;

		// Token: 0x04000B6F RID: 2927
		private static readonly IntPtr NativeMethodInfoPtr_set_mipMapBias_Public_set_Void_Single_0;

		// Token: 0x04000B70 RID: 2928
		private static readonly IntPtr NativeMethodInfoPtr_get_texelSize_Public_get_Vector2_0;

		// Token: 0x04000B71 RID: 2929
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeTexturePtr_Public_IntPtr_0;

		// Token: 0x04000B72 RID: 2930
		private static readonly IntPtr NativeMethodInfoPtr_get_updateCount_Public_get_UInt32_0;

		// Token: 0x04000B73 RID: 2931
		private static readonly IntPtr NativeMethodInfoPtr_IncrementUpdateCount_Public_Void_0;

		// Token: 0x04000B74 RID: 2932
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetActiveTextureColorSpace_Private_Int32_0;

		// Token: 0x04000B75 RID: 2933
		private static readonly IntPtr NativeMethodInfoPtr_get_activeTextureColorSpace_Internal_get_ColorSpace_0;

		// Token: 0x04000B76 RID: 2934
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureColorSpace_Internal_TextureColorSpace_Boolean_0;

		// Token: 0x04000B77 RID: 2935
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureColorSpace_Internal_TextureColorSpace_GraphicsFormat_0;

		// Token: 0x04000B78 RID: 2936
		private static readonly IntPtr NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_TextureFormat_0;

		// Token: 0x04000B79 RID: 2937
		private static readonly IntPtr NativeMethodInfoPtr_ValidateFormat_Internal_Boolean_GraphicsFormat_FormatUsage_0;

		// Token: 0x04000B7A RID: 2938
		private static readonly IntPtr NativeMethodInfoPtr_CreateNonReadableException_Internal_UnityException_Texture_0;

		// Token: 0x04000B7B RID: 2939
		private static readonly IntPtr NativeMethodInfoPtr_CreateNativeArrayLengthOverflowException_Internal_UnityException_0;

		// Token: 0x04000B7C RID: 2940
		private static readonly IntPtr NativeMethodInfoPtr_get_texelSize_Injected_Private_Void_byref_Vector2_0;

		// Token: 0x04000B7D RID: 2941
		private static readonly Texture.get_masterTextureLimitDelegate get_masterTextureLimitDelegateField;

		// Token: 0x04000B7E RID: 2942
		private static readonly Texture.set_masterTextureLimitDelegate set_masterTextureLimitDelegateField;

		// Token: 0x04000B7F RID: 2943
		private static readonly Texture.get_anisotropicFilteringDelegate get_anisotropicFilteringDelegateField;

		// Token: 0x04000B80 RID: 2944
		private static readonly Texture.set_anisotropicFilteringDelegate set_anisotropicFilteringDelegateField;

		// Token: 0x04000B81 RID: 2945
		private static readonly Texture.SetGlobalAnisotropicFilteringLimitsDelegate SetGlobalAnisotropicFilteringLimitsDelegateField;

		// Token: 0x04000B82 RID: 2946
		private static readonly Texture.get_isNativeTextureDelegate get_isNativeTextureDelegateField;

		// Token: 0x04000B83 RID: 2947
		private static readonly Texture.get_wrapModeUDelegate get_wrapModeUDelegateField;

		// Token: 0x04000B84 RID: 2948
		private static readonly Texture.get_wrapModeVDelegate get_wrapModeVDelegateField;

		// Token: 0x04000B85 RID: 2949
		private static readonly Texture.get_wrapModeWDelegate get_wrapModeWDelegateField;

		// Token: 0x04000B86 RID: 2950
		private static readonly Texture.get_mipMapBiasDelegate get_mipMapBiasDelegateField;

		// Token: 0x04000B87 RID: 2951
		private static readonly Texture.Internal_GetStoredColorSpaceDelegate Internal_GetStoredColorSpaceDelegateField;

		// Token: 0x04000B88 RID: 2952
		private static readonly Texture.get_totalTextureMemoryDelegate get_totalTextureMemoryDelegateField;

		// Token: 0x04000B89 RID: 2953
		private static readonly Texture.get_desiredTextureMemoryDelegate get_desiredTextureMemoryDelegateField;

		// Token: 0x04000B8A RID: 2954
		private static readonly Texture.get_targetTextureMemoryDelegate get_targetTextureMemoryDelegateField;

		// Token: 0x04000B8B RID: 2955
		private static readonly Texture.get_currentTextureMemoryDelegate get_currentTextureMemoryDelegateField;

		// Token: 0x04000B8C RID: 2956
		private static readonly Texture.get_nonStreamingTextureMemoryDelegate get_nonStreamingTextureMemoryDelegateField;

		// Token: 0x04000B8D RID: 2957
		private static readonly Texture.get_streamingMipmapUploadCountDelegate get_streamingMipmapUploadCountDelegateField;

		// Token: 0x04000B8E RID: 2958
		private static readonly Texture.get_streamingRendererCountDelegate get_streamingRendererCountDelegateField;

		// Token: 0x04000B8F RID: 2959
		private static readonly Texture.get_streamingTextureCountDelegate get_streamingTextureCountDelegateField;

		// Token: 0x04000B90 RID: 2960
		private static readonly Texture.get_nonStreamingTextureCountDelegate get_nonStreamingTextureCountDelegateField;

		// Token: 0x04000B91 RID: 2961
		private static readonly Texture.get_streamingTexturePendingLoadCountDelegate get_streamingTexturePendingLoadCountDelegateField;

		// Token: 0x04000B92 RID: 2962
		private static readonly Texture.get_streamingTextureLoadingCountDelegate get_streamingTextureLoadingCountDelegateField;

		// Token: 0x04000B93 RID: 2963
		private static readonly Texture.SetStreamingTextureMaterialDebugPropertiesDelegate SetStreamingTextureMaterialDebugPropertiesDelegateField;

		// Token: 0x04000B94 RID: 2964
		private static readonly Texture.get_streamingTextureForceLoadAllDelegate get_streamingTextureForceLoadAllDelegateField;

		// Token: 0x04000B95 RID: 2965
		private static readonly Texture.set_streamingTextureForceLoadAllDelegate set_streamingTextureForceLoadAllDelegateField;

		// Token: 0x04000B96 RID: 2966
		private static readonly Texture.get_streamingTextureDiscardUnusedMipsDelegate get_streamingTextureDiscardUnusedMipsDelegateField;

		// Token: 0x04000B97 RID: 2967
		private static readonly Texture.set_streamingTextureDiscardUnusedMipsDelegate set_streamingTextureDiscardUnusedMipsDelegateField;

		// Token: 0x04000B98 RID: 2968
		private static readonly Texture.get_allowThreadedTextureCreationDelegate get_allowThreadedTextureCreationDelegateField;

		// Token: 0x04000B99 RID: 2969
		private static readonly Texture.set_allowThreadedTextureCreationDelegate set_allowThreadedTextureCreationDelegateField;

		// Token: 0x04000B9A RID: 2970
		private static readonly Texture.GetPixelDataSizeDelegate GetPixelDataSizeDelegateField;

		// Token: 0x04000B9B RID: 2971
		private static readonly Texture.GetPixelDataOffsetDelegate GetPixelDataOffsetDelegateField;

		// Token: 0x02000441 RID: 1089
		// (Invoke) Token: 0x060014B0 RID: 5296
		private delegate int get_masterTextureLimitDelegate();

		// Token: 0x02000442 RID: 1090
		// (Invoke) Token: 0x060014B2 RID: 5298
		private delegate void set_masterTextureLimitDelegate(int value);

		// Token: 0x02000443 RID: 1091
		// (Invoke) Token: 0x060014B4 RID: 5300
		private delegate AnisotropicFiltering get_anisotropicFilteringDelegate();

		// Token: 0x02000444 RID: 1092
		// (Invoke) Token: 0x060014B6 RID: 5302
		private delegate void set_anisotropicFilteringDelegate(AnisotropicFiltering value);

		// Token: 0x02000445 RID: 1093
		// (Invoke) Token: 0x060014B8 RID: 5304
		private delegate void SetGlobalAnisotropicFilteringLimitsDelegate(int forcedMin, int globalMax);

		// Token: 0x02000446 RID: 1094
		// (Invoke) Token: 0x060014BA RID: 5306
		private delegate bool get_isNativeTextureDelegate(IntPtr @this);

		// Token: 0x02000447 RID: 1095
		// (Invoke) Token: 0x060014BC RID: 5308
		private delegate TextureWrapMode get_wrapModeUDelegate(IntPtr @this);

		// Token: 0x02000448 RID: 1096
		// (Invoke) Token: 0x060014BE RID: 5310
		private delegate TextureWrapMode get_wrapModeVDelegate(IntPtr @this);

		// Token: 0x02000449 RID: 1097
		// (Invoke) Token: 0x060014C0 RID: 5312
		private delegate TextureWrapMode get_wrapModeWDelegate(IntPtr @this);

		// Token: 0x0200044A RID: 1098
		// (Invoke) Token: 0x060014C2 RID: 5314
		private delegate float get_mipMapBiasDelegate(IntPtr @this);

		// Token: 0x0200044B RID: 1099
		// (Invoke) Token: 0x060014C4 RID: 5316
		private delegate TextureColorSpace Internal_GetStoredColorSpaceDelegate(IntPtr @this);

		// Token: 0x0200044C RID: 1100
		// (Invoke) Token: 0x060014C6 RID: 5318
		private delegate ulong get_totalTextureMemoryDelegate();

		// Token: 0x0200044D RID: 1101
		// (Invoke) Token: 0x060014C8 RID: 5320
		private delegate ulong get_desiredTextureMemoryDelegate();

		// Token: 0x0200044E RID: 1102
		// (Invoke) Token: 0x060014CA RID: 5322
		private delegate ulong get_targetTextureMemoryDelegate();

		// Token: 0x0200044F RID: 1103
		// (Invoke) Token: 0x060014CC RID: 5324
		private delegate ulong get_currentTextureMemoryDelegate();

		// Token: 0x02000450 RID: 1104
		// (Invoke) Token: 0x060014CE RID: 5326
		private delegate ulong get_nonStreamingTextureMemoryDelegate();

		// Token: 0x02000451 RID: 1105
		// (Invoke) Token: 0x060014D0 RID: 5328
		private delegate ulong get_streamingMipmapUploadCountDelegate();

		// Token: 0x02000452 RID: 1106
		// (Invoke) Token: 0x060014D2 RID: 5330
		private delegate ulong get_streamingRendererCountDelegate();

		// Token: 0x02000453 RID: 1107
		// (Invoke) Token: 0x060014D4 RID: 5332
		private delegate ulong get_streamingTextureCountDelegate();

		// Token: 0x02000454 RID: 1108
		// (Invoke) Token: 0x060014D6 RID: 5334
		private delegate ulong get_nonStreamingTextureCountDelegate();

		// Token: 0x02000455 RID: 1109
		// (Invoke) Token: 0x060014D8 RID: 5336
		private delegate ulong get_streamingTexturePendingLoadCountDelegate();

		// Token: 0x02000456 RID: 1110
		// (Invoke) Token: 0x060014DA RID: 5338
		private delegate ulong get_streamingTextureLoadingCountDelegate();

		// Token: 0x02000457 RID: 1111
		// (Invoke) Token: 0x060014DC RID: 5340
		private delegate void SetStreamingTextureMaterialDebugPropertiesDelegate();

		// Token: 0x02000458 RID: 1112
		// (Invoke) Token: 0x060014DE RID: 5342
		private delegate bool get_streamingTextureForceLoadAllDelegate();

		// Token: 0x02000459 RID: 1113
		// (Invoke) Token: 0x060014E0 RID: 5344
		private delegate void set_streamingTextureForceLoadAllDelegate(bool value);

		// Token: 0x0200045A RID: 1114
		// (Invoke) Token: 0x060014E2 RID: 5346
		private delegate bool get_streamingTextureDiscardUnusedMipsDelegate();

		// Token: 0x0200045B RID: 1115
		// (Invoke) Token: 0x060014E4 RID: 5348
		private delegate void set_streamingTextureDiscardUnusedMipsDelegate(bool value);

		// Token: 0x0200045C RID: 1116
		// (Invoke) Token: 0x060014E6 RID: 5350
		private delegate bool get_allowThreadedTextureCreationDelegate();

		// Token: 0x0200045D RID: 1117
		// (Invoke) Token: 0x060014E8 RID: 5352
		private delegate void set_allowThreadedTextureCreationDelegate(bool value);

		// Token: 0x0200045E RID: 1118
		// (Invoke) Token: 0x060014EA RID: 5354
		private delegate ulong GetPixelDataSizeDelegate(IntPtr @this, int mipLevel, int element);

		// Token: 0x0200045F RID: 1119
		// (Invoke) Token: 0x060014EC RID: 5356
		private delegate ulong GetPixelDataOffsetDelegate(IntPtr @this, int mipLevel, int element);
	}
}
