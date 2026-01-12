using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering;

namespace UnityEngine.UI
{
	// Token: 0x02000074 RID: 116
	public static class StencilMaterial : Object
	{
		// Token: 0x06000862 RID: 2146 RVA: 0x0002B834 File Offset: 0x00029A34
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material Add(Material baseMat, int stencilID)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseMat);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilMaterial.NativeMethodInfoPtr_Add_Public_Static_Material_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0002B8A8 File Offset: 0x00029AA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1002595, RefRangeEnd = 1002597, XrefRangeStart = 1002591, XrefRangeEnd = 1002595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material Add(Material baseMat, int stencilID, StencilOp operation, CompareFunction compareFunction, ColorWriteMask colorWriteMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseMat);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref operation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compareFunction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorWriteMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilMaterial.NativeMethodInfoPtr_Add_Public_Static_Material_Material_Int32_StencilOp_CompareFunction_ColorWriteMask_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0002B954 File Offset: 0x00029B54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1002597, XrefRangeEnd = 1002602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogWarningWhenNotInBatchmode(string warning, Object context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(warning);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilMaterial.NativeMethodInfoPtr_LogWarningWhenNotInBatchmode_Private_Static_Void_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0002B9B8 File Offset: 0x00029BB8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1002658, RefRangeEnd = 1002664, XrefRangeStart = 1002602, XrefRangeEnd = 1002658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material Add(Material baseMat, int stencilID, StencilOp operation, CompareFunction compareFunction, ColorWriteMask colorWriteMask, int readMask, int writeMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseMat);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref operation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compareFunction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorWriteMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readMask;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilMaterial.NativeMethodInfoPtr_Add_Public_Static_Material_Material_Int32_StencilOp_CompareFunction_ColorWriteMask_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0002BA88 File Offset: 0x00029C88
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1002691, RefRangeEnd = 1002701, XrefRangeStart = 1002664, XrefRangeEnd = 1002691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Remove(Material customMat)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(customMat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilMaterial.NativeMethodInfoPtr_Remove_Public_Static_Void_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0002BAD4 File Offset: 0x00029CD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1002701, XrefRangeEnd = 1002728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearAll()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilMaterial.NativeMethodInfoPtr_ClearAll_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0002BB08 File Offset: 0x00029D08
		// Note: this type is marked as 'beforefieldinit'.
		static StencilMaterial()
		{
			Il2CppClassPointerStore<StencilMaterial>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "StencilMaterial");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StencilMaterial>.NativeClassPtr);
			StencilMaterial.NativeFieldInfoPtr_m_List = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilMaterial>.NativeClassPtr, "m_List");
			StencilMaterial.NativeMethodInfoPtr_Add_Public_Static_Material_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilMaterial>.NativeClassPtr, 100664467);
			StencilMaterial.NativeMethodInfoPtr_Add_Public_Static_Material_Material_Int32_StencilOp_CompareFunction_ColorWriteMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilMaterial>.NativeClassPtr, 100664468);
			StencilMaterial.NativeMethodInfoPtr_LogWarningWhenNotInBatchmode_Private_Static_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilMaterial>.NativeClassPtr, 100664469);
			StencilMaterial.NativeMethodInfoPtr_Add_Public_Static_Material_Material_Int32_StencilOp_CompareFunction_ColorWriteMask_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilMaterial>.NativeClassPtr, 100664470);
			StencilMaterial.NativeMethodInfoPtr_Remove_Public_Static_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilMaterial>.NativeClassPtr, 100664471);
			StencilMaterial.NativeMethodInfoPtr_ClearAll_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilMaterial>.NativeClassPtr, 100664472);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x000025B8 File Offset: 0x000007B8
		public StencilMaterial(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x0002BBC4 File Offset: 0x00029DC4
		// (set) Token: 0x0600086B RID: 2155 RVA: 0x0002BBEF File Offset: 0x00029DEF
		public unsafe static List<StencilMaterial.MatEntry> m_List
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StencilMaterial.NativeFieldInfoPtr_m_List, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StencilMaterial.MatEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StencilMaterial.NativeFieldInfoPtr_m_List, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006C4 RID: 1732
		private static readonly IntPtr NativeFieldInfoPtr_m_List;

		// Token: 0x040006C5 RID: 1733
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Material_Material_Int32_0;

		// Token: 0x040006C6 RID: 1734
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Material_Material_Int32_StencilOp_CompareFunction_ColorWriteMask_0;

		// Token: 0x040006C7 RID: 1735
		private static readonly IntPtr NativeMethodInfoPtr_LogWarningWhenNotInBatchmode_Private_Static_Void_String_Object_0;

		// Token: 0x040006C8 RID: 1736
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Material_Material_Int32_StencilOp_CompareFunction_ColorWriteMask_Int32_Int32_0;

		// Token: 0x040006C9 RID: 1737
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Static_Void_Material_0;

		// Token: 0x040006CA RID: 1738
		private static readonly IntPtr NativeMethodInfoPtr_ClearAll_Public_Static_Void_0;

		// Token: 0x02000075 RID: 117
		public class MatEntry : Object
		{
			// Token: 0x0600086C RID: 2156 RVA: 0x0002BC04 File Offset: 0x00029E04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1002590, XrefRangeEnd = 1002591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MatEntry()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilMaterial.MatEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600086D RID: 2157 RVA: 0x0002BC50 File Offset: 0x00029E50
			// Note: this type is marked as 'beforefieldinit'.
			static MatEntry()
			{
				Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StencilMaterial>.NativeClassPtr, "MatEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr);
				StencilMaterial.MatEntry.NativeFieldInfoPtr_baseMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr, "baseMat");
				StencilMaterial.MatEntry.NativeFieldInfoPtr_customMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr, "customMat");
				StencilMaterial.MatEntry.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr, "count");
				StencilMaterial.MatEntry.NativeFieldInfoPtr_stencilId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr, "stencilId");
				StencilMaterial.MatEntry.NativeFieldInfoPtr_operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr, "operation");
				StencilMaterial.MatEntry.NativeFieldInfoPtr_compareFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr, "compareFunction");
				StencilMaterial.MatEntry.NativeFieldInfoPtr_readMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr, "readMask");
				StencilMaterial.MatEntry.NativeFieldInfoPtr_writeMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr, "writeMask");
				StencilMaterial.MatEntry.NativeFieldInfoPtr_useAlphaClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr, "useAlphaClip");
				StencilMaterial.MatEntry.NativeFieldInfoPtr_colorMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr, "colorMask");
				StencilMaterial.MatEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilMaterial.MatEntry>.NativeClassPtr, 100664474);
			}

			// Token: 0x0600086E RID: 2158 RVA: 0x000025B8 File Offset: 0x000007B8
			public MatEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002D0 RID: 720
			// (get) Token: 0x0600086F RID: 2159 RVA: 0x0002BD58 File Offset: 0x00029F58
			// (set) Token: 0x06000870 RID: 2160 RVA: 0x0002BD8C File Offset: 0x00029F8C
			public unsafe Material baseMat
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_baseMat);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_baseMat), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002D1 RID: 721
			// (get) Token: 0x06000871 RID: 2161 RVA: 0x0002BDB4 File Offset: 0x00029FB4
			// (set) Token: 0x06000872 RID: 2162 RVA: 0x0002BDE8 File Offset: 0x00029FE8
			public unsafe Material customMat
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_customMat);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_customMat), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002D2 RID: 722
			// (get) Token: 0x06000873 RID: 2163 RVA: 0x0002BE10 File Offset: 0x0002A010
			// (set) Token: 0x06000874 RID: 2164 RVA: 0x0002BE38 File Offset: 0x0002A038
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x170002D3 RID: 723
			// (get) Token: 0x06000875 RID: 2165 RVA: 0x0002BE5C File Offset: 0x0002A05C
			// (set) Token: 0x06000876 RID: 2166 RVA: 0x0002BE84 File Offset: 0x0002A084
			public unsafe int stencilId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_stencilId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_stencilId)) = value;
				}
			}

			// Token: 0x170002D4 RID: 724
			// (get) Token: 0x06000877 RID: 2167 RVA: 0x0002BEA8 File Offset: 0x0002A0A8
			// (set) Token: 0x06000878 RID: 2168 RVA: 0x0002BED0 File Offset: 0x0002A0D0
			public unsafe StencilOp operation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_operation);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_operation)) = value;
				}
			}

			// Token: 0x170002D5 RID: 725
			// (get) Token: 0x06000879 RID: 2169 RVA: 0x0002BEF4 File Offset: 0x0002A0F4
			// (set) Token: 0x0600087A RID: 2170 RVA: 0x0002BF1C File Offset: 0x0002A11C
			public unsafe CompareFunction compareFunction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_compareFunction);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_compareFunction)) = value;
				}
			}

			// Token: 0x170002D6 RID: 726
			// (get) Token: 0x0600087B RID: 2171 RVA: 0x0002BF40 File Offset: 0x0002A140
			// (set) Token: 0x0600087C RID: 2172 RVA: 0x0002BF68 File Offset: 0x0002A168
			public unsafe int readMask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_readMask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_readMask)) = value;
				}
			}

			// Token: 0x170002D7 RID: 727
			// (get) Token: 0x0600087D RID: 2173 RVA: 0x0002BF8C File Offset: 0x0002A18C
			// (set) Token: 0x0600087E RID: 2174 RVA: 0x0002BFB4 File Offset: 0x0002A1B4
			public unsafe int writeMask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_writeMask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_writeMask)) = value;
				}
			}

			// Token: 0x170002D8 RID: 728
			// (get) Token: 0x0600087F RID: 2175 RVA: 0x0002BFD8 File Offset: 0x0002A1D8
			// (set) Token: 0x06000880 RID: 2176 RVA: 0x0002C000 File Offset: 0x0002A200
			public unsafe bool useAlphaClip
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_useAlphaClip);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_useAlphaClip)) = value;
				}
			}

			// Token: 0x170002D9 RID: 729
			// (get) Token: 0x06000881 RID: 2177 RVA: 0x0002C024 File Offset: 0x0002A224
			// (set) Token: 0x06000882 RID: 2178 RVA: 0x0002C04C File Offset: 0x0002A24C
			public unsafe ColorWriteMask colorMask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_colorMask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilMaterial.MatEntry.NativeFieldInfoPtr_colorMask)) = value;
				}
			}

			// Token: 0x040006CB RID: 1739
			private static readonly IntPtr NativeFieldInfoPtr_baseMat;

			// Token: 0x040006CC RID: 1740
			private static readonly IntPtr NativeFieldInfoPtr_customMat;

			// Token: 0x040006CD RID: 1741
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x040006CE RID: 1742
			private static readonly IntPtr NativeFieldInfoPtr_stencilId;

			// Token: 0x040006CF RID: 1743
			private static readonly IntPtr NativeFieldInfoPtr_operation;

			// Token: 0x040006D0 RID: 1744
			private static readonly IntPtr NativeFieldInfoPtr_compareFunction;

			// Token: 0x040006D1 RID: 1745
			private static readonly IntPtr NativeFieldInfoPtr_readMask;

			// Token: 0x040006D2 RID: 1746
			private static readonly IntPtr NativeFieldInfoPtr_writeMask;

			// Token: 0x040006D3 RID: 1747
			private static readonly IntPtr NativeFieldInfoPtr_useAlphaClip;

			// Token: 0x040006D4 RID: 1748
			private static readonly IntPtr NativeFieldInfoPtr_colorMask;

			// Token: 0x040006D5 RID: 1749
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
