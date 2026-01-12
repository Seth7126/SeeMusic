using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Internal
{
	// Token: 0x0200002B RID: 43
	public sealed class DependencyTreeInitializeOrderSorter : ValueType
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00005974 File Offset: 0x00003B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DependencyTreeInitializeOrderSorter(DependencyTree tree, ICollection<int> target)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr__ctor_Public_Void_DependencyTree_ICollection_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000059F4 File Offset: 0x00003BF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1160227, RefRangeEnd = 1160229, XrefRangeStart = 1160191, XrefRangeEnd = 1160227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortRegisteredPackagesIntoTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_SortRegisteredPackagesIntoTarget_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00005A3C File Offset: 0x00003C3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1160247, RefRangeEnd = 1160248, XrefRangeStart = 1160229, XrefRangeEnd = 1160247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveUnprovidedOptionalDependenciesFromTree()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_RemoveUnprovidedOptionalDependenciesFromTree_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00005A84 File Offset: 0x00003C84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1160262, RefRangeEnd = 1160263, XrefRangeStart = 1160248, XrefRangeEnd = 1160262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveUnprovidedOptionalDependencies(IList<int> dependencyTypeHashes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dependencyTypeHashes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_RemoveUnprovidedOptionalDependencies_Private_Void_IList_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005AE4 File Offset: 0x00003CE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1160277, RefRangeEnd = 1160279, XrefRangeStart = 1160263, XrefRangeEnd = 1160277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortTreeThrough(int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_SortTreeThrough_Private_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00005B40 File Offset: 0x00003D40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1160298, RefRangeEnd = 1160299, XrefRangeStart = 1160279, XrefRangeEnd = 1160298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortTreeThrough(IEnumerable<int> dependencyTypeHashes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dependencyTypeHashes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_SortTreeThrough_Private_Void_IEnumerable_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00005BA0 File Offset: 0x00003DA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160299, XrefRangeEnd = 1160303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkPackage(int packageTypeHash, DependencyTreeInitializeOrderSorter.ExplorationMark mark)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mark;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_MarkPackage_Private_Void_Int32_ExplorationMark_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00005C0C File Offset: 0x00003E0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160303, XrefRangeEnd = 1160307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IReadOnlyCollection<int> GetPackageTypeHashes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_GetPackageTypeHashes_Private_IReadOnlyCollection_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyCollection<int>>(intPtr3) : null;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005C68 File Offset: 0x00003E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1160310, RefRangeEnd = 1160311, XrefRangeStart = 1160307, XrefRangeEnd = 1160310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetPackageTypeHashFor(int componentTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref componentTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_GetPackageTypeHashFor_Private_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005CD0 File Offset: 0x00003ED0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1160314, RefRangeEnd = 1160315, XrefRangeStart = 1160311, XrefRangeEnd = 1160314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<int> GetDependencyTypeHashesFor(int packageTypeHash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref packageTypeHash;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_GetDependencyTypeHashesFor_Private_IEnumerable_1_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005D40 File Offset: 0x00003F40
		// Note: this type is marked as 'beforefieldinit'.
		static DependencyTreeInitializeOrderSorter()
		{
			Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "DependencyTreeInitializeOrderSorter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr);
			DependencyTreeInitializeOrderSorter.NativeFieldInfoPtr_Tree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, "Tree");
			DependencyTreeInitializeOrderSorter.NativeFieldInfoPtr_Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, "Target");
			DependencyTreeInitializeOrderSorter.NativeFieldInfoPtr_m_PackageTypeHashExplorationHistory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, "m_PackageTypeHashExplorationHistory");
			DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr__ctor_Public_Void_DependencyTree_ICollection_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, 100663370);
			DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_SortRegisteredPackagesIntoTarget_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, 100663371);
			DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_RemoveUnprovidedOptionalDependenciesFromTree_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, 100663372);
			DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_RemoveUnprovidedOptionalDependencies_Private_Void_IList_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, 100663373);
			DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_SortTreeThrough_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, 100663374);
			DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_SortTreeThrough_Private_Void_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, 100663375);
			DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_MarkPackage_Private_Void_Int32_ExplorationMark_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, 100663376);
			DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_GetPackageTypeHashes_Private_IReadOnlyCollection_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, 100663377);
			DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_GetPackageTypeHashFor_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, 100663378);
			DependencyTreeInitializeOrderSorter.NativeMethodInfoPtr_GetDependencyTypeHashesFor_Private_IEnumerable_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr, 100663379);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00003B54 File Offset: 0x00001D54
		public DependencyTreeInitializeOrderSorter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005E74 File Offset: 0x00004074
		public DependencyTreeInitializeOrderSorter()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DependencyTreeInitializeOrderSorter>.NativeClassPtr))
		{
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00005E88 File Offset: 0x00004088
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00005EBC File Offset: 0x000040BC
		public unsafe DependencyTree Tree
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTreeInitializeOrderSorter.NativeFieldInfoPtr_Tree);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DependencyTree>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTreeInitializeOrderSorter.NativeFieldInfoPtr_Tree), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00005EE4 File Offset: 0x000040E4
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00005F18 File Offset: 0x00004118
		public unsafe ICollection<int> Target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTreeInitializeOrderSorter.NativeFieldInfoPtr_Target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTreeInitializeOrderSorter.NativeFieldInfoPtr_Target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00005F40 File Offset: 0x00004140
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00005F74 File Offset: 0x00004174
		public unsafe Dictionary<int, DependencyTreeInitializeOrderSorter.ExplorationMark> m_PackageTypeHashExplorationHistory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTreeInitializeOrderSorter.NativeFieldInfoPtr_m_PackageTypeHashExplorationHistory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, DependencyTreeInitializeOrderSorter.ExplorationMark>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DependencyTreeInitializeOrderSorter.NativeFieldInfoPtr_m_PackageTypeHashExplorationHistory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_Tree;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr_Target;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_m_PackageTypeHashExplorationHistory;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DependencyTree_ICollection_1_Int32_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_SortRegisteredPackagesIntoTarget_Public_Void_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_RemoveUnprovidedOptionalDependenciesFromTree_Private_Void_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_RemoveUnprovidedOptionalDependencies_Private_Void_IList_1_Int32_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_SortTreeThrough_Private_Void_Int32_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_SortTreeThrough_Private_Void_IEnumerable_1_Int32_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_MarkPackage_Private_Void_Int32_ExplorationMark_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_GetPackageTypeHashes_Private_IReadOnlyCollection_1_Int32_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_GetPackageTypeHashFor_Private_Int32_Int32_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_GetDependencyTypeHashesFor_Private_IEnumerable_1_Int32_Int32_0;

		// Token: 0x0200002C RID: 44
		public enum ExplorationMark
		{
			// Token: 0x04000083 RID: 131
			None,
			// Token: 0x04000084 RID: 132
			Viewed,
			// Token: 0x04000085 RID: 133
			Sorted
		}
	}
}
