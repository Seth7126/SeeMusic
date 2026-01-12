using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.TextCore.LowLevel;

namespace UnityEngine.TextCore
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public sealed class FaceInfo : ValueType
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000054 RID: 84 RVA: 0x000038CD File Offset: 0x00001ACD
		public unsafe int faceIndex
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_faceIndex_Internal_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_FaceIndex = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020A8 File Offset: 0x000002A8
		// (set) Token: 0x06000003 RID: 3 RVA: 0x000020F8 File Offset: 0x000002F8
		public unsafe string familyName
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 631516, RefRangeEnd = 631531, XrefRangeStart = 631516, XrefRangeEnd = 631531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_familyName_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 71315, RefRangeEnd = 71316, XrefRangeStart = 71315, XrefRangeEnd = 71316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_familyName_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002158 File Offset: 0x00000358
		// (set) Token: 0x06000005 RID: 5 RVA: 0x000021A8 File Offset: 0x000003A8
		public unsafe string styleName
		{
			[CallerCount(169)]
			[CachedScanResults(RefRangeStart = 621782, RefRangeEnd = 621951, XrefRangeStart = 621782, XrefRangeEnd = 621951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_styleName_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_styleName_Public_set_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002208 File Offset: 0x00000408
		// (set) Token: 0x06000007 RID: 7 RVA: 0x00002260 File Offset: 0x00000460
		public unsafe int pointSize
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 623728, RefRangeEnd = 623783, XrefRangeStart = 623728, XrefRangeEnd = 623783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_pointSize_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_pointSize_Public_set_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000022BC File Offset: 0x000004BC
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002314 File Offset: 0x00000514
		public unsafe float scale
		{
			[CallerCount(43)]
			[CachedScanResults(RefRangeStart = 1167611, RefRangeEnd = 1167654, XrefRangeStart = 1167611, XrefRangeEnd = 1167611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_scale_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 936963, RefRangeEnd = 936970, XrefRangeStart = 936963, XrefRangeEnd = 936970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002370 File Offset: 0x00000570
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000023C8 File Offset: 0x000005C8
		public unsafe float lineHeight
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 837224, RefRangeEnd = 837230, XrefRangeStart = 837224, XrefRangeEnd = 837230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_lineHeight_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 727815, RefRangeEnd = 727816, XrefRangeStart = 727815, XrefRangeEnd = 727816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_lineHeight_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002424 File Offset: 0x00000624
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000247C File Offset: 0x0000067C
		public unsafe float ascentLine
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 1167654, RefRangeEnd = 1167677, XrefRangeStart = 1167654, XrefRangeEnd = 1167654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_ascentLine_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 727816, RefRangeEnd = 727817, XrefRangeStart = 727816, XrefRangeEnd = 727817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_ascentLine_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000024D8 File Offset: 0x000006D8
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002530 File Offset: 0x00000730
		public unsafe float capLine
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 1043758, RefRangeEnd = 1043772, XrefRangeStart = 1043758, XrefRangeEnd = 1043772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_capLine_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 652552, RefRangeEnd = 652555, XrefRangeStart = 652552, XrefRangeEnd = 652555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_capLine_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000258C File Offset: 0x0000078C
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000025E4 File Offset: 0x000007E4
		public unsafe float meanLine
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1167677, RefRangeEnd = 1167681, XrefRangeStart = 1167677, XrefRangeEnd = 1167677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_meanLine_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 634537, RefRangeEnd = 634540, XrefRangeStart = 634537, XrefRangeEnd = 634540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_meanLine_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002640 File Offset: 0x00000840
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002698 File Offset: 0x00000898
		public unsafe float baseline
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 997596, RefRangeEnd = 997606, XrefRangeStart = 997596, XrefRangeEnd = 997606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_baseline_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 485545, RefRangeEnd = 485546, XrefRangeStart = 485545, XrefRangeEnd = 485546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_baseline_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000026F4 File Offset: 0x000008F4
		// (set) Token: 0x06000015 RID: 21 RVA: 0x0000274C File Offset: 0x0000094C
		public unsafe float descentLine
		{
			[CallerCount(33)]
			[CachedScanResults(RefRangeStart = 997608, RefRangeEnd = 997641, XrefRangeStart = 997608, XrefRangeEnd = 997641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_descentLine_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 485537, RefRangeEnd = 485542, XrefRangeStart = 485537, XrefRangeEnd = 485542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_descentLine_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000027A8 File Offset: 0x000009A8
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002800 File Offset: 0x00000A00
		public unsafe float superscriptOffset
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 997606, RefRangeEnd = 997608, XrefRangeStart = 997606, XrefRangeEnd = 997608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_superscriptOffset_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 485546, RefRangeEnd = 485547, XrefRangeStart = 485546, XrefRangeEnd = 485547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_superscriptOffset_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000285C File Offset: 0x00000A5C
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000028B4 File Offset: 0x00000AB4
		public unsafe float superscriptSize
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 997641, RefRangeEnd = 997643, XrefRangeStart = 997641, XrefRangeEnd = 997643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_superscriptSize_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 394899, RefRangeEnd = 394900, XrefRangeStart = 394899, XrefRangeEnd = 394900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_superscriptSize_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002910 File Offset: 0x00000B10
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002968 File Offset: 0x00000B68
		public unsafe float subscriptOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_subscriptOffset_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 652555, RefRangeEnd = 652556, XrefRangeStart = 652555, XrefRangeEnd = 652556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_subscriptOffset_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000029C4 File Offset: 0x00000BC4
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002A1C File Offset: 0x00000C1C
		public unsafe float subscriptSize
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 997643, RefRangeEnd = 997647, XrefRangeStart = 997643, XrefRangeEnd = 997647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_subscriptSize_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1055751, RefRangeEnd = 1055752, XrefRangeStart = 1055751, XrefRangeEnd = 1055752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_subscriptSize_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002A78 File Offset: 0x00000C78
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002AD0 File Offset: 0x00000CD0
		public unsafe float underlineOffset
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1167681, RefRangeEnd = 1167684, XrefRangeStart = 1167681, XrefRangeEnd = 1167681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_underlineOffset_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 916138, RefRangeEnd = 916139, XrefRangeStart = 916138, XrefRangeEnd = 916139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_underlineOffset_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002B2C File Offset: 0x00000D2C
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002B84 File Offset: 0x00000D84
		public unsafe float underlineThickness
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1167684, RefRangeEnd = 1167686, XrefRangeStart = 1167684, XrefRangeEnd = 1167684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_underlineThickness_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 987989, RefRangeEnd = 987990, XrefRangeStart = 987989, XrefRangeEnd = 987990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_underlineThickness_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002BE0 File Offset: 0x00000DE0
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002C38 File Offset: 0x00000E38
		public unsafe float strikethroughOffset
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1167686, RefRangeEnd = 1167691, XrefRangeStart = 1167686, XrefRangeEnd = 1167686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_strikethroughOffset_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 987990, RefRangeEnd = 987993, XrefRangeStart = 987990, XrefRangeEnd = 987993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_strikethroughOffset_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000038FC File Offset: 0x00001AFC
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002C94 File Offset: 0x00000E94
		public unsafe float strikethroughThickness
		{
			get
			{
				return this.m_StrikethroughThickness;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 674801, RefRangeEnd = 674802, XrefRangeStart = 674801, XrefRangeEnd = 674802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_strikethroughThickness_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002CF0 File Offset: 0x00000EF0
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002D48 File Offset: 0x00000F48
		public unsafe float tabWidth
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1167691, RefRangeEnd = 1167697, XrefRangeStart = 1167691, XrefRangeEnd = 1167691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_get_tabWidth_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1004515, RefRangeEnd = 1004516, XrefRangeStart = 1004515, XrefRangeEnd = 1004516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FaceInfo.NativeMethodInfoPtr_set_tabWidth_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002DA4 File Offset: 0x00000FA4
		// Note: this type is marked as 'beforefieldinit'.
		static FaceInfo()
		{
			Il2CppClassPointerStore<FaceInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreFontEngineModule.dll", "UnityEngine.TextCore", "FaceInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr);
			FaceInfo.NativeFieldInfoPtr_m_FaceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_FaceIndex");
			FaceInfo.NativeFieldInfoPtr_m_FamilyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_FamilyName");
			FaceInfo.NativeFieldInfoPtr_m_StyleName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_StyleName");
			FaceInfo.NativeFieldInfoPtr_m_PointSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_PointSize");
			FaceInfo.NativeFieldInfoPtr_m_Scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_Scale");
			FaceInfo.NativeFieldInfoPtr_m_UnitsPerEM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_UnitsPerEM");
			FaceInfo.NativeFieldInfoPtr_m_LineHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_LineHeight");
			FaceInfo.NativeFieldInfoPtr_m_AscentLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_AscentLine");
			FaceInfo.NativeFieldInfoPtr_m_CapLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_CapLine");
			FaceInfo.NativeFieldInfoPtr_m_MeanLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_MeanLine");
			FaceInfo.NativeFieldInfoPtr_m_Baseline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_Baseline");
			FaceInfo.NativeFieldInfoPtr_m_DescentLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_DescentLine");
			FaceInfo.NativeFieldInfoPtr_m_SuperscriptOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_SuperscriptOffset");
			FaceInfo.NativeFieldInfoPtr_m_SuperscriptSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_SuperscriptSize");
			FaceInfo.NativeFieldInfoPtr_m_SubscriptOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_SubscriptOffset");
			FaceInfo.NativeFieldInfoPtr_m_SubscriptSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_SubscriptSize");
			FaceInfo.NativeFieldInfoPtr_m_UnderlineOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_UnderlineOffset");
			FaceInfo.NativeFieldInfoPtr_m_UnderlineThickness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_UnderlineThickness");
			FaceInfo.NativeFieldInfoPtr_m_StrikethroughOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_StrikethroughOffset");
			FaceInfo.NativeFieldInfoPtr_m_StrikethroughThickness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_StrikethroughThickness");
			FaceInfo.NativeFieldInfoPtr_m_TabWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, "m_TabWidth");
			FaceInfo.NativeMethodInfoPtr_get_faceIndex_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663297);
			FaceInfo.NativeMethodInfoPtr_get_familyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663298);
			FaceInfo.NativeMethodInfoPtr_set_familyName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663299);
			FaceInfo.NativeMethodInfoPtr_get_styleName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663300);
			FaceInfo.NativeMethodInfoPtr_set_styleName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663301);
			FaceInfo.NativeMethodInfoPtr_get_pointSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663302);
			FaceInfo.NativeMethodInfoPtr_set_pointSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663303);
			FaceInfo.NativeMethodInfoPtr_get_scale_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663304);
			FaceInfo.NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663305);
			FaceInfo.NativeMethodInfoPtr_get_lineHeight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663306);
			FaceInfo.NativeMethodInfoPtr_set_lineHeight_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663307);
			FaceInfo.NativeMethodInfoPtr_get_ascentLine_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663308);
			FaceInfo.NativeMethodInfoPtr_set_ascentLine_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663309);
			FaceInfo.NativeMethodInfoPtr_get_capLine_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663310);
			FaceInfo.NativeMethodInfoPtr_set_capLine_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663311);
			FaceInfo.NativeMethodInfoPtr_get_meanLine_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663312);
			FaceInfo.NativeMethodInfoPtr_set_meanLine_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663313);
			FaceInfo.NativeMethodInfoPtr_get_baseline_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663314);
			FaceInfo.NativeMethodInfoPtr_set_baseline_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663315);
			FaceInfo.NativeMethodInfoPtr_get_descentLine_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663316);
			FaceInfo.NativeMethodInfoPtr_set_descentLine_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663317);
			FaceInfo.NativeMethodInfoPtr_get_superscriptOffset_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663318);
			FaceInfo.NativeMethodInfoPtr_set_superscriptOffset_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663319);
			FaceInfo.NativeMethodInfoPtr_get_superscriptSize_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663320);
			FaceInfo.NativeMethodInfoPtr_set_superscriptSize_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663321);
			FaceInfo.NativeMethodInfoPtr_get_subscriptOffset_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663322);
			FaceInfo.NativeMethodInfoPtr_set_subscriptOffset_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663323);
			FaceInfo.NativeMethodInfoPtr_get_subscriptSize_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663324);
			FaceInfo.NativeMethodInfoPtr_set_subscriptSize_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663325);
			FaceInfo.NativeMethodInfoPtr_get_underlineOffset_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663326);
			FaceInfo.NativeMethodInfoPtr_set_underlineOffset_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663327);
			FaceInfo.NativeMethodInfoPtr_get_underlineThickness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663328);
			FaceInfo.NativeMethodInfoPtr_set_underlineThickness_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663329);
			FaceInfo.NativeMethodInfoPtr_get_strikethroughOffset_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663330);
			FaceInfo.NativeMethodInfoPtr_set_strikethroughOffset_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663331);
			FaceInfo.NativeMethodInfoPtr_set_strikethroughThickness_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663332);
			FaceInfo.NativeMethodInfoPtr_get_tabWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663333);
			FaceInfo.NativeMethodInfoPtr_set_tabWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, 100663334);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003270 File Offset: 0x00001470
		public FaceInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003279 File Offset: 0x00001479
		public FaceInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr))
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600002A RID: 42 RVA: 0x0000328C File Offset: 0x0000148C
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000032B4 File Offset: 0x000014B4
		public unsafe int m_FaceIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_FaceIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_FaceIndex)) = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000032D8 File Offset: 0x000014D8
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00003301 File Offset: 0x00001501
		public unsafe string m_FamilyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_FamilyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_FamilyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00003328 File Offset: 0x00001528
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00003351 File Offset: 0x00001551
		public unsafe string m_StyleName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_StyleName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_StyleName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00003378 File Offset: 0x00001578
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000033A0 File Offset: 0x000015A0
		public unsafe int m_PointSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_PointSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_PointSize)) = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000033C4 File Offset: 0x000015C4
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000033EC File Offset: 0x000015EC
		public unsafe float m_Scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_Scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_Scale)) = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00003410 File Offset: 0x00001610
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00003438 File Offset: 0x00001638
		public unsafe int m_UnitsPerEM
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_UnitsPerEM);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_UnitsPerEM)) = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000036 RID: 54 RVA: 0x0000345C File Offset: 0x0000165C
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00003484 File Offset: 0x00001684
		public unsafe float m_LineHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_LineHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_LineHeight)) = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000034A8 File Offset: 0x000016A8
		// (set) Token: 0x06000039 RID: 57 RVA: 0x000034D0 File Offset: 0x000016D0
		public unsafe float m_AscentLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_AscentLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_AscentLine)) = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000034F4 File Offset: 0x000016F4
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000351C File Offset: 0x0000171C
		public unsafe float m_CapLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_CapLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_CapLine)) = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00003540 File Offset: 0x00001740
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00003568 File Offset: 0x00001768
		public unsafe float m_MeanLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_MeanLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_MeanLine)) = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000358C File Offset: 0x0000178C
		// (set) Token: 0x0600003F RID: 63 RVA: 0x000035B4 File Offset: 0x000017B4
		public unsafe float m_Baseline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_Baseline);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_Baseline)) = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000035D8 File Offset: 0x000017D8
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00003600 File Offset: 0x00001800
		public unsafe float m_DescentLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_DescentLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_DescentLine)) = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003624 File Offset: 0x00001824
		// (set) Token: 0x06000043 RID: 67 RVA: 0x0000364C File Offset: 0x0000184C
		public unsafe float m_SuperscriptOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_SuperscriptOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_SuperscriptOffset)) = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00003670 File Offset: 0x00001870
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00003698 File Offset: 0x00001898
		public unsafe float m_SuperscriptSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_SuperscriptSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_SuperscriptSize)) = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000036BC File Offset: 0x000018BC
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000036E4 File Offset: 0x000018E4
		public unsafe float m_SubscriptOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_SubscriptOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_SubscriptOffset)) = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00003708 File Offset: 0x00001908
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00003730 File Offset: 0x00001930
		public unsafe float m_SubscriptSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_SubscriptSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_SubscriptSize)) = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003754 File Offset: 0x00001954
		// (set) Token: 0x0600004B RID: 75 RVA: 0x0000377C File Offset: 0x0000197C
		public unsafe float m_UnderlineOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_UnderlineOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_UnderlineOffset)) = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000037A0 File Offset: 0x000019A0
		// (set) Token: 0x0600004D RID: 77 RVA: 0x000037C8 File Offset: 0x000019C8
		public unsafe float m_UnderlineThickness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_UnderlineThickness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_UnderlineThickness)) = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000037EC File Offset: 0x000019EC
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00003814 File Offset: 0x00001A14
		public unsafe float m_StrikethroughOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_StrikethroughOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_StrikethroughOffset)) = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003838 File Offset: 0x00001A38
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00003860 File Offset: 0x00001A60
		public unsafe float m_StrikethroughThickness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_StrikethroughThickness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_StrikethroughThickness)) = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003884 File Offset: 0x00001A84
		// (set) Token: 0x06000053 RID: 83 RVA: 0x000038AC File Offset: 0x00001AAC
		public unsafe float m_TabWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_TabWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FaceInfo.NativeFieldInfoPtr_m_TabWidth)) = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000038D8 File Offset: 0x00001AD8
		// (set) Token: 0x06000056 RID: 86 RVA: 0x000038F0 File Offset: 0x00001AF0
		public int unitsPerEM
		{
			get
			{
				return this.m_UnitsPerEM;
			}
			set
			{
				this.m_UnitsPerEM = value;
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003914 File Offset: 0x00001B14
		public bool Compare(FaceInfo other)
		{
			return this.familyName == other.familyName && this.styleName == other.styleName && this.faceIndex == other.faceIndex && this.pointSize == other.pointSize && FontEngineUtilities.Approximately(this.scale, other.scale) && FontEngineUtilities.Approximately((float)this.unitsPerEM, (float)other.unitsPerEM) && FontEngineUtilities.Approximately(this.lineHeight, other.lineHeight) && FontEngineUtilities.Approximately(this.ascentLine, other.ascentLine) && FontEngineUtilities.Approximately(this.capLine, other.capLine) && FontEngineUtilities.Approximately(this.meanLine, other.meanLine) && FontEngineUtilities.Approximately(this.baseline, other.baseline) && FontEngineUtilities.Approximately(this.descentLine, other.descentLine) && FontEngineUtilities.Approximately(this.superscriptOffset, other.superscriptOffset) && FontEngineUtilities.Approximately(this.superscriptSize, other.superscriptSize) && FontEngineUtilities.Approximately(this.subscriptOffset, other.subscriptOffset) && FontEngineUtilities.Approximately(this.subscriptSize, other.subscriptSize) && FontEngineUtilities.Approximately(this.underlineOffset, other.underlineOffset) && FontEngineUtilities.Approximately(this.underlineThickness, other.underlineThickness) && FontEngineUtilities.Approximately(this.strikethroughOffset, other.strikethroughOffset) && FontEngineUtilities.Approximately(this.strikethroughThickness, other.strikethroughThickness) && FontEngineUtilities.Approximately(this.tabWidth, other.tabWidth);
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_m_FaceIndex;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_m_FamilyName;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleName;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_m_PointSize;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_m_Scale;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_m_UnitsPerEM;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr_m_LineHeight;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr_m_AscentLine;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_m_CapLine;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_m_MeanLine;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_m_Baseline;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_m_DescentLine;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr_m_SuperscriptOffset;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeFieldInfoPtr_m_SuperscriptSize;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeFieldInfoPtr_m_SubscriptOffset;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeFieldInfoPtr_m_SubscriptSize;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeFieldInfoPtr_m_UnderlineOffset;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr_m_UnderlineThickness;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeFieldInfoPtr_m_StrikethroughOffset;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeFieldInfoPtr_m_StrikethroughThickness;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeFieldInfoPtr_m_TabWidth;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_get_faceIndex_Internal_get_Int32_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_get_familyName_Public_get_String_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_set_familyName_Public_set_Void_String_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_get_styleName_Public_get_String_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_set_styleName_Public_set_Void_String_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_get_pointSize_Public_get_Int32_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_set_pointSize_Public_set_Void_Int32_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_get_scale_Public_get_Single_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_get_lineHeight_Public_get_Single_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_set_lineHeight_Public_set_Void_Single_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_get_ascentLine_Public_get_Single_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_set_ascentLine_Public_set_Void_Single_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_get_capLine_Public_get_Single_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_set_capLine_Public_set_Void_Single_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_get_meanLine_Public_get_Single_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_set_meanLine_Public_set_Void_Single_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_get_baseline_Public_get_Single_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_set_baseline_Public_set_Void_Single_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_get_descentLine_Public_get_Single_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_set_descentLine_Public_set_Void_Single_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_get_superscriptOffset_Public_get_Single_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_set_superscriptOffset_Public_set_Void_Single_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_get_superscriptSize_Public_get_Single_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_set_superscriptSize_Public_set_Void_Single_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_get_subscriptOffset_Public_get_Single_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_set_subscriptOffset_Public_set_Void_Single_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_get_subscriptSize_Public_get_Single_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_set_subscriptSize_Public_set_Void_Single_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_get_underlineOffset_Public_get_Single_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_set_underlineOffset_Public_set_Void_Single_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_get_underlineThickness_Public_get_Single_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_set_underlineThickness_Public_set_Void_Single_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_get_strikethroughOffset_Public_get_Single_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_set_strikethroughOffset_Public_set_Void_Single_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_set_strikethroughThickness_Public_set_Void_Single_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_get_tabWidth_Public_get_Single_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_set_tabWidth_Public_set_Void_Single_0;
	}
}
