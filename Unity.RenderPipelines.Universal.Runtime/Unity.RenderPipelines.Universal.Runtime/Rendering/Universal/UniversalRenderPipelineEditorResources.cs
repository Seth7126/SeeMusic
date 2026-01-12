using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200006A RID: 106
	public class UniversalRenderPipelineEditorResources : ScriptableObject
	{
		// Token: 0x06000705 RID: 1797 RVA: 0x0002291C File Offset: 0x00020B1C
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniversalRenderPipelineEditorResources()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineEditorResources.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00022968 File Offset: 0x00020B68
		// Note: this type is marked as 'beforefieldinit'.
		static UniversalRenderPipelineEditorResources()
		{
			Il2CppClassPointerStore<UniversalRenderPipelineEditorResources>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "UniversalRenderPipelineEditorResources");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources>.NativeClassPtr);
			UniversalRenderPipelineEditorResources.NativeFieldInfoPtr_shaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources>.NativeClassPtr, "shaders");
			UniversalRenderPipelineEditorResources.NativeFieldInfoPtr_materials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources>.NativeClassPtr, "materials");
			UniversalRenderPipelineEditorResources.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources>.NativeClassPtr, 100664041);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0001D0DC File Offset: 0x0001B2DC
		public UniversalRenderPipelineEditorResources(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x000229D4 File Offset: 0x00020BD4
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x00022A08 File Offset: 0x00020C08
		public unsafe UniversalRenderPipelineEditorResources.ShaderResources shaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.NativeFieldInfoPtr_shaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalRenderPipelineEditorResources.ShaderResources>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.NativeFieldInfoPtr_shaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x00022A30 File Offset: 0x00020C30
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x00022A64 File Offset: 0x00020C64
		public unsafe UniversalRenderPipelineEditorResources.MaterialResources materials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.NativeFieldInfoPtr_materials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalRenderPipelineEditorResources.MaterialResources>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.NativeFieldInfoPtr_materials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400059A RID: 1434
		private static readonly IntPtr NativeFieldInfoPtr_shaders;

		// Token: 0x0400059B RID: 1435
		private static readonly IntPtr NativeFieldInfoPtr_materials;

		// Token: 0x0400059C RID: 1436
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200006B RID: 107
		[Serializable]
		public sealed class ShaderResources : Object
		{
			// Token: 0x0600070C RID: 1804 RVA: 0x00022A8C File Offset: 0x00020C8C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ShaderResources()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineEditorResources.ShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600070D RID: 1805 RVA: 0x00022AD8 File Offset: 0x00020CD8
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderResources()
			{
				Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources>.NativeClassPtr, "ShaderResources");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr);
				UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_autodeskInteractivePS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr, "autodeskInteractivePS");
				UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_autodeskInteractiveTransparentPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr, "autodeskInteractiveTransparentPS");
				UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_autodeskInteractiveMaskedPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr, "autodeskInteractiveMaskedPS");
				UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_terrainDetailLitPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr, "terrainDetailLitPS");
				UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_terrainDetailGrassPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr, "terrainDetailGrassPS");
				UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_terrainDetailGrassBillboardPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr, "terrainDetailGrassBillboardPS");
				UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_defaultSpeedTree7PS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr, "defaultSpeedTree7PS");
				UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_defaultSpeedTree8PS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr, "defaultSpeedTree8PS");
				UniversalRenderPipelineEditorResources.ShaderResources.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.ShaderResources>.NativeClassPtr, 100664042);
			}

			// Token: 0x0600070E RID: 1806 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ShaderResources(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700029B RID: 667
			// (get) Token: 0x0600070F RID: 1807 RVA: 0x00022BB8 File Offset: 0x00020DB8
			// (set) Token: 0x06000710 RID: 1808 RVA: 0x00022BEC File Offset: 0x00020DEC
			public unsafe Shader autodeskInteractivePS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_autodeskInteractivePS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_autodeskInteractivePS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029C RID: 668
			// (get) Token: 0x06000711 RID: 1809 RVA: 0x00022C14 File Offset: 0x00020E14
			// (set) Token: 0x06000712 RID: 1810 RVA: 0x00022C48 File Offset: 0x00020E48
			public unsafe Shader autodeskInteractiveTransparentPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_autodeskInteractiveTransparentPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_autodeskInteractiveTransparentPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029D RID: 669
			// (get) Token: 0x06000713 RID: 1811 RVA: 0x00022C70 File Offset: 0x00020E70
			// (set) Token: 0x06000714 RID: 1812 RVA: 0x00022CA4 File Offset: 0x00020EA4
			public unsafe Shader autodeskInteractiveMaskedPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_autodeskInteractiveMaskedPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_autodeskInteractiveMaskedPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029E RID: 670
			// (get) Token: 0x06000715 RID: 1813 RVA: 0x00022CCC File Offset: 0x00020ECC
			// (set) Token: 0x06000716 RID: 1814 RVA: 0x00022D00 File Offset: 0x00020F00
			public unsafe Shader terrainDetailLitPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_terrainDetailLitPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_terrainDetailLitPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029F RID: 671
			// (get) Token: 0x06000717 RID: 1815 RVA: 0x00022D28 File Offset: 0x00020F28
			// (set) Token: 0x06000718 RID: 1816 RVA: 0x00022D5C File Offset: 0x00020F5C
			public unsafe Shader terrainDetailGrassPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_terrainDetailGrassPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_terrainDetailGrassPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A0 RID: 672
			// (get) Token: 0x06000719 RID: 1817 RVA: 0x00022D84 File Offset: 0x00020F84
			// (set) Token: 0x0600071A RID: 1818 RVA: 0x00022DB8 File Offset: 0x00020FB8
			public unsafe Shader terrainDetailGrassBillboardPS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_terrainDetailGrassBillboardPS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_terrainDetailGrassBillboardPS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A1 RID: 673
			// (get) Token: 0x0600071B RID: 1819 RVA: 0x00022DE0 File Offset: 0x00020FE0
			// (set) Token: 0x0600071C RID: 1820 RVA: 0x00022E14 File Offset: 0x00021014
			public unsafe Shader defaultSpeedTree7PS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_defaultSpeedTree7PS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_defaultSpeedTree7PS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A2 RID: 674
			// (get) Token: 0x0600071D RID: 1821 RVA: 0x00022E3C File Offset: 0x0002103C
			// (set) Token: 0x0600071E RID: 1822 RVA: 0x00022E70 File Offset: 0x00021070
			public unsafe Shader defaultSpeedTree8PS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_defaultSpeedTree8PS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.ShaderResources.NativeFieldInfoPtr_defaultSpeedTree8PS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400059D RID: 1437
			private static readonly IntPtr NativeFieldInfoPtr_autodeskInteractivePS;

			// Token: 0x0400059E RID: 1438
			private static readonly IntPtr NativeFieldInfoPtr_autodeskInteractiveTransparentPS;

			// Token: 0x0400059F RID: 1439
			private static readonly IntPtr NativeFieldInfoPtr_autodeskInteractiveMaskedPS;

			// Token: 0x040005A0 RID: 1440
			private static readonly IntPtr NativeFieldInfoPtr_terrainDetailLitPS;

			// Token: 0x040005A1 RID: 1441
			private static readonly IntPtr NativeFieldInfoPtr_terrainDetailGrassPS;

			// Token: 0x040005A2 RID: 1442
			private static readonly IntPtr NativeFieldInfoPtr_terrainDetailGrassBillboardPS;

			// Token: 0x040005A3 RID: 1443
			private static readonly IntPtr NativeFieldInfoPtr_defaultSpeedTree7PS;

			// Token: 0x040005A4 RID: 1444
			private static readonly IntPtr NativeFieldInfoPtr_defaultSpeedTree8PS;

			// Token: 0x040005A5 RID: 1445
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200006C RID: 108
		[Serializable]
		public sealed class MaterialResources : Object
		{
			// Token: 0x0600071F RID: 1823 RVA: 0x00022E98 File Offset: 0x00021098
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MaterialResources()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.MaterialResources>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipelineEditorResources.MaterialResources.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000720 RID: 1824 RVA: 0x00022EE4 File Offset: 0x000210E4
			// Note: this type is marked as 'beforefieldinit'.
			static MaterialResources()
			{
				Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.MaterialResources>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources>.NativeClassPtr, "MaterialResources");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.MaterialResources>.NativeClassPtr);
				UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_lit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.MaterialResources>.NativeClassPtr, "lit");
				UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_particleLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.MaterialResources>.NativeClassPtr, "particleLit");
				UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_terrainLit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.MaterialResources>.NativeClassPtr, "terrainLit");
				UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_decal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.MaterialResources>.NativeClassPtr, "decal");
				UniversalRenderPipelineEditorResources.MaterialResources.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipelineEditorResources.MaterialResources>.NativeClassPtr, 100664043);
			}

			// Token: 0x06000721 RID: 1825 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public MaterialResources(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002A3 RID: 675
			// (get) Token: 0x06000722 RID: 1826 RVA: 0x00022F74 File Offset: 0x00021174
			// (set) Token: 0x06000723 RID: 1827 RVA: 0x00022FA8 File Offset: 0x000211A8
			public unsafe Material lit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_lit);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_lit), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A4 RID: 676
			// (get) Token: 0x06000724 RID: 1828 RVA: 0x00022FD0 File Offset: 0x000211D0
			// (set) Token: 0x06000725 RID: 1829 RVA: 0x00023004 File Offset: 0x00021204
			public unsafe Material particleLit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_particleLit);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_particleLit), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A5 RID: 677
			// (get) Token: 0x06000726 RID: 1830 RVA: 0x0002302C File Offset: 0x0002122C
			// (set) Token: 0x06000727 RID: 1831 RVA: 0x00023060 File Offset: 0x00021260
			public unsafe Material terrainLit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_terrainLit);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_terrainLit), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A6 RID: 678
			// (get) Token: 0x06000728 RID: 1832 RVA: 0x00023088 File Offset: 0x00021288
			// (set) Token: 0x06000729 RID: 1833 RVA: 0x000230BC File Offset: 0x000212BC
			public unsafe Material decal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_decal);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipelineEditorResources.MaterialResources.NativeFieldInfoPtr_decal), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005A6 RID: 1446
			private static readonly IntPtr NativeFieldInfoPtr_lit;

			// Token: 0x040005A7 RID: 1447
			private static readonly IntPtr NativeFieldInfoPtr_particleLit;

			// Token: 0x040005A8 RID: 1448
			private static readonly IntPtr NativeFieldInfoPtr_terrainLit;

			// Token: 0x040005A9 RID: 1449
			private static readonly IntPtr NativeFieldInfoPtr_decal;

			// Token: 0x040005AA RID: 1450
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
