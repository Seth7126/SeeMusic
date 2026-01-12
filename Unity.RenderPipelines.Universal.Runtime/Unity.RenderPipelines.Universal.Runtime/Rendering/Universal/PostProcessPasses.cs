using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000120 RID: 288
	public sealed class PostProcessPasses : ValueType
	{
		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x0004B420 File Offset: 0x00049620
		public unsafe ColorGradingLutPass colorGradingLutPass
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPasses.NativeMethodInfoPtr_get_colorGradingLutPass_Public_get_ColorGradingLutPass_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ColorGradingLutPass>(intPtr3) : null;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x0004B47C File Offset: 0x0004967C
		public unsafe PostProcessPass postProcessPass
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPasses.NativeMethodInfoPtr_get_postProcessPass_Public_get_PostProcessPass_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PostProcessPass>(intPtr3) : null;
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x0004B4D8 File Offset: 0x000496D8
		public unsafe PostProcessPass finalPostProcessPass
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPasses.NativeMethodInfoPtr_get_finalPostProcessPass_Public_get_PostProcessPass_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PostProcessPass>(intPtr3) : null;
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x0004B534 File Offset: 0x00049734
		public unsafe RenderTargetHandle afterPostProcessColor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPasses.NativeMethodInfoPtr_get_afterPostProcessColor_Public_get_RenderTargetHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x0004B58C File Offset: 0x0004978C
		public unsafe RenderTargetHandle colorGradingLut
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPasses.NativeMethodInfoPtr_get_colorGradingLut_Public_get_RenderTargetHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x0004B5E4 File Offset: 0x000497E4
		public unsafe bool isCreated
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 734442, RefRangeEnd = 734445, XrefRangeStart = 734438, XrefRangeEnd = 734442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPasses.NativeMethodInfoPtr_get_isCreated_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x0004B63C File Offset: 0x0004983C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 734467, RefRangeEnd = 734469, XrefRangeStart = 734445, XrefRangeEnd = 734467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PostProcessPasses(PostProcessData rendererPostProcessData, Material blitMaterial)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererPostProcessData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(blitMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPasses.NativeMethodInfoPtr__ctor_Public_Void_PostProcessData_Material_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x0004B6BC File Offset: 0x000498BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 734504, RefRangeEnd = 734505, XrefRangeStart = 734469, XrefRangeEnd = 734504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Recreate(PostProcessData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPasses.NativeMethodInfoPtr_Recreate_Public_Void_PostProcessData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x0004B71C File Offset: 0x0004991C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 734508, RefRangeEnd = 734509, XrefRangeStart = 734505, XrefRangeEnd = 734508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessPasses.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x0004B764 File Offset: 0x00049964
		// Note: this type is marked as 'beforefieldinit'.
		static PostProcessPasses()
		{
			Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "PostProcessPasses");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr);
			PostProcessPasses.NativeFieldInfoPtr_m_ColorGradingLutPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, "m_ColorGradingLutPass");
			PostProcessPasses.NativeFieldInfoPtr_m_PostProcessPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, "m_PostProcessPass");
			PostProcessPasses.NativeFieldInfoPtr_m_FinalPostProcessPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, "m_FinalPostProcessPass");
			PostProcessPasses.NativeFieldInfoPtr_m_AfterPostProcessColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, "m_AfterPostProcessColor");
			PostProcessPasses.NativeFieldInfoPtr_m_ColorGradingLut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, "m_ColorGradingLut");
			PostProcessPasses.NativeFieldInfoPtr_m_RendererPostProcessData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, "m_RendererPostProcessData");
			PostProcessPasses.NativeFieldInfoPtr_m_CurrentPostProcessData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, "m_CurrentPostProcessData");
			PostProcessPasses.NativeFieldInfoPtr_m_BlitMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, "m_BlitMaterial");
			PostProcessPasses.NativeMethodInfoPtr_get_colorGradingLutPass_Public_get_ColorGradingLutPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, 100664894);
			PostProcessPasses.NativeMethodInfoPtr_get_postProcessPass_Public_get_PostProcessPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, 100664895);
			PostProcessPasses.NativeMethodInfoPtr_get_finalPostProcessPass_Public_get_PostProcessPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, 100664896);
			PostProcessPasses.NativeMethodInfoPtr_get_afterPostProcessColor_Public_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, 100664897);
			PostProcessPasses.NativeMethodInfoPtr_get_colorGradingLut_Public_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, 100664898);
			PostProcessPasses.NativeMethodInfoPtr_get_isCreated_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, 100664899);
			PostProcessPasses.NativeMethodInfoPtr__ctor_Public_Void_PostProcessData_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, 100664900);
			PostProcessPasses.NativeMethodInfoPtr_Recreate_Public_Void_PostProcessData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, 100664901);
			PostProcessPasses.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr, 100664902);
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x0001105C File Offset: 0x0000F25C
		public PostProcessPasses(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x0004B8E8 File Offset: 0x00049AE8
		public PostProcessPasses()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PostProcessPasses>.NativeClassPtr))
		{
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x0004B8FC File Offset: 0x00049AFC
		// (set) Token: 0x0600108B RID: 4235 RVA: 0x0004B930 File Offset: 0x00049B30
		public unsafe ColorGradingLutPass m_ColorGradingLutPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_ColorGradingLutPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ColorGradingLutPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_ColorGradingLutPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x0004B958 File Offset: 0x00049B58
		// (set) Token: 0x0600108D RID: 4237 RVA: 0x0004B98C File Offset: 0x00049B8C
		public unsafe PostProcessPass m_PostProcessPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_PostProcessPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_PostProcessPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x0004B9B4 File Offset: 0x00049BB4
		// (set) Token: 0x0600108F RID: 4239 RVA: 0x0004B9E8 File Offset: 0x00049BE8
		public unsafe PostProcessPass m_FinalPostProcessPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_FinalPostProcessPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_FinalPostProcessPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x0004BA10 File Offset: 0x00049C10
		// (set) Token: 0x06001091 RID: 4241 RVA: 0x0004BA38 File Offset: 0x00049C38
		public unsafe RenderTargetHandle m_AfterPostProcessColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_AfterPostProcessColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_AfterPostProcessColor)) = value;
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x0004BA5C File Offset: 0x00049C5C
		// (set) Token: 0x06001093 RID: 4243 RVA: 0x0004BA84 File Offset: 0x00049C84
		public unsafe RenderTargetHandle m_ColorGradingLut
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_ColorGradingLut);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_ColorGradingLut)) = value;
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x0004BAA8 File Offset: 0x00049CA8
		// (set) Token: 0x06001095 RID: 4245 RVA: 0x0004BADC File Offset: 0x00049CDC
		public unsafe PostProcessData m_RendererPostProcessData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_RendererPostProcessData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_RendererPostProcessData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x0004BB04 File Offset: 0x00049D04
		// (set) Token: 0x06001097 RID: 4247 RVA: 0x0004BB38 File Offset: 0x00049D38
		public unsafe PostProcessData m_CurrentPostProcessData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_CurrentPostProcessData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_CurrentPostProcessData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x0004BB60 File Offset: 0x00049D60
		// (set) Token: 0x06001099 RID: 4249 RVA: 0x0004BB94 File Offset: 0x00049D94
		public unsafe Material m_BlitMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_BlitMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessPasses.NativeFieldInfoPtr_m_BlitMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000BDB RID: 3035
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorGradingLutPass;

		// Token: 0x04000BDC RID: 3036
		private static readonly IntPtr NativeFieldInfoPtr_m_PostProcessPass;

		// Token: 0x04000BDD RID: 3037
		private static readonly IntPtr NativeFieldInfoPtr_m_FinalPostProcessPass;

		// Token: 0x04000BDE RID: 3038
		private static readonly IntPtr NativeFieldInfoPtr_m_AfterPostProcessColor;

		// Token: 0x04000BDF RID: 3039
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorGradingLut;

		// Token: 0x04000BE0 RID: 3040
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererPostProcessData;

		// Token: 0x04000BE1 RID: 3041
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentPostProcessData;

		// Token: 0x04000BE2 RID: 3042
		private static readonly IntPtr NativeFieldInfoPtr_m_BlitMaterial;

		// Token: 0x04000BE3 RID: 3043
		private static readonly IntPtr NativeMethodInfoPtr_get_colorGradingLutPass_Public_get_ColorGradingLutPass_0;

		// Token: 0x04000BE4 RID: 3044
		private static readonly IntPtr NativeMethodInfoPtr_get_postProcessPass_Public_get_PostProcessPass_0;

		// Token: 0x04000BE5 RID: 3045
		private static readonly IntPtr NativeMethodInfoPtr_get_finalPostProcessPass_Public_get_PostProcessPass_0;

		// Token: 0x04000BE6 RID: 3046
		private static readonly IntPtr NativeMethodInfoPtr_get_afterPostProcessColor_Public_get_RenderTargetHandle_0;

		// Token: 0x04000BE7 RID: 3047
		private static readonly IntPtr NativeMethodInfoPtr_get_colorGradingLut_Public_get_RenderTargetHandle_0;

		// Token: 0x04000BE8 RID: 3048
		private static readonly IntPtr NativeMethodInfoPtr_get_isCreated_Public_get_Boolean_0;

		// Token: 0x04000BE9 RID: 3049
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PostProcessData_Material_0;

		// Token: 0x04000BEA RID: 3050
		private static readonly IntPtr NativeMethodInfoPtr_Recreate_Public_Void_PostProcessData_0;

		// Token: 0x04000BEB RID: 3051
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
	}
}
