using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace TMPro
{
	// Token: 0x020000A3 RID: 163
	[Serializable]
	public class TMP_TextInfo : global::Il2CppSystem.Object
	{
		// Token: 0x06000F37 RID: 3895 RVA: 0x000460B4 File Offset: 0x000442B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920026, XrefRangeEnd = 920051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_TextInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00046100 File Offset: 0x00044300
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 920076, RefRangeEnd = 920078, XrefRangeStart = 920051, XrefRangeEnd = 920076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_TextInfo(int characterCount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref characterCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x00046160 File Offset: 0x00044360
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 920105, RefRangeEnd = 920107, XrefRangeStart = 920078, XrefRangeEnd = 920105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_TextInfo(TMP_Text textComponent)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textComponent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr__ctor_Public_Void_TMP_Text_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x000461C4 File Offset: 0x000443C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 920108, RefRangeEnd = 920111, XrefRangeStart = 920107, XrefRangeEnd = 920108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00046208 File Offset: 0x00044408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920111, XrefRangeEnd = 920135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearAllData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr_ClearAllData_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0004624C File Offset: 0x0004444C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 920140, RefRangeEnd = 920141, XrefRangeStart = 920135, XrefRangeEnd = 920140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearMeshInfo(bool updateMesh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref updateMesh;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr_ClearMeshInfo_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x000462A0 File Offset: 0x000444A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920141, XrefRangeEnd = 920146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearAllMeshInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr_ClearAllMeshInfo_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x000462E4 File Offset: 0x000444E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 920151, RefRangeEnd = 920152, XrefRangeStart = 920146, XrefRangeEnd = 920151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetVertexLayout(bool isVolumetric)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isVolumetric;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr_ResetVertexLayout_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00046338 File Offset: 0x00044538
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920152, XrefRangeEnd = 920157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearUnusedVertices(Il2CppReferenceArray<MaterialReference> materials)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(materials);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_Il2CppReferenceArray_1_MaterialReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00046394 File Offset: 0x00044594
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 920168, RefRangeEnd = 920170, XrefRangeStart = 920157, XrefRangeEnd = 920168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearLineInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr_ClearLineInfo_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x000463D8 File Offset: 0x000445D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 920174, RefRangeEnd = 920176, XrefRangeStart = 920170, XrefRangeEnd = 920174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearPageInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr_ClearPageInfo_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x0004641C File Offset: 0x0004461C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 920176, XrefRangeEnd = 920213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<TMP_MeshInfo> CopyMeshInfoVertexData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.NativeMethodInfoPtr_CopyMeshInfoVertexData_Public_Il2CppReferenceArray_1_TMP_MeshInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TMP_MeshInfo>>(intPtr3) : null;
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00046474 File Offset: 0x00044674
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 920215, RefRangeEnd = 920222, XrefRangeStart = 920213, XrefRangeEnd = 920215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Resize<T>(ref Il2CppArrayBase<T> array, int size)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(array);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.MethodInfoStoreGeneric_Resize_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			array = ((intPtr4 == 0) ? null : new Il2CppArrayBase(intPtr4));
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x000464F4 File Offset: 0x000446F4
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 920224, RefRangeEnd = 920242, XrefRangeStart = 920222, XrefRangeEnd = 920224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Resize<T>(ref Il2CppArrayBase<T> array, int size, bool isBlockAllocated)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(array);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBlockAllocated;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TMP_TextInfo.MethodInfoStoreGeneric_Resize_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			array = ((intPtr4 == 0) ? null : new Il2CppArrayBase(intPtr4));
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00046584 File Offset: 0x00044784
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_TextInfo()
		{
			Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_TextInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr);
			TMP_TextInfo.NativeFieldInfoPtr_k_InfinityVectorPositive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "k_InfinityVectorPositive");
			TMP_TextInfo.NativeFieldInfoPtr_k_InfinityVectorNegative = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "k_InfinityVectorNegative");
			TMP_TextInfo.NativeFieldInfoPtr_textComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "textComponent");
			TMP_TextInfo.NativeFieldInfoPtr_characterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "characterCount");
			TMP_TextInfo.NativeFieldInfoPtr_spriteCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "spriteCount");
			TMP_TextInfo.NativeFieldInfoPtr_spaceCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "spaceCount");
			TMP_TextInfo.NativeFieldInfoPtr_wordCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "wordCount");
			TMP_TextInfo.NativeFieldInfoPtr_linkCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "linkCount");
			TMP_TextInfo.NativeFieldInfoPtr_lineCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "lineCount");
			TMP_TextInfo.NativeFieldInfoPtr_pageCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "pageCount");
			TMP_TextInfo.NativeFieldInfoPtr_materialCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "materialCount");
			TMP_TextInfo.NativeFieldInfoPtr_characterInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "characterInfo");
			TMP_TextInfo.NativeFieldInfoPtr_wordInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "wordInfo");
			TMP_TextInfo.NativeFieldInfoPtr_linkInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "linkInfo");
			TMP_TextInfo.NativeFieldInfoPtr_lineInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "lineInfo");
			TMP_TextInfo.NativeFieldInfoPtr_pageInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "pageInfo");
			TMP_TextInfo.NativeFieldInfoPtr_meshInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "meshInfo");
			TMP_TextInfo.NativeFieldInfoPtr_m_CachedMeshInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, "m_CachedMeshInfo");
			TMP_TextInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664808);
			TMP_TextInfo.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664809);
			TMP_TextInfo.NativeMethodInfoPtr__ctor_Public_Void_TMP_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664810);
			TMP_TextInfo.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664811);
			TMP_TextInfo.NativeMethodInfoPtr_ClearAllData_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664812);
			TMP_TextInfo.NativeMethodInfoPtr_ClearMeshInfo_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664813);
			TMP_TextInfo.NativeMethodInfoPtr_ClearAllMeshInfo_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664814);
			TMP_TextInfo.NativeMethodInfoPtr_ResetVertexLayout_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664815);
			TMP_TextInfo.NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_Il2CppReferenceArray_1_MaterialReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664816);
			TMP_TextInfo.NativeMethodInfoPtr_ClearLineInfo_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664817);
			TMP_TextInfo.NativeMethodInfoPtr_ClearPageInfo_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664818);
			TMP_TextInfo.NativeMethodInfoPtr_CopyMeshInfoVertexData_Public_Il2CppReferenceArray_1_TMP_MeshInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664819);
			TMP_TextInfo.NativeMethodInfoPtr_Resize_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664820);
			TMP_TextInfo.NativeMethodInfoPtr_Resize_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr, 100664821);
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_TextInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x00046834 File Offset: 0x00044A34
		// (set) Token: 0x06000F48 RID: 3912 RVA: 0x00046852 File Offset: 0x00044A52
		public unsafe static Vector2 k_InfinityVectorPositive
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(TMP_TextInfo.NativeFieldInfoPtr_k_InfinityVectorPositive, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_TextInfo.NativeFieldInfoPtr_k_InfinityVectorPositive, (void*)(&value));
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x00046864 File Offset: 0x00044A64
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x00046882 File Offset: 0x00044A82
		public unsafe static Vector2 k_InfinityVectorNegative
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(TMP_TextInfo.NativeFieldInfoPtr_k_InfinityVectorNegative, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_TextInfo.NativeFieldInfoPtr_k_InfinityVectorNegative, (void*)(&value));
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x00046894 File Offset: 0x00044A94
		// (set) Token: 0x06000F4C RID: 3916 RVA: 0x000468C8 File Offset: 0x00044AC8
		public unsafe TMP_Text textComponent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_textComponent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_textComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x000468F0 File Offset: 0x00044AF0
		// (set) Token: 0x06000F4E RID: 3918 RVA: 0x00046918 File Offset: 0x00044B18
		public unsafe int characterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_characterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_characterCount)) = value;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x0004693C File Offset: 0x00044B3C
		// (set) Token: 0x06000F50 RID: 3920 RVA: 0x00046964 File Offset: 0x00044B64
		public unsafe int spriteCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_spriteCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_spriteCount)) = value;
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x00046988 File Offset: 0x00044B88
		// (set) Token: 0x06000F52 RID: 3922 RVA: 0x000469B0 File Offset: 0x00044BB0
		public unsafe int spaceCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_spaceCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_spaceCount)) = value;
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x000469D4 File Offset: 0x00044BD4
		// (set) Token: 0x06000F54 RID: 3924 RVA: 0x000469FC File Offset: 0x00044BFC
		public unsafe int wordCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_wordCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_wordCount)) = value;
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x00046A20 File Offset: 0x00044C20
		// (set) Token: 0x06000F56 RID: 3926 RVA: 0x00046A48 File Offset: 0x00044C48
		public unsafe int linkCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_linkCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_linkCount)) = value;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x00046A6C File Offset: 0x00044C6C
		// (set) Token: 0x06000F58 RID: 3928 RVA: 0x00046A94 File Offset: 0x00044C94
		public unsafe int lineCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_lineCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_lineCount)) = value;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x00046AB8 File Offset: 0x00044CB8
		// (set) Token: 0x06000F5A RID: 3930 RVA: 0x00046AE0 File Offset: 0x00044CE0
		public unsafe int pageCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_pageCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_pageCount)) = value;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x00046B04 File Offset: 0x00044D04
		// (set) Token: 0x06000F5C RID: 3932 RVA: 0x00046B2C File Offset: 0x00044D2C
		public unsafe int materialCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_materialCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_materialCount)) = value;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x00046B50 File Offset: 0x00044D50
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x00046B84 File Offset: 0x00044D84
		public unsafe Il2CppReferenceArray<TMP_CharacterInfo> characterInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_characterInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TMP_CharacterInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_characterInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x00046BAC File Offset: 0x00044DAC
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x00046BE0 File Offset: 0x00044DE0
		public unsafe Il2CppReferenceArray<TMP_WordInfo> wordInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_wordInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TMP_WordInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_wordInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x00046C08 File Offset: 0x00044E08
		// (set) Token: 0x06000F62 RID: 3938 RVA: 0x00046C3C File Offset: 0x00044E3C
		public unsafe Il2CppReferenceArray<TMP_LinkInfo> linkInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_linkInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TMP_LinkInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_linkInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x00046C64 File Offset: 0x00044E64
		// (set) Token: 0x06000F64 RID: 3940 RVA: 0x00046C98 File Offset: 0x00044E98
		public unsafe Il2CppStructArray<TMP_LineInfo> lineInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_lineInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<TMP_LineInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_lineInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x00046CC0 File Offset: 0x00044EC0
		// (set) Token: 0x06000F66 RID: 3942 RVA: 0x00046CF4 File Offset: 0x00044EF4
		public unsafe Il2CppStructArray<TMP_PageInfo> pageInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_pageInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<TMP_PageInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_pageInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x00046D1C File Offset: 0x00044F1C
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x00046D50 File Offset: 0x00044F50
		public unsafe Il2CppReferenceArray<TMP_MeshInfo> meshInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_meshInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TMP_MeshInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_meshInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x00046D78 File Offset: 0x00044F78
		// (set) Token: 0x06000F6A RID: 3946 RVA: 0x00046DAC File Offset: 0x00044FAC
		public unsafe Il2CppReferenceArray<TMP_MeshInfo> m_CachedMeshInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_m_CachedMeshInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TMP_MeshInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_TextInfo.NativeFieldInfoPtr_m_CachedMeshInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000BE5 RID: 3045
		private static readonly IntPtr NativeFieldInfoPtr_k_InfinityVectorPositive;

		// Token: 0x04000BE6 RID: 3046
		private static readonly IntPtr NativeFieldInfoPtr_k_InfinityVectorNegative;

		// Token: 0x04000BE7 RID: 3047
		private static readonly IntPtr NativeFieldInfoPtr_textComponent;

		// Token: 0x04000BE8 RID: 3048
		private static readonly IntPtr NativeFieldInfoPtr_characterCount;

		// Token: 0x04000BE9 RID: 3049
		private static readonly IntPtr NativeFieldInfoPtr_spriteCount;

		// Token: 0x04000BEA RID: 3050
		private static readonly IntPtr NativeFieldInfoPtr_spaceCount;

		// Token: 0x04000BEB RID: 3051
		private static readonly IntPtr NativeFieldInfoPtr_wordCount;

		// Token: 0x04000BEC RID: 3052
		private static readonly IntPtr NativeFieldInfoPtr_linkCount;

		// Token: 0x04000BED RID: 3053
		private static readonly IntPtr NativeFieldInfoPtr_lineCount;

		// Token: 0x04000BEE RID: 3054
		private static readonly IntPtr NativeFieldInfoPtr_pageCount;

		// Token: 0x04000BEF RID: 3055
		private static readonly IntPtr NativeFieldInfoPtr_materialCount;

		// Token: 0x04000BF0 RID: 3056
		private static readonly IntPtr NativeFieldInfoPtr_characterInfo;

		// Token: 0x04000BF1 RID: 3057
		private static readonly IntPtr NativeFieldInfoPtr_wordInfo;

		// Token: 0x04000BF2 RID: 3058
		private static readonly IntPtr NativeFieldInfoPtr_linkInfo;

		// Token: 0x04000BF3 RID: 3059
		private static readonly IntPtr NativeFieldInfoPtr_lineInfo;

		// Token: 0x04000BF4 RID: 3060
		private static readonly IntPtr NativeFieldInfoPtr_pageInfo;

		// Token: 0x04000BF5 RID: 3061
		private static readonly IntPtr NativeFieldInfoPtr_meshInfo;

		// Token: 0x04000BF6 RID: 3062
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedMeshInfo;

		// Token: 0x04000BF7 RID: 3063
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000BF8 RID: 3064
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x04000BF9 RID: 3065
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TMP_Text_0;

		// Token: 0x04000BFA RID: 3066
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000BFB RID: 3067
		private static readonly IntPtr NativeMethodInfoPtr_ClearAllData_Internal_Void_0;

		// Token: 0x04000BFC RID: 3068
		private static readonly IntPtr NativeMethodInfoPtr_ClearMeshInfo_Public_Void_Boolean_0;

		// Token: 0x04000BFD RID: 3069
		private static readonly IntPtr NativeMethodInfoPtr_ClearAllMeshInfo_Public_Void_0;

		// Token: 0x04000BFE RID: 3070
		private static readonly IntPtr NativeMethodInfoPtr_ResetVertexLayout_Public_Void_Boolean_0;

		// Token: 0x04000BFF RID: 3071
		private static readonly IntPtr NativeMethodInfoPtr_ClearUnusedVertices_Public_Void_Il2CppReferenceArray_1_MaterialReference_0;

		// Token: 0x04000C00 RID: 3072
		private static readonly IntPtr NativeMethodInfoPtr_ClearLineInfo_Public_Void_0;

		// Token: 0x04000C01 RID: 3073
		private static readonly IntPtr NativeMethodInfoPtr_ClearPageInfo_Internal_Void_0;

		// Token: 0x04000C02 RID: 3074
		private static readonly IntPtr NativeMethodInfoPtr_CopyMeshInfoVertexData_Public_Il2CppReferenceArray_1_TMP_MeshInfo_0;

		// Token: 0x04000C03 RID: 3075
		private static readonly IntPtr NativeMethodInfoPtr_Resize_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x04000C04 RID: 3076
		private static readonly IntPtr NativeMethodInfoPtr_Resize_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_Boolean_0;

		// Token: 0x020000A4 RID: 164
		private sealed class MethodInfoStoreGeneric_Resize_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_0<T>
		{
			// Token: 0x04000C05 RID: 3077
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TMP_TextInfo.NativeMethodInfoPtr_Resize_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_0, Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000A5 RID: 165
		private sealed class MethodInfoStoreGeneric_Resize_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_Boolean_0<T>
		{
			// Token: 0x04000C06 RID: 3078
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TMP_TextInfo.NativeMethodInfoPtr_Resize_Public_Static_Void_byref_Il2CppArrayBase_1_T_Int32_Boolean_0, Il2CppClassPointerStore<TMP_TextInfo>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
