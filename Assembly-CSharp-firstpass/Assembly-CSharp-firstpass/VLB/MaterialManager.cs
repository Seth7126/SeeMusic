using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace VLB
{
	// Token: 0x0200001F RID: 31
	public static class MaterialManager : global::Il2CppSystem.Object
	{
		// Token: 0x060001C2 RID: 450 RVA: 0x000089E4 File Offset: 0x00006BE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1030881, RefRangeEnd = 1030883, XrefRangeStart = 1030855, XrefRangeEnd = 1030881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material NewMaterial(bool gpuInstanced)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref gpuInstanced;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialManager.NativeMethodInfoPtr_NewMaterial_Public_Static_Material_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00008A40 File Offset: 0x00006C40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1030921, RefRangeEnd = 1030922, XrefRangeStart = 1030883, XrefRangeEnd = 1030921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetInstancedMaterial(uint groupID, MaterialManager.StaticProperties staticProps)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref groupID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(staticProps);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialManager.NativeMethodInfoPtr_GetInstancedMaterial_Public_Static_Material_UInt32_StaticProperties_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00008AB4 File Offset: 0x00006CB4
		// Note: this type is marked as 'beforefieldinit'.
		static MaterialManager()
		{
			Il2CppClassPointerStore<MaterialManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "MaterialManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaterialManager>.NativeClassPtr);
			MaterialManager.NativeFieldInfoPtr_materialPropertyBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager>.NativeClassPtr, "materialPropertyBlock");
			MaterialManager.NativeFieldInfoPtr_BlendingMode_SrcFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager>.NativeClassPtr, "BlendingMode_SrcFactor");
			MaterialManager.NativeFieldInfoPtr_BlendingMode_DstFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager>.NativeClassPtr, "BlendingMode_DstFactor");
			MaterialManager.NativeFieldInfoPtr_BlendingMode_AlphaAsBlack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager>.NativeClassPtr, "BlendingMode_AlphaAsBlack");
			MaterialManager.NativeFieldInfoPtr_kStaticPropertiesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager>.NativeClassPtr, "kStaticPropertiesCount");
			MaterialManager.NativeFieldInfoPtr_ms_MaterialsGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager>.NativeClassPtr, "ms_MaterialsGroup");
			MaterialManager.NativeMethodInfoPtr_NewMaterial_Public_Static_Material_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialManager>.NativeClassPtr, 100663437);
			MaterialManager.NativeMethodInfoPtr_GetInstancedMaterial_Public_Static_Material_UInt32_StaticProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialManager>.NativeClassPtr, 100663438);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000027A0 File Offset: 0x000009A0
		public MaterialManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00008B84 File Offset: 0x00006D84
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00008BAF File Offset: 0x00006DAF
		public unsafe static MaterialPropertyBlock materialPropertyBlock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MaterialManager.NativeFieldInfoPtr_materialPropertyBlock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MaterialManager.NativeFieldInfoPtr_materialPropertyBlock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00008BC4 File Offset: 0x00006DC4
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00008BEF File Offset: 0x00006DEF
		public unsafe static Il2CppStructArray<BlendMode> BlendingMode_SrcFactor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MaterialManager.NativeFieldInfoPtr_BlendingMode_SrcFactor, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<BlendMode>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MaterialManager.NativeFieldInfoPtr_BlendingMode_SrcFactor, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00008C04 File Offset: 0x00006E04
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00008C2F File Offset: 0x00006E2F
		public unsafe static Il2CppStructArray<BlendMode> BlendingMode_DstFactor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MaterialManager.NativeFieldInfoPtr_BlendingMode_DstFactor, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<BlendMode>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MaterialManager.NativeFieldInfoPtr_BlendingMode_DstFactor, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00008C44 File Offset: 0x00006E44
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00008C6F File Offset: 0x00006E6F
		public unsafe static Il2CppStructArray<bool> BlendingMode_AlphaAsBlack
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MaterialManager.NativeFieldInfoPtr_BlendingMode_AlphaAsBlack, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MaterialManager.NativeFieldInfoPtr_BlendingMode_AlphaAsBlack, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00008C84 File Offset: 0x00006E84
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00008CA2 File Offset: 0x00006EA2
		public unsafe static int kStaticPropertiesCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MaterialManager.NativeFieldInfoPtr_kStaticPropertiesCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MaterialManager.NativeFieldInfoPtr_kStaticPropertiesCount, (void*)(&value));
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00008CB4 File Offset: 0x00006EB4
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00008CDF File Offset: 0x00006EDF
		public unsafe static Hashtable ms_MaterialsGroup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MaterialManager.NativeFieldInfoPtr_ms_MaterialsGroup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MaterialManager.NativeFieldInfoPtr_ms_MaterialsGroup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeFieldInfoPtr_materialPropertyBlock;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeFieldInfoPtr_BlendingMode_SrcFactor;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeFieldInfoPtr_BlendingMode_DstFactor;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeFieldInfoPtr_BlendingMode_AlphaAsBlack;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeFieldInfoPtr_kStaticPropertiesCount;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeFieldInfoPtr_ms_MaterialsGroup;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_NewMaterial_Public_Static_Material_Boolean_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_GetInstancedMaterial_Public_Static_Material_UInt32_StaticProperties_0;

		// Token: 0x02000020 RID: 32
		public enum BlendingMode
		{
			// Token: 0x0400014D RID: 333
			Additive,
			// Token: 0x0400014E RID: 334
			SoftAdditive,
			// Token: 0x0400014F RID: 335
			TraditionalTransparency,
			// Token: 0x04000150 RID: 336
			Count
		}

		// Token: 0x02000021 RID: 33
		public enum Noise3D
		{
			// Token: 0x04000152 RID: 338
			Off,
			// Token: 0x04000153 RID: 339
			On,
			// Token: 0x04000154 RID: 340
			Count
		}

		// Token: 0x02000022 RID: 34
		public enum DepthBlend
		{
			// Token: 0x04000156 RID: 342
			Off,
			// Token: 0x04000157 RID: 343
			On,
			// Token: 0x04000158 RID: 344
			Count
		}

		// Token: 0x02000023 RID: 35
		public enum ColorGradient
		{
			// Token: 0x0400015A RID: 346
			Off,
			// Token: 0x0400015B RID: 347
			MatrixLow,
			// Token: 0x0400015C RID: 348
			MatrixHigh,
			// Token: 0x0400015D RID: 349
			Count
		}

		// Token: 0x02000024 RID: 36
		public enum ClippingPlane
		{
			// Token: 0x0400015F RID: 351
			Off,
			// Token: 0x04000160 RID: 352
			On,
			// Token: 0x04000161 RID: 353
			Count
		}

		// Token: 0x02000025 RID: 37
		public class StaticProperties : global::Il2CppSystem.Object
		{
			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x060001D2 RID: 466 RVA: 0x00008CF4 File Offset: 0x00006EF4
			public unsafe int materialID
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialManager.StaticProperties.NativeMethodInfoPtr_get_materialID_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001D3 RID: 467 RVA: 0x00008D44 File Offset: 0x00006F44
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1030844, RefRangeEnd = 1030846, XrefRangeStart = 1030801, XrefRangeEnd = 1030844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ApplyToMaterial(Material mat)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialManager.StaticProperties.NativeMethodInfoPtr_ApplyToMaterial_Public_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x00008DA0 File Offset: 0x00006FA0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StaticProperties()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MaterialManager.StaticProperties>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialManager.StaticProperties.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001D5 RID: 469 RVA: 0x00008DEC File Offset: 0x00006FEC
			// Note: this type is marked as 'beforefieldinit'.
			static StaticProperties()
			{
				Il2CppClassPointerStore<MaterialManager.StaticProperties>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MaterialManager>.NativeClassPtr, "StaticProperties");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaterialManager.StaticProperties>.NativeClassPtr);
				MaterialManager.StaticProperties.NativeFieldInfoPtr_blendingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager.StaticProperties>.NativeClassPtr, "blendingMode");
				MaterialManager.StaticProperties.NativeFieldInfoPtr_noise3D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager.StaticProperties>.NativeClassPtr, "noise3D");
				MaterialManager.StaticProperties.NativeFieldInfoPtr_depthBlend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager.StaticProperties>.NativeClassPtr, "depthBlend");
				MaterialManager.StaticProperties.NativeFieldInfoPtr_colorGradient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager.StaticProperties>.NativeClassPtr, "colorGradient");
				MaterialManager.StaticProperties.NativeFieldInfoPtr_clippingPlane = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager.StaticProperties>.NativeClassPtr, "clippingPlane");
				MaterialManager.StaticProperties.NativeMethodInfoPtr_get_materialID_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialManager.StaticProperties>.NativeClassPtr, 100663440);
				MaterialManager.StaticProperties.NativeMethodInfoPtr_ApplyToMaterial_Public_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialManager.StaticProperties>.NativeClassPtr, 100663441);
				MaterialManager.StaticProperties.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialManager.StaticProperties>.NativeClassPtr, 100663442);
			}

			// Token: 0x060001D6 RID: 470 RVA: 0x000027A0 File Offset: 0x000009A0
			public StaticProperties(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x060001D7 RID: 471 RVA: 0x00008EB8 File Offset: 0x000070B8
			// (set) Token: 0x060001D8 RID: 472 RVA: 0x00008EE0 File Offset: 0x000070E0
			public unsafe MaterialManager.BlendingMode blendingMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.StaticProperties.NativeFieldInfoPtr_blendingMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.StaticProperties.NativeFieldInfoPtr_blendingMode)) = value;
				}
			}

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x060001D9 RID: 473 RVA: 0x00008F04 File Offset: 0x00007104
			// (set) Token: 0x060001DA RID: 474 RVA: 0x00008F2C File Offset: 0x0000712C
			public unsafe MaterialManager.Noise3D noise3D
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.StaticProperties.NativeFieldInfoPtr_noise3D);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.StaticProperties.NativeFieldInfoPtr_noise3D)) = value;
				}
			}

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x060001DB RID: 475 RVA: 0x00008F50 File Offset: 0x00007150
			// (set) Token: 0x060001DC RID: 476 RVA: 0x00008F78 File Offset: 0x00007178
			public unsafe MaterialManager.DepthBlend depthBlend
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.StaticProperties.NativeFieldInfoPtr_depthBlend);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.StaticProperties.NativeFieldInfoPtr_depthBlend)) = value;
				}
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x060001DD RID: 477 RVA: 0x00008F9C File Offset: 0x0000719C
			// (set) Token: 0x060001DE RID: 478 RVA: 0x00008FC4 File Offset: 0x000071C4
			public unsafe MaterialManager.ColorGradient colorGradient
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.StaticProperties.NativeFieldInfoPtr_colorGradient);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.StaticProperties.NativeFieldInfoPtr_colorGradient)) = value;
				}
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x060001DF RID: 479 RVA: 0x00008FE8 File Offset: 0x000071E8
			// (set) Token: 0x060001E0 RID: 480 RVA: 0x00009010 File Offset: 0x00007210
			public unsafe MaterialManager.ClippingPlane clippingPlane
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.StaticProperties.NativeFieldInfoPtr_clippingPlane);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.StaticProperties.NativeFieldInfoPtr_clippingPlane)) = value;
				}
			}

			// Token: 0x04000162 RID: 354
			private static readonly IntPtr NativeFieldInfoPtr_blendingMode;

			// Token: 0x04000163 RID: 355
			private static readonly IntPtr NativeFieldInfoPtr_noise3D;

			// Token: 0x04000164 RID: 356
			private static readonly IntPtr NativeFieldInfoPtr_depthBlend;

			// Token: 0x04000165 RID: 357
			private static readonly IntPtr NativeFieldInfoPtr_colorGradient;

			// Token: 0x04000166 RID: 358
			private static readonly IntPtr NativeFieldInfoPtr_clippingPlane;

			// Token: 0x04000167 RID: 359
			private static readonly IntPtr NativeMethodInfoPtr_get_materialID_Public_get_Int32_0;

			// Token: 0x04000168 RID: 360
			private static readonly IntPtr NativeMethodInfoPtr_ApplyToMaterial_Public_Void_Material_0;

			// Token: 0x04000169 RID: 361
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000026 RID: 38
		public class MaterialsGroup : global::Il2CppSystem.Object
		{
			// Token: 0x060001E1 RID: 481 RVA: 0x00009034 File Offset: 0x00007234
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030846, XrefRangeEnd = 1030855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MaterialsGroup()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MaterialManager.MaterialsGroup>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaterialManager.MaterialsGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E2 RID: 482 RVA: 0x00009080 File Offset: 0x00007280
			// Note: this type is marked as 'beforefieldinit'.
			static MaterialsGroup()
			{
				Il2CppClassPointerStore<MaterialManager.MaterialsGroup>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MaterialManager>.NativeClassPtr, "MaterialsGroup");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaterialManager.MaterialsGroup>.NativeClassPtr);
				MaterialManager.MaterialsGroup.NativeFieldInfoPtr_materials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MaterialManager.MaterialsGroup>.NativeClassPtr, "materials");
				MaterialManager.MaterialsGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaterialManager.MaterialsGroup>.NativeClassPtr, 100663443);
			}

			// Token: 0x060001E3 RID: 483 RVA: 0x000027A0 File Offset: 0x000009A0
			public MaterialsGroup(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x060001E4 RID: 484 RVA: 0x000090D4 File Offset: 0x000072D4
			// (set) Token: 0x060001E5 RID: 485 RVA: 0x00009108 File Offset: 0x00007308
			public unsafe Il2CppReferenceArray<Material> materials
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.MaterialsGroup.NativeFieldInfoPtr_materials);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MaterialManager.MaterialsGroup.NativeFieldInfoPtr_materials), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400016A RID: 362
			private static readonly IntPtr NativeFieldInfoPtr_materials;

			// Token: 0x0400016B RID: 363
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
