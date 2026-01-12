using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000C1 RID: 193
	public class DecalEntityIndexer : Object
	{
		// Token: 0x06000B68 RID: 2920 RVA: 0x00035230 File Offset: 0x00033430
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 729779, RefRangeEnd = 729781, XrefRangeStart = 729775, XrefRangeEnd = 729779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid(DecalEntity decalEntity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref decalEntity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityIndexer.NativeMethodInfoPtr_IsValid_Public_Boolean_DecalEntity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00035294 File Offset: 0x00033494
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729789, RefRangeEnd = 729790, XrefRangeStart = 729781, XrefRangeEnd = 729789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalEntity CreateDecalEntity(int arrayIndex, int chunkIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref arrayIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chunkIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityIndexer.NativeMethodInfoPtr_CreateDecalEntity_Public_DecalEntity_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0003530C File Offset: 0x0003350C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729799, RefRangeEnd = 729800, XrefRangeStart = 729790, XrefRangeEnd = 729799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyDecalEntity(DecalEntity decalEntity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref decalEntity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityIndexer.NativeMethodInfoPtr_DestroyDecalEntity_Public_Void_DecalEntity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00035360 File Offset: 0x00033560
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 729803, RefRangeEnd = 729805, XrefRangeStart = 729800, XrefRangeEnd = 729803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalEntityIndexer.DecalEntityItem GetItem(DecalEntity decalEntity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref decalEntity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityIndexer.NativeMethodInfoPtr_GetItem_Public_DecalEntityItem_DecalEntity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x000353C4 File Offset: 0x000335C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729811, RefRangeEnd = 729812, XrefRangeStart = 729805, XrefRangeEnd = 729811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateIndex(DecalEntity decalEntity, int newArrayIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref decalEntity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newArrayIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityIndexer.NativeMethodInfoPtr_UpdateIndex_Public_Void_DecalEntity_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0003542C File Offset: 0x0003362C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729825, RefRangeEnd = 729826, XrefRangeStart = 729812, XrefRangeEnd = 729825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemapChunkIndices(List<int> remaper)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(remaper);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityIndexer.NativeMethodInfoPtr_RemapChunkIndices_Public_Void_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00035488 File Offset: 0x00033688
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729831, RefRangeEnd = 729832, XrefRangeStart = 729826, XrefRangeEnd = 729831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityIndexer.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x000354CC File Offset: 0x000336CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729848, RefRangeEnd = 729849, XrefRangeStart = 729832, XrefRangeEnd = 729848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalEntityIndexer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityIndexer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x00035518 File Offset: 0x00033718
		// Note: this type is marked as 'beforefieldinit'.
		static DecalEntityIndexer()
		{
			Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalEntityIndexer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr);
			DecalEntityIndexer.NativeFieldInfoPtr_m_Entities = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr, "m_Entities");
			DecalEntityIndexer.NativeFieldInfoPtr_m_FreeIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr, "m_FreeIndices");
			DecalEntityIndexer.NativeMethodInfoPtr_IsValid_Public_Boolean_DecalEntity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr, 100664470);
			DecalEntityIndexer.NativeMethodInfoPtr_CreateDecalEntity_Public_DecalEntity_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr, 100664471);
			DecalEntityIndexer.NativeMethodInfoPtr_DestroyDecalEntity_Public_Void_DecalEntity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr, 100664472);
			DecalEntityIndexer.NativeMethodInfoPtr_GetItem_Public_DecalEntityItem_DecalEntity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr, 100664473);
			DecalEntityIndexer.NativeMethodInfoPtr_UpdateIndex_Public_Void_DecalEntity_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr, 100664474);
			DecalEntityIndexer.NativeMethodInfoPtr_RemapChunkIndices_Public_Void_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr, 100664475);
			DecalEntityIndexer.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr, 100664476);
			DecalEntityIndexer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr, 100664477);
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DecalEntityIndexer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00035610 File Offset: 0x00033810
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x00035644 File Offset: 0x00033844
		public unsafe List<DecalEntityIndexer.DecalEntityItem> m_Entities
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityIndexer.NativeFieldInfoPtr_m_Entities);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DecalEntityIndexer.DecalEntityItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityIndexer.NativeFieldInfoPtr_m_Entities), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x0003566C File Offset: 0x0003386C
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x000356A0 File Offset: 0x000338A0
		public unsafe Queue<int> m_FreeIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityIndexer.NativeFieldInfoPtr_m_FreeIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityIndexer.NativeFieldInfoPtr_m_FreeIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000865 RID: 2149
		private static readonly IntPtr NativeFieldInfoPtr_m_Entities;

		// Token: 0x04000866 RID: 2150
		private static readonly IntPtr NativeFieldInfoPtr_m_FreeIndices;

		// Token: 0x04000867 RID: 2151
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_DecalEntity_0;

		// Token: 0x04000868 RID: 2152
		private static readonly IntPtr NativeMethodInfoPtr_CreateDecalEntity_Public_DecalEntity_Int32_Int32_0;

		// Token: 0x04000869 RID: 2153
		private static readonly IntPtr NativeMethodInfoPtr_DestroyDecalEntity_Public_Void_DecalEntity_0;

		// Token: 0x0400086A RID: 2154
		private static readonly IntPtr NativeMethodInfoPtr_GetItem_Public_DecalEntityItem_DecalEntity_0;

		// Token: 0x0400086B RID: 2155
		private static readonly IntPtr NativeMethodInfoPtr_UpdateIndex_Public_Void_DecalEntity_Int32_0;

		// Token: 0x0400086C RID: 2156
		private static readonly IntPtr NativeMethodInfoPtr_RemapChunkIndices_Public_Void_List_1_Int32_0;

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000C2 RID: 194
		[StructLayout(2)]
		public struct DecalEntityItem
		{
			// Token: 0x06000B76 RID: 2934 RVA: 0x000356C8 File Offset: 0x000338C8
			// Note: this type is marked as 'beforefieldinit'.
			static DecalEntityItem()
			{
				Il2CppClassPointerStore<DecalEntityIndexer.DecalEntityItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecalEntityIndexer>.NativeClassPtr, "DecalEntityItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalEntityIndexer.DecalEntityItem>.NativeClassPtr);
				DecalEntityIndexer.DecalEntityItem.NativeFieldInfoPtr_chunkIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityIndexer.DecalEntityItem>.NativeClassPtr, "chunkIndex");
				DecalEntityIndexer.DecalEntityItem.NativeFieldInfoPtr_arrayIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityIndexer.DecalEntityItem>.NativeClassPtr, "arrayIndex");
				DecalEntityIndexer.DecalEntityItem.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityIndexer.DecalEntityItem>.NativeClassPtr, "version");
			}

			// Token: 0x06000B77 RID: 2935 RVA: 0x0003572F File Offset: 0x0003392F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DecalEntityIndexer.DecalEntityItem>.NativeClassPtr, ref this));
			}

			// Token: 0x0400086F RID: 2159
			private static readonly IntPtr NativeFieldInfoPtr_chunkIndex;

			// Token: 0x04000870 RID: 2160
			private static readonly IntPtr NativeFieldInfoPtr_arrayIndex;

			// Token: 0x04000871 RID: 2161
			private static readonly IntPtr NativeFieldInfoPtr_version;

			// Token: 0x04000872 RID: 2162
			[FieldOffset(0)]
			public int chunkIndex;

			// Token: 0x04000873 RID: 2163
			[FieldOffset(4)]
			public int arrayIndex;

			// Token: 0x04000874 RID: 2164
			[FieldOffset(8)]
			public int version;
		}
	}
}
