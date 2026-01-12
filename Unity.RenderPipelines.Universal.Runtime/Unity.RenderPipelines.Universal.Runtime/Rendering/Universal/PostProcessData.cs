using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000056 RID: 86
	[Serializable]
	public class PostProcessData : ScriptableObject
	{
		// Token: 0x060005BF RID: 1471 RVA: 0x0001D024 File Offset: 0x0001B224
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PostProcessData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PostProcessData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001D070 File Offset: 0x0001B270
		// Note: this type is marked as 'beforefieldinit'.
		static PostProcessData()
		{
			Il2CppClassPointerStore<PostProcessData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "PostProcessData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessData>.NativeClassPtr);
			PostProcessData.NativeFieldInfoPtr_shaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData>.NativeClassPtr, "shaders");
			PostProcessData.NativeFieldInfoPtr_textures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData>.NativeClassPtr, "textures");
			PostProcessData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessData>.NativeClassPtr, 100663914);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001D0DC File Offset: 0x0001B2DC
		public PostProcessData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0001D0E8 File Offset: 0x0001B2E8
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x0001D11C File Offset: 0x0001B31C
		public unsafe PostProcessData.ShaderResources shaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.NativeFieldInfoPtr_shaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessData.ShaderResources>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.NativeFieldInfoPtr_shaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0001D144 File Offset: 0x0001B344
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x0001D178 File Offset: 0x0001B378
		public unsafe PostProcessData.TextureResources textures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.NativeFieldInfoPtr_textures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PostProcessData.TextureResources>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.NativeFieldInfoPtr_textures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeFieldInfoPtr_shaders;

		// Token: 0x04000476 RID: 1142
		private static readonly IntPtr NativeFieldInfoPtr_textures;

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000057 RID: 87
		[Serializable]
		public sealed class ShaderResources : Object
		{
			// Token: 0x060005C6 RID: 1478 RVA: 0x0001D1A0 File Offset: 0x0001B3A0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShaderResources()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessData.ShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C7 RID: 1479 RVA: 0x0001D1EC File Offset: 0x0001B3EC
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderResources()
			{
				Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PostProcessData>.NativeClassPtr, "ShaderResources");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr);
				PostProcessData.ShaderResources.NativeFieldInfoPtr_stopNanPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "stopNanPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_subpixelMorphologicalAntialiasingPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "subpixelMorphologicalAntialiasingPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_gaussianDepthOfFieldPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "gaussianDepthOfFieldPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_bokehDepthOfFieldPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "bokehDepthOfFieldPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_cameraMotionBlurPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "cameraMotionBlurPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_paniniProjectionPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "paniniProjectionPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_lutBuilderLdrPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "lutBuilderLdrPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_lutBuilderHdrPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "lutBuilderHdrPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_bloomPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "bloomPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_LensFlareDataDrivenPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "LensFlareDataDrivenPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_scalingSetupPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "scalingSetupPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_easuPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "easuPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_uberPostPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "uberPostPS");
				PostProcessData.ShaderResources.NativeFieldInfoPtr_finalPostPassPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, "finalPostPassPS");
				PostProcessData.ShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessData.ShaderResources>.NativeClassPtr, 100663915);
			}

			// Token: 0x060005C8 RID: 1480 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ShaderResources(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001FB RID: 507
			// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0001D344 File Offset: 0x0001B544
			// (set) Token: 0x060005CA RID: 1482 RVA: 0x0001D378 File Offset: 0x0001B578
			public unsafe Shader stopNanPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_stopNanPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_stopNanPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FC RID: 508
			// (get) Token: 0x060005CB RID: 1483 RVA: 0x0001D3A0 File Offset: 0x0001B5A0
			// (set) Token: 0x060005CC RID: 1484 RVA: 0x0001D3D4 File Offset: 0x0001B5D4
			public unsafe Shader subpixelMorphologicalAntialiasingPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_subpixelMorphologicalAntialiasingPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_subpixelMorphologicalAntialiasingPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FD RID: 509
			// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001D3FC File Offset: 0x0001B5FC
			// (set) Token: 0x060005CE RID: 1486 RVA: 0x0001D430 File Offset: 0x0001B630
			public unsafe Shader gaussianDepthOfFieldPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_gaussianDepthOfFieldPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_gaussianDepthOfFieldPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FE RID: 510
			// (get) Token: 0x060005CF RID: 1487 RVA: 0x0001D458 File Offset: 0x0001B658
			// (set) Token: 0x060005D0 RID: 1488 RVA: 0x0001D48C File Offset: 0x0001B68C
			public unsafe Shader bokehDepthOfFieldPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_bokehDepthOfFieldPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_bokehDepthOfFieldPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FF RID: 511
			// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001D4B4 File Offset: 0x0001B6B4
			// (set) Token: 0x060005D2 RID: 1490 RVA: 0x0001D4E8 File Offset: 0x0001B6E8
			public unsafe Shader cameraMotionBlurPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_cameraMotionBlurPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_cameraMotionBlurPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000200 RID: 512
			// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001D510 File Offset: 0x0001B710
			// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0001D544 File Offset: 0x0001B744
			public unsafe Shader paniniProjectionPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_paniniProjectionPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_paniniProjectionPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000201 RID: 513
			// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001D56C File Offset: 0x0001B76C
			// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0001D5A0 File Offset: 0x0001B7A0
			public unsafe Shader lutBuilderLdrPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_lutBuilderLdrPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_lutBuilderLdrPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000202 RID: 514
			// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0001D5C8 File Offset: 0x0001B7C8
			// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0001D5FC File Offset: 0x0001B7FC
			public unsafe Shader lutBuilderHdrPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_lutBuilderHdrPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_lutBuilderHdrPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000203 RID: 515
			// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0001D624 File Offset: 0x0001B824
			// (set) Token: 0x060005DA RID: 1498 RVA: 0x0001D658 File Offset: 0x0001B858
			public unsafe Shader bloomPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_bloomPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_bloomPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000204 RID: 516
			// (get) Token: 0x060005DB RID: 1499 RVA: 0x0001D680 File Offset: 0x0001B880
			// (set) Token: 0x060005DC RID: 1500 RVA: 0x0001D6B4 File Offset: 0x0001B8B4
			public unsafe Shader LensFlareDataDrivenPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_LensFlareDataDrivenPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_LensFlareDataDrivenPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000205 RID: 517
			// (get) Token: 0x060005DD RID: 1501 RVA: 0x0001D6DC File Offset: 0x0001B8DC
			// (set) Token: 0x060005DE RID: 1502 RVA: 0x0001D710 File Offset: 0x0001B910
			public unsafe Shader scalingSetupPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_scalingSetupPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_scalingSetupPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000206 RID: 518
			// (get) Token: 0x060005DF RID: 1503 RVA: 0x0001D738 File Offset: 0x0001B938
			// (set) Token: 0x060005E0 RID: 1504 RVA: 0x0001D76C File Offset: 0x0001B96C
			public unsafe Shader easuPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_easuPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_easuPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000207 RID: 519
			// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0001D794 File Offset: 0x0001B994
			// (set) Token: 0x060005E2 RID: 1506 RVA: 0x0001D7C8 File Offset: 0x0001B9C8
			public unsafe Shader uberPostPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_uberPostPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_uberPostPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000208 RID: 520
			// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0001D7F0 File Offset: 0x0001B9F0
			// (set) Token: 0x060005E4 RID: 1508 RVA: 0x0001D824 File Offset: 0x0001BA24
			public unsafe Shader finalPostPassPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_finalPostPassPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.ShaderResources.NativeFieldInfoPtr_finalPostPassPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000478 RID: 1144
			private static readonly IntPtr NativeFieldInfoPtr_stopNanPS;

			// Token: 0x04000479 RID: 1145
			private static readonly IntPtr NativeFieldInfoPtr_subpixelMorphologicalAntialiasingPS;

			// Token: 0x0400047A RID: 1146
			private static readonly IntPtr NativeFieldInfoPtr_gaussianDepthOfFieldPS;

			// Token: 0x0400047B RID: 1147
			private static readonly IntPtr NativeFieldInfoPtr_bokehDepthOfFieldPS;

			// Token: 0x0400047C RID: 1148
			private static readonly IntPtr NativeFieldInfoPtr_cameraMotionBlurPS;

			// Token: 0x0400047D RID: 1149
			private static readonly IntPtr NativeFieldInfoPtr_paniniProjectionPS;

			// Token: 0x0400047E RID: 1150
			private static readonly IntPtr NativeFieldInfoPtr_lutBuilderLdrPS;

			// Token: 0x0400047F RID: 1151
			private static readonly IntPtr NativeFieldInfoPtr_lutBuilderHdrPS;

			// Token: 0x04000480 RID: 1152
			private static readonly IntPtr NativeFieldInfoPtr_bloomPS;

			// Token: 0x04000481 RID: 1153
			private static readonly IntPtr NativeFieldInfoPtr_LensFlareDataDrivenPS;

			// Token: 0x04000482 RID: 1154
			private static readonly IntPtr NativeFieldInfoPtr_scalingSetupPS;

			// Token: 0x04000483 RID: 1155
			private static readonly IntPtr NativeFieldInfoPtr_easuPS;

			// Token: 0x04000484 RID: 1156
			private static readonly IntPtr NativeFieldInfoPtr_uberPostPS;

			// Token: 0x04000485 RID: 1157
			private static readonly IntPtr NativeFieldInfoPtr_finalPostPassPS;

			// Token: 0x04000486 RID: 1158
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000058 RID: 88
		[Serializable]
		public sealed class TextureResources : Object
		{
			// Token: 0x060005E5 RID: 1509 RVA: 0x0001D84C File Offset: 0x0001BA4C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TextureResources()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PostProcessData.TextureResources>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessData.TextureResources.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005E6 RID: 1510 RVA: 0x0001D898 File Offset: 0x0001BA98
			// Note: this type is marked as 'beforefieldinit'.
			static TextureResources()
			{
				Il2CppClassPointerStore<PostProcessData.TextureResources>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PostProcessData>.NativeClassPtr, "TextureResources");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessData.TextureResources>.NativeClassPtr);
				PostProcessData.TextureResources.NativeFieldInfoPtr_blueNoise16LTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.TextureResources>.NativeClassPtr, "blueNoise16LTex");
				PostProcessData.TextureResources.NativeFieldInfoPtr_filmGrainTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.TextureResources>.NativeClassPtr, "filmGrainTex");
				PostProcessData.TextureResources.NativeFieldInfoPtr_smaaAreaTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.TextureResources>.NativeClassPtr, "smaaAreaTex");
				PostProcessData.TextureResources.NativeFieldInfoPtr_smaaSearchTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessData.TextureResources>.NativeClassPtr, "smaaSearchTex");
				PostProcessData.TextureResources.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessData.TextureResources>.NativeClassPtr, 100663916);
			}

			// Token: 0x060005E7 RID: 1511 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public TextureResources(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000209 RID: 521
			// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0001D928 File Offset: 0x0001BB28
			// (set) Token: 0x060005E9 RID: 1513 RVA: 0x0001D95C File Offset: 0x0001BB5C
			public unsafe Il2CppReferenceArray<Texture2D> blueNoise16LTex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.TextureResources.NativeFieldInfoPtr_blueNoise16LTex);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Texture2D>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.TextureResources.NativeFieldInfoPtr_blueNoise16LTex), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700020A RID: 522
			// (get) Token: 0x060005EA RID: 1514 RVA: 0x0001D984 File Offset: 0x0001BB84
			// (set) Token: 0x060005EB RID: 1515 RVA: 0x0001D9B8 File Offset: 0x0001BBB8
			public unsafe Il2CppReferenceArray<Texture2D> filmGrainTex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.TextureResources.NativeFieldInfoPtr_filmGrainTex);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Texture2D>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.TextureResources.NativeFieldInfoPtr_filmGrainTex), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700020B RID: 523
			// (get) Token: 0x060005EC RID: 1516 RVA: 0x0001D9E0 File Offset: 0x0001BBE0
			// (set) Token: 0x060005ED RID: 1517 RVA: 0x0001DA14 File Offset: 0x0001BC14
			public unsafe Texture2D smaaAreaTex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.TextureResources.NativeFieldInfoPtr_smaaAreaTex);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.TextureResources.NativeFieldInfoPtr_smaaAreaTex), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700020C RID: 524
			// (get) Token: 0x060005EE RID: 1518 RVA: 0x0001DA3C File Offset: 0x0001BC3C
			// (set) Token: 0x060005EF RID: 1519 RVA: 0x0001DA70 File Offset: 0x0001BC70
			public unsafe Texture2D smaaSearchTex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.TextureResources.NativeFieldInfoPtr_smaaSearchTex);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PostProcessData.TextureResources.NativeFieldInfoPtr_smaaSearchTex), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000487 RID: 1159
			private static readonly IntPtr NativeFieldInfoPtr_blueNoise16LTex;

			// Token: 0x04000488 RID: 1160
			private static readonly IntPtr NativeFieldInfoPtr_filmGrainTex;

			// Token: 0x04000489 RID: 1161
			private static readonly IntPtr NativeFieldInfoPtr_smaaAreaTex;

			// Token: 0x0400048A RID: 1162
			private static readonly IntPtr NativeFieldInfoPtr_smaaSearchTex;

			// Token: 0x0400048B RID: 1163
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
