using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000029 RID: 41
	public class DependencyTreeSortFailedException : Exception
	{
		// Token: 0x060000C5 RID: 197 RVA: 0x000054D0 File Offset: 0x000036D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159871, XrefRangeEnd = 1159886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DependencyTreeSortFailedException(DependencyTree tree, ICollection<int> target, Exception inner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DependencyTreeSortFailedException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inner);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeSortFailedException.NativeMethodInfoPtr__ctor_Public_Void_DependencyTree_ICollection_1_Int32_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005564 File Offset: 0x00003764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159886, XrefRangeEnd = 1159897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CreateExceptionMessage(DependencyTree tree, ICollection<int> target, Exception inner = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inner);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DependencyTreeSortFailedException.NativeMethodInfoPtr_CreateExceptionMessage_Private_Static_String_DependencyTree_ICollection_1_Int32_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000055E8 File Offset: 0x000037E8
		// Note: this type is marked as 'beforefieldinit'.
		static DependencyTreeSortFailedException()
		{
			Il2CppClassPointerStore<DependencyTreeSortFailedException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "DependencyTreeSortFailedException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DependencyTreeSortFailedException>.NativeClassPtr);
			DependencyTreeSortFailedException.NativeMethodInfoPtr__ctor_Public_Void_DependencyTree_ICollection_1_Int32_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeSortFailedException>.NativeClassPtr, 100663362);
			DependencyTreeSortFailedException.NativeMethodInfoPtr_CreateExceptionMessage_Private_Static_String_DependencyTree_ICollection_1_Int32_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DependencyTreeSortFailedException>.NativeClassPtr, 100663363);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00005640 File Offset: 0x00003840
		public DependencyTreeSortFailedException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DependencyTree_ICollection_1_Int32_Exception_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_CreateExceptionMessage_Private_Static_String_DependencyTree_ICollection_1_Int32_Exception_0;
	}
}
