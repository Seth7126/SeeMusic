using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Buffers
{
	// Token: 0x02000752 RID: 1874
	public static class Utilities : Object
	{
		// Token: 0x06005BD7 RID: 23511 RVA: 0x001F4740 File Offset: 0x001F2940
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1365954, RefRangeEnd = 1365956, XrefRangeStart = 1365954, XrefRangeEnd = 1365954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SelectBucketIndex(int bufferSize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bufferSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utilities.NativeMethodInfoPtr_SelectBucketIndex_Internal_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BD8 RID: 23512 RVA: 0x001F4794 File Offset: 0x001F2994
		[CallerCount(0)]
		public unsafe static int GetMaxSizeForBucket(int binIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utilities.NativeMethodInfoPtr_GetMaxSizeForBucket_Internal_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BD9 RID: 23513 RVA: 0x001F47E8 File Offset: 0x001F29E8
		// Note: this type is marked as 'beforefieldinit'.
		static Utilities()
		{
			Il2CppClassPointerStore<Utilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Buffers", "Utilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Utilities>.NativeClassPtr);
			Utilities.NativeMethodInfoPtr_SelectBucketIndex_Internal_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utilities>.NativeClassPtr, 100675621);
			Utilities.NativeMethodInfoPtr_GetMaxSizeForBucket_Internal_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utilities>.NativeClassPtr, 100675622);
		}

		// Token: 0x06005BDA RID: 23514 RVA: 0x0000215C File Offset: 0x0000035C
		public Utilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004CBE RID: 19646
		private static readonly IntPtr NativeMethodInfoPtr_SelectBucketIndex_Internal_Static_Int32_Int32_0;

		// Token: 0x04004CBF RID: 19647
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxSizeForBucket_Internal_Static_Int32_Int32_0;
	}
}
