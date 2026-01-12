using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000053 RID: 83
	public class RenderGraphDefaultResources : Object
	{
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x000160C8 File Offset: 0x000142C8
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x00016118 File Offset: 0x00014318
		public unsafe TextureHandle blackTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_get_blackTexture_Public_get_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_set_blackTexture_Private_set_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x0001616C File Offset: 0x0001436C
		// (set) Token: 0x060004BE RID: 1214 RVA: 0x000161BC File Offset: 0x000143BC
		public unsafe TextureHandle whiteTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_get_whiteTexture_Public_get_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_set_whiteTexture_Private_set_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x00016210 File Offset: 0x00014410
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x00016260 File Offset: 0x00014460
		public unsafe TextureHandle clearTextureXR
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_get_clearTextureXR_Public_get_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_set_clearTextureXR_Private_set_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x000162B4 File Offset: 0x000144B4
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x00016304 File Offset: 0x00014504
		public unsafe TextureHandle magentaTextureXR
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_get_magentaTextureXR_Public_get_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_set_magentaTextureXR_Private_set_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x00016358 File Offset: 0x00014558
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x000163A8 File Offset: 0x000145A8
		public unsafe TextureHandle blackTextureXR
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_get_blackTextureXR_Public_get_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_set_blackTextureXR_Private_set_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x000163FC File Offset: 0x000145FC
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0001644C File Offset: 0x0001464C
		public unsafe TextureHandle blackTextureArrayXR
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_get_blackTextureArrayXR_Public_get_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_set_blackTextureArrayXR_Private_set_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x000164A0 File Offset: 0x000146A0
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x000164F0 File Offset: 0x000146F0
		public unsafe TextureHandle blackUIntTextureXR
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_get_blackUIntTextureXR_Public_get_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_set_blackUIntTextureXR_Private_set_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00016544 File Offset: 0x00014744
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x00016594 File Offset: 0x00014794
		public unsafe TextureHandle blackTexture3DXR
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_get_blackTexture3DXR_Public_get_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_set_blackTexture3DXR_Private_set_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x000165E8 File Offset: 0x000147E8
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x00016638 File Offset: 0x00014838
		public unsafe TextureHandle whiteTextureXR
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_get_whiteTextureXR_Public_get_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_set_whiteTextureXR_Private_set_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0001668C File Offset: 0x0001488C
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x000166DC File Offset: 0x000148DC
		public unsafe TextureHandle defaultShadowTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_get_defaultShadowTexture_Public_get_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_set_defaultShadowTexture_Private_set_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00016730 File Offset: 0x00014930
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925979, RefRangeEnd = 925980, XrefRangeStart = 925965, XrefRangeEnd = 925979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphDefaultResources()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001677C File Offset: 0x0001497C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925984, RefRangeEnd = 925985, XrefRangeStart = 925980, XrefRangeEnd = 925984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_Cleanup_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000167C0 File Offset: 0x000149C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 926011, RefRangeEnd = 926012, XrefRangeStart = 925985, XrefRangeEnd = 926011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeForRendering(RenderGraph renderGraph)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderGraph);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphDefaultResources.NativeMethodInfoPtr_InitializeForRendering_Internal_Void_RenderGraph_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0001681C File Offset: 0x00014A1C
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphDefaultResources()
		{
			Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphDefaultResources");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr);
			RenderGraphDefaultResources.NativeFieldInfoPtr_m_IsValid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "m_IsValid");
			RenderGraphDefaultResources.NativeFieldInfoPtr_m_BlackTexture2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "m_BlackTexture2D");
			RenderGraphDefaultResources.NativeFieldInfoPtr_m_WhiteTexture2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "m_WhiteTexture2D");
			RenderGraphDefaultResources.NativeFieldInfoPtr_m_ShadowTexture2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "m_ShadowTexture2D");
			RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "<blackTexture>k__BackingField");
			RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "<whiteTexture>k__BackingField");
			RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "<clearTextureXR>k__BackingField");
			RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "<magentaTextureXR>k__BackingField");
			RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "<blackTextureXR>k__BackingField");
			RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "<blackTextureArrayXR>k__BackingField");
			RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "<blackUIntTextureXR>k__BackingField");
			RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "<blackTexture3DXR>k__BackingField");
			RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "<whiteTextureXR>k__BackingField");
			RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, "<defaultShadowTexture>k__BackingField");
			RenderGraphDefaultResources.NativeMethodInfoPtr_get_blackTexture_Public_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663693);
			RenderGraphDefaultResources.NativeMethodInfoPtr_set_blackTexture_Private_set_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663694);
			RenderGraphDefaultResources.NativeMethodInfoPtr_get_whiteTexture_Public_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663695);
			RenderGraphDefaultResources.NativeMethodInfoPtr_set_whiteTexture_Private_set_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663696);
			RenderGraphDefaultResources.NativeMethodInfoPtr_get_clearTextureXR_Public_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663697);
			RenderGraphDefaultResources.NativeMethodInfoPtr_set_clearTextureXR_Private_set_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663698);
			RenderGraphDefaultResources.NativeMethodInfoPtr_get_magentaTextureXR_Public_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663699);
			RenderGraphDefaultResources.NativeMethodInfoPtr_set_magentaTextureXR_Private_set_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663700);
			RenderGraphDefaultResources.NativeMethodInfoPtr_get_blackTextureXR_Public_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663701);
			RenderGraphDefaultResources.NativeMethodInfoPtr_set_blackTextureXR_Private_set_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663702);
			RenderGraphDefaultResources.NativeMethodInfoPtr_get_blackTextureArrayXR_Public_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663703);
			RenderGraphDefaultResources.NativeMethodInfoPtr_set_blackTextureArrayXR_Private_set_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663704);
			RenderGraphDefaultResources.NativeMethodInfoPtr_get_blackUIntTextureXR_Public_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663705);
			RenderGraphDefaultResources.NativeMethodInfoPtr_set_blackUIntTextureXR_Private_set_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663706);
			RenderGraphDefaultResources.NativeMethodInfoPtr_get_blackTexture3DXR_Public_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663707);
			RenderGraphDefaultResources.NativeMethodInfoPtr_set_blackTexture3DXR_Private_set_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663708);
			RenderGraphDefaultResources.NativeMethodInfoPtr_get_whiteTextureXR_Public_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663709);
			RenderGraphDefaultResources.NativeMethodInfoPtr_set_whiteTextureXR_Private_set_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663710);
			RenderGraphDefaultResources.NativeMethodInfoPtr_get_defaultShadowTexture_Public_get_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663711);
			RenderGraphDefaultResources.NativeMethodInfoPtr_set_defaultShadowTexture_Private_set_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663712);
			RenderGraphDefaultResources.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663713);
			RenderGraphDefaultResources.NativeMethodInfoPtr_Cleanup_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663714);
			RenderGraphDefaultResources.NativeMethodInfoPtr_InitializeForRendering_Internal_Void_RenderGraph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphDefaultResources>.NativeClassPtr, 100663715);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public RenderGraphDefaultResources(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00016B30 File Offset: 0x00014D30
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00016B58 File Offset: 0x00014D58
		public unsafe bool m_IsValid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_m_IsValid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_m_IsValid)) = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00016B7C File Offset: 0x00014D7C
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00016BB0 File Offset: 0x00014DB0
		public unsafe RTHandle m_BlackTexture2D
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_m_BlackTexture2D);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_m_BlackTexture2D), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00016BD8 File Offset: 0x00014DD8
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00016C0C File Offset: 0x00014E0C
		public unsafe RTHandle m_WhiteTexture2D
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_m_WhiteTexture2D);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_m_WhiteTexture2D), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00016C34 File Offset: 0x00014E34
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x00016C68 File Offset: 0x00014E68
		public unsafe RTHandle m_ShadowTexture2D
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_m_ShadowTexture2D);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_m_ShadowTexture2D), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00016C90 File Offset: 0x00014E90
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x00016CB8 File Offset: 0x00014EB8
		public unsafe TextureHandle field_Private_TextureHandle_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_0)) = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00016CDC File Offset: 0x00014EDC
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x00016D04 File Offset: 0x00014F04
		public unsafe TextureHandle field_Private_TextureHandle_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_1)) = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00016D28 File Offset: 0x00014F28
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00016D50 File Offset: 0x00014F50
		public unsafe TextureHandle field_Private_TextureHandle_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_2)) = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00016D74 File Offset: 0x00014F74
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00016D9C File Offset: 0x00014F9C
		public unsafe TextureHandle field_Private_TextureHandle_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_3)) = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00016DC0 File Offset: 0x00014FC0
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00016DE8 File Offset: 0x00014FE8
		public unsafe TextureHandle field_Private_TextureHandle_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_4)) = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00016E0C File Offset: 0x0001500C
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00016E34 File Offset: 0x00015034
		public unsafe TextureHandle field_Private_TextureHandle_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_5)) = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00016E58 File Offset: 0x00015058
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00016E80 File Offset: 0x00015080
		public unsafe TextureHandle field_Private_TextureHandle_6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_6);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_6)) = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x00016EA4 File Offset: 0x000150A4
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x00016ECC File Offset: 0x000150CC
		public unsafe TextureHandle field_Private_TextureHandle_7
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_7);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_7)) = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00016EF0 File Offset: 0x000150F0
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00016F18 File Offset: 0x00015118
		public unsafe TextureHandle field_Private_TextureHandle_8
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_8);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_8)) = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00016F3C File Offset: 0x0001513C
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x00016F64 File Offset: 0x00015164
		public unsafe TextureHandle field_Private_TextureHandle_9
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_9);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphDefaultResources.NativeFieldInfoPtr_field_Private_TextureHandle_9)) = value;
			}
		}

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeFieldInfoPtr_m_IsValid;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackTexture2D;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeFieldInfoPtr_m_WhiteTexture2D;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowTexture2D;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureHandle_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureHandle_1;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureHandle_2;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureHandle_3;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureHandle_4;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureHandle_5;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureHandle_6;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureHandle_7;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureHandle_8;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureHandle_9;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_get_blackTexture_Public_get_TextureHandle_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_set_blackTexture_Private_set_Void_TextureHandle_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_get_whiteTexture_Public_get_TextureHandle_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_set_whiteTexture_Private_set_Void_TextureHandle_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr_get_clearTextureXR_Public_get_TextureHandle_0;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeMethodInfoPtr_set_clearTextureXR_Private_set_Void_TextureHandle_0;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr_get_magentaTextureXR_Public_get_TextureHandle_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr_set_magentaTextureXR_Private_set_Void_TextureHandle_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr_get_blackTextureXR_Public_get_TextureHandle_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_set_blackTextureXR_Private_set_Void_TextureHandle_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_get_blackTextureArrayXR_Public_get_TextureHandle_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_set_blackTextureArrayXR_Private_set_Void_TextureHandle_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_get_blackUIntTextureXR_Public_get_TextureHandle_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_set_blackUIntTextureXR_Private_set_Void_TextureHandle_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_get_blackTexture3DXR_Public_get_TextureHandle_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_set_blackTexture3DXR_Private_set_Void_TextureHandle_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_get_whiteTextureXR_Public_get_TextureHandle_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_set_whiteTextureXR_Private_set_Void_TextureHandle_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultShadowTexture_Public_get_TextureHandle_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultShadowTexture_Private_set_Void_TextureHandle_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Internal_Void_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_InitializeForRendering_Internal_Void_RenderGraph_0;
	}
}
