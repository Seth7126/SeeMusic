using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x02000736 RID: 1846
	public static class IntrospectiveSortUtilities : Object
	{
		// Token: 0x06005AEC RID: 23276 RVA: 0x001EE37C File Offset: 0x001EC57C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1364993, RefRangeEnd = 1364997, XrefRangeStart = 1364993, XrefRangeEnd = 1364993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FloorLog2PlusOne(int n)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntrospectiveSortUtilities.NativeMethodInfoPtr_FloorLog2PlusOne_Internal_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005AED RID: 23277 RVA: 0x001EE3D0 File Offset: 0x001EC5D0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1365005, RefRangeEnd = 1365010, XrefRangeStart = 1364997, XrefRangeEnd = 1365005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowOrIgnoreBadComparer(Object comparer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntrospectiveSortUtilities.NativeMethodInfoPtr_ThrowOrIgnoreBadComparer_Internal_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005AEE RID: 23278 RVA: 0x001EE41C File Offset: 0x001EC61C
		// Note: this type is marked as 'beforefieldinit'.
		static IntrospectiveSortUtilities()
		{
			Il2CppClassPointerStore<IntrospectiveSortUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Generic", "IntrospectiveSortUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntrospectiveSortUtilities>.NativeClassPtr);
			IntrospectiveSortUtilities.NativeMethodInfoPtr_FloorLog2PlusOne_Internal_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntrospectiveSortUtilities>.NativeClassPtr, 100675475);
			IntrospectiveSortUtilities.NativeMethodInfoPtr_ThrowOrIgnoreBadComparer_Internal_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntrospectiveSortUtilities>.NativeClassPtr, 100675476);
		}

		// Token: 0x06005AEF RID: 23279 RVA: 0x0000215C File Offset: 0x0000035C
		public IntrospectiveSortUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004C16 RID: 19478
		private static readonly IntPtr NativeMethodInfoPtr_FloorLog2PlusOne_Internal_Static_Int32_Int32_0;

		// Token: 0x04004C17 RID: 19479
		private static readonly IntPtr NativeMethodInfoPtr_ThrowOrIgnoreBadComparer_Internal_Static_Void_Object_0;
	}
}
