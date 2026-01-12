using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Security;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000544 RID: 1348
	public static class Marshal : Object
	{
		// Token: 0x06004210 RID: 16912 RVA: 0x00165FDC File Offset: 0x001641DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335221, XrefRangeEnd = 1335222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr AllocHGlobal(IntPtr cb)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cb;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_AllocHGlobal_Public_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004211 RID: 16913 RVA: 0x00166030 File Offset: 0x00164230
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 1335227, RefRangeEnd = 1335248, XrefRangeStart = 1335222, XrefRangeEnd = 1335227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr AllocHGlobal(int cb)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cb;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_AllocHGlobal_Public_Static_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004212 RID: 16914 RVA: 0x00166084 File Offset: 0x00164284
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1335252, RefRangeEnd = 1335256, XrefRangeStart = 1335248, XrefRangeEnd = 1335252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void copy_to_unmanaged(Array source, int startIndex, IntPtr destination, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_copy_to_unmanaged_Internal_Static_Void_Array_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004213 RID: 16915 RVA: 0x00166108 File Offset: 0x00164308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335256, XrefRangeEnd = 1335257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void copy_to_unmanaged_fixed(Array source, int startIndex, IntPtr destination, int length, void* fixed_source_element)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fixed_source_element);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_copy_to_unmanaged_fixed_Private_Static_Void_Array_Int32_IntPtr_Int32_ptr_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004214 RID: 16916 RVA: 0x001661A4 File Offset: 0x001643A4
		[CallerCount(0)]
		public unsafe static bool skip_fixed(Array array, int startIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_skip_fixed_Private_Static_Boolean_Array_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004215 RID: 16917 RVA: 0x00166210 File Offset: 0x00164410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335257, XrefRangeEnd = 1335268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void copy_to_unmanaged(Il2CppStructArray<byte> source, int startIndex, IntPtr destination, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_copy_to_unmanaged_Internal_Static_Void_Il2CppStructArray_1_Byte_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004216 RID: 16918 RVA: 0x00166294 File Offset: 0x00164494
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1335287, RefRangeEnd = 1335295, XrefRangeStart = 1335268, XrefRangeEnd = 1335287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(Il2CppStructArray<byte> source, int startIndex, IntPtr destination, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Byte_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004217 RID: 16919 RVA: 0x00166318 File Offset: 0x00164518
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335306, RefRangeEnd = 1335307, XrefRangeStart = 1335295, XrefRangeEnd = 1335306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(Il2CppStructArray<short> source, int startIndex, IntPtr destination, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Int16_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004218 RID: 16920 RVA: 0x0016639C File Offset: 0x0016459C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335318, RefRangeEnd = 1335319, XrefRangeStart = 1335307, XrefRangeEnd = 1335318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(Il2CppStructArray<int> source, int startIndex, IntPtr destination, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Int32_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004219 RID: 16921 RVA: 0x00166420 File Offset: 0x00164620
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1335330, RefRangeEnd = 1335332, XrefRangeStart = 1335319, XrefRangeEnd = 1335330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(Il2CppStructArray<float> source, int startIndex, IntPtr destination, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Single_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600421A RID: 16922 RVA: 0x001664A4 File Offset: 0x001646A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335343, RefRangeEnd = 1335344, XrefRangeStart = 1335332, XrefRangeEnd = 1335343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(Il2CppStructArray<IntPtr> source, int startIndex, IntPtr destination, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_IntPtr_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600421B RID: 16923 RVA: 0x00166528 File Offset: 0x00164728
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1335348, RefRangeEnd = 1335353, XrefRangeStart = 1335344, XrefRangeEnd = 1335348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void copy_from_unmanaged(IntPtr source, int startIndex, Array destination, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_copy_from_unmanaged_Internal_Static_Void_IntPtr_Int32_Array_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600421C RID: 16924 RVA: 0x001665AC File Offset: 0x001647AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335353, XrefRangeEnd = 1335354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void copy_from_unmanaged_fixed(IntPtr source, int startIndex, Array destination, int length, void* fixed_destination_element)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fixed_destination_element);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_copy_from_unmanaged_fixed_Private_Static_Void_IntPtr_Int32_Array_Int32_ptr_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600421D RID: 16925 RVA: 0x00166648 File Offset: 0x00164848
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1335365, RefRangeEnd = 1335384, XrefRangeStart = 1335354, XrefRangeEnd = 1335365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(IntPtr source, Il2CppStructArray<byte> destination, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600421E RID: 16926 RVA: 0x001666CC File Offset: 0x001648CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1335395, RefRangeEnd = 1335397, XrefRangeStart = 1335384, XrefRangeEnd = 1335395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(IntPtr source, Il2CppStructArray<char> destination, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600421F RID: 16927 RVA: 0x00166750 File Offset: 0x00164950
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335408, RefRangeEnd = 1335409, XrefRangeStart = 1335397, XrefRangeEnd = 1335408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(IntPtr source, Il2CppStructArray<int> destination, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004220 RID: 16928 RVA: 0x001667D4 File Offset: 0x001649D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335420, RefRangeEnd = 1335421, XrefRangeStart = 1335409, XrefRangeEnd = 1335420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(IntPtr source, Il2CppStructArray<float> destination, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004221 RID: 16929 RVA: 0x00166858 File Offset: 0x00164A58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335432, RefRangeEnd = 1335433, XrefRangeStart = 1335421, XrefRangeEnd = 1335432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Copy(IntPtr source, Il2CppStructArray<IntPtr> destination, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_IntPtr_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004222 RID: 16930 RVA: 0x001668DC File Offset: 0x00164ADC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335434, RefRangeEnd = 1335435, XrefRangeStart = 1335433, XrefRangeEnd = 1335434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FreeBSTR(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_FreeBSTR_Public_Static_Void_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004223 RID: 16931 RVA: 0x00166924 File Offset: 0x00164B24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335436, RefRangeEnd = 1335437, XrefRangeStart = 1335435, XrefRangeEnd = 1335436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FreeCoTaskMem(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_FreeCoTaskMem_Public_Static_Void_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004224 RID: 16932 RVA: 0x0016696C File Offset: 0x00164B6C
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 1335438, RefRangeEnd = 1335469, XrefRangeStart = 1335437, XrefRangeEnd = 1335438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FreeHGlobal(IntPtr hglobal)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hglobal;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_FreeHGlobal_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004225 RID: 16933 RVA: 0x001669B4 File Offset: 0x00164BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335469, XrefRangeEnd = 1335479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearBSTR(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_ClearBSTR_Private_Static_Void_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004226 RID: 16934 RVA: 0x001669FC File Offset: 0x00164BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335479, XrefRangeEnd = 1335493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ZeroFreeBSTR(IntPtr s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref s;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_ZeroFreeBSTR_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004227 RID: 16935 RVA: 0x00166A44 File Offset: 0x00164C44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335493, XrefRangeEnd = 1335505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearUnicode(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_ClearUnicode_Private_Static_Void_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004228 RID: 16936 RVA: 0x00166A8C File Offset: 0x00164C8C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1335533, RefRangeEnd = 1335536, XrefRangeStart = 1335505, XrefRangeEnd = 1335533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ZeroFreeGlobalAllocUnicode(IntPtr s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref s;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_ZeroFreeGlobalAllocUnicode_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004229 RID: 16937 RVA: 0x00166AD4 File Offset: 0x00164CD4
		[CallerCount(0)]
		public unsafe static int GetHRForException(Exception e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_GetHRForException_Public_Static_Int32_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600422A RID: 16938 RVA: 0x00166B2C File Offset: 0x00164D2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1335537, RefRangeEnd = 1335539, XrefRangeStart = 1335536, XrefRangeEnd = 1335537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsComObject(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_IsComObject_Public_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600422B RID: 16939 RVA: 0x00166B84 File Offset: 0x00164D84
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 1335540, RefRangeEnd = 1335575, XrefRangeStart = 1335539, XrefRangeEnd = 1335540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLastWin32Error()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_GetLastWin32Error_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600422C RID: 16940 RVA: 0x00166BC8 File Offset: 0x00164DC8
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 1335576, RefRangeEnd = 1335596, XrefRangeStart = 1335575, XrefRangeEnd = 1335576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PtrToStringAnsi(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_PtrToStringAnsi_Public_Static_String_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600422D RID: 16941 RVA: 0x00166C18 File Offset: 0x00164E18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1335597, RefRangeEnd = 1335599, XrefRangeStart = 1335596, XrefRangeEnd = 1335597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PtrToStringAnsi(IntPtr ptr, int len)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_PtrToStringAnsi_Public_Static_String_IntPtr_Int32_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600422E RID: 16942 RVA: 0x00166C7C File Offset: 0x00164E7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1335603, RefRangeEnd = 1335605, XrefRangeStart = 1335599, XrefRangeEnd = 1335603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PtrToStringUTF8(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_PtrToStringUTF8_Public_Static_String_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600422F RID: 16943 RVA: 0x00166CCC File Offset: 0x00164ECC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335605, XrefRangeEnd = 1335613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PtrToStringAuto(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_PtrToStringAuto_Public_Static_String_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004230 RID: 16944 RVA: 0x00166D1C File Offset: 0x00164F1C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1335614, RefRangeEnd = 1335619, XrefRangeStart = 1335613, XrefRangeEnd = 1335614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PtrToStringUni(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_PtrToStringUni_Public_Static_String_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004231 RID: 16945 RVA: 0x00166D6C File Offset: 0x00164F6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1335620, RefRangeEnd = 1335622, XrefRangeStart = 1335619, XrefRangeEnd = 1335620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PtrToStringBSTR(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_PtrToStringBSTR_Public_Static_String_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004232 RID: 16946 RVA: 0x00166DBC File Offset: 0x00164FBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335623, RefRangeEnd = 1335624, XrefRangeStart = 1335622, XrefRangeEnd = 1335623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object PtrToStructure(IntPtr ptr, Type structureType)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(structureType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_PtrToStructure_Public_Static_Object_IntPtr_Type_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06004233 RID: 16947 RVA: 0x00166E30 File Offset: 0x00165030
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335633, RefRangeEnd = 1335634, XrefRangeStart = 1335624, XrefRangeEnd = 1335633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T PtrToStructure<T>(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.MethodInfoStoreGeneric_PtrToStructure_Public_Static_T_IntPtr_0<T>.Pointer, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06004234 RID: 16948 RVA: 0x00166E80 File Offset: 0x00165080
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1335635, RefRangeEnd = 1335639, XrefRangeStart = 1335634, XrefRangeEnd = 1335635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ReadByte(IntPtr ptr, int ofs)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ofs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_ReadByte_Public_Static_Byte_IntPtr_Int32_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004235 RID: 16949 RVA: 0x00166EE8 File Offset: 0x001650E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335639, XrefRangeEnd = 1335641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ReadInt16(IntPtr ptr, int ofs)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ofs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_ReadInt16_Public_Static_Int16_IntPtr_Int32_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004236 RID: 16950 RVA: 0x00166F50 File Offset: 0x00165150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335641, XrefRangeEnd = 1335643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadInt32(IntPtr ptr, int ofs)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ofs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_ReadInt32_Public_Static_Int32_IntPtr_Int32_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004237 RID: 16951 RVA: 0x00166FB8 File Offset: 0x001651B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335643, XrefRangeEnd = 1335644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReleaseInternal(IntPtr pUnk)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pUnk;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_ReleaseInternal_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004238 RID: 16952 RVA: 0x0016700C File Offset: 0x0016520C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335658, RefRangeEnd = 1335659, XrefRangeStart = 1335644, XrefRangeEnd = 1335658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Release(IntPtr pUnk)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pUnk;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_Release_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004239 RID: 16953 RVA: 0x00167060 File Offset: 0x00165260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335659, XrefRangeEnd = 1335660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReleaseComObjectInternal(Object co)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(co);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_ReleaseComObjectInternal_Private_Static_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600423A RID: 16954 RVA: 0x001670B8 File Offset: 0x001652B8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1335683, RefRangeEnd = 1335687, XrefRangeStart = 1335660, XrefRangeEnd = 1335683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReleaseComObject(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_ReleaseComObject_Public_Static_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600423B RID: 16955 RVA: 0x00167110 File Offset: 0x00165310
		[CallerCount(40)]
		[CachedScanResults(RefRangeStart = 1335688, RefRangeEnd = 1335728, XrefRangeStart = 1335687, XrefRangeEnd = 1335688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SizeOf(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600423C RID: 16956 RVA: 0x00167168 File Offset: 0x00165368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335728, XrefRangeEnd = 1335758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SizeOf<T>()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.MethodInfoStoreGeneric_SizeOf_Public_Static_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600423D RID: 16957 RVA: 0x001671AC File Offset: 0x001653AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335758, XrefRangeEnd = 1335770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SizeOf<T>(T structure)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = structure;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref structure;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Marshal.MethodInfoStoreGeneric_SizeOf_Public_Static_Int32_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x0600423E RID: 16958 RVA: 0x00167244 File Offset: 0x00165444
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1335777, RefRangeEnd = 1335779, XrefRangeStart = 1335770, XrefRangeEnd = 1335777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr StringToBSTR(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_StringToBSTR_Public_Static_IntPtr_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600423F RID: 16959 RVA: 0x0016729C File Offset: 0x0016549C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335779, XrefRangeEnd = 1335780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr StringToHGlobalAnsi(char* s, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_StringToHGlobalAnsi_Private_Static_IntPtr_ptr_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004240 RID: 16960 RVA: 0x00167308 File Offset: 0x00165508
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1335785, RefRangeEnd = 1335791, XrefRangeStart = 1335780, XrefRangeEnd = 1335785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr StringToHGlobalAnsi(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_StringToHGlobalAnsi_Public_Static_IntPtr_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004241 RID: 16961 RVA: 0x00167360 File Offset: 0x00165560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335791, XrefRangeEnd = 1335792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr StringToHGlobalUni(char* s, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_StringToHGlobalUni_Private_Static_IntPtr_ptr_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004242 RID: 16962 RVA: 0x001673CC File Offset: 0x001655CC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1335797, RefRangeEnd = 1335802, XrefRangeStart = 1335792, XrefRangeEnd = 1335797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr StringToHGlobalUni(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_StringToHGlobalUni_Public_Static_IntPtr_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x00167424 File Offset: 0x00165624
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335822, RefRangeEnd = 1335823, XrefRangeStart = 1335802, XrefRangeEnd = 1335822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr SecureStringToBSTR(SecureString s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_SecureStringToBSTR_Public_Static_IntPtr_SecureString_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x0016747C File Offset: 0x0016567C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335823, XrefRangeEnd = 1335831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr SecureStringGlobalAllocator(int len)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref len;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_SecureStringGlobalAllocator_Internal_Static_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x001674D0 File Offset: 0x001656D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335848, RefRangeEnd = 1335849, XrefRangeStart = 1335831, XrefRangeEnd = 1335848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr SecureStringToUnicode(SecureString s, Marshal.SecureStringAllocator allocator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(allocator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_SecureStringToUnicode_Internal_Static_IntPtr_SecureString_SecureStringAllocator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004246 RID: 16966 RVA: 0x00167540 File Offset: 0x00165740
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335873, RefRangeEnd = 1335874, XrefRangeStart = 1335849, XrefRangeEnd = 1335873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr SecureStringToGlobalAllocUnicode(SecureString s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_SecureStringToGlobalAllocUnicode_Public_Static_IntPtr_SecureString_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004247 RID: 16967 RVA: 0x00167598 File Offset: 0x00165798
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335875, RefRangeEnd = 1335876, XrefRangeStart = 1335874, XrefRangeEnd = 1335875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StructureToPtr(Object structure, IntPtr ptr, bool fDeleteOld)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = IL2CPP.Il2CppObjectBaseToPtr(structure);
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ptr;
			ptr2[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fDeleteOld;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_StructureToPtr_Public_Static_Void_Object_IntPtr_Boolean_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004248 RID: 16968 RVA: 0x00167608 File Offset: 0x00165808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335876, XrefRangeEnd = 1335880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StructureToPtr<T>(T structure, IntPtr ptr, bool fDeleteOld)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr3 = ref *ptr2;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = structure;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref structure;
				}
				ptr3 = intPtr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ptr;
			ptr2[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fDeleteOld;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Marshal.MethodInfoStoreGeneric_StructureToPtr_Public_Static_Void_T_IntPtr_Boolean_0<T>.Pointer, 0, (void**)ptr2, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06004249 RID: 16969 RVA: 0x001676B8 File Offset: 0x001658B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335880, XrefRangeEnd = 1335881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr BufferToBSTR(char* ptr, int slen)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = IL2CPP.Il2CppObjectBaseToPtr(ptr);
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref slen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_BufferToBSTR_Private_Static_IntPtr_ptr_Char_Int32_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600424A RID: 16970 RVA: 0x00167724 File Offset: 0x00165924
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1335882, RefRangeEnd = 1335884, XrefRangeStart = 1335881, XrefRangeEnd = 1335882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr UnsafeAddrOfPinnedArrayElement(Array arr, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_UnsafeAddrOfPinnedArrayElement_Public_Static_IntPtr_Array_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600424B RID: 16971 RVA: 0x00167790 File Offset: 0x00165990
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1335892, RefRangeEnd = 1335894, XrefRangeStart = 1335884, XrefRangeEnd = 1335892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr UnsafeAddrOfPinnedArrayElement<T>(Il2CppArrayBase<T> arr, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.MethodInfoStoreGeneric_UnsafeAddrOfPinnedArrayElement_Public_Static_IntPtr_Il2CppArrayBase_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600424C RID: 16972 RVA: 0x001677FC File Offset: 0x001659FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335894, XrefRangeEnd = 1335896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteByte(IntPtr ptr, int ofs, byte val)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ofs;
			ptr2[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_WriteByte_Public_Static_Void_IntPtr_Int32_Byte_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600424D RID: 16973 RVA: 0x00167868 File Offset: 0x00165A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335896, XrefRangeEnd = 1335898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteInt16(IntPtr ptr, int ofs, short val)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ofs;
			ptr2[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_WriteInt16_Public_Static_Void_IntPtr_Int32_Int16_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600424E RID: 16974 RVA: 0x001678D4 File Offset: 0x00165AD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335898, XrefRangeEnd = 1335900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteInt32(IntPtr ptr, int ofs, int val)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ofs;
			ptr2[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_WriteInt32_Public_Static_Void_IntPtr_Int32_Int32_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600424F RID: 16975 RVA: 0x00167940 File Offset: 0x00165B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335900, XrefRangeEnd = 1335902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteInt64(IntPtr ptr, int ofs, long val)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ofs;
			ptr2[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_WriteInt64_Public_Static_Void_IntPtr_Int32_Int64_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004250 RID: 16976 RVA: 0x001679AC File Offset: 0x00165BAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1335909, RefRangeEnd = 1335911, XrefRangeStart = 1335902, XrefRangeEnd = 1335909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteIntPtr(IntPtr ptr, int ofs, IntPtr val)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ofs;
			ptr2[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_WriteIntPtr_Public_Static_Void_IntPtr_Int32_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004251 RID: 16977 RVA: 0x00167A18 File Offset: 0x00165C18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1335912, RefRangeEnd = 1335913, XrefRangeStart = 1335911, XrefRangeEnd = 1335912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetFunctionPointerForDelegateInternal(Delegate d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_GetFunctionPointerForDelegateInternal_Private_Static_IntPtr_Delegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004252 RID: 16978 RVA: 0x00167A70 File Offset: 0x00165C70
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1335927, RefRangeEnd = 1335936, XrefRangeStart = 1335913, XrefRangeEnd = 1335927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetFunctionPointerForDelegate<TDelegate>(TDelegate d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TDelegate).IsValueType)
				{
					TDelegate tdelegate = d;
					intPtr = ((tdelegate is string) ? IL2CPP.ManagedStringToIl2Cpp(tdelegate as string) : IL2CPP.Il2CppObjectBaseToPtr(tdelegate as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref d;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Marshal.MethodInfoStoreGeneric_GetFunctionPointerForDelegate_Public_Static_IntPtr_TDelegate_0<TDelegate>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06004253 RID: 16979 RVA: 0x00167B08 File Offset: 0x00165D08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335936, XrefRangeEnd = 1336021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICustomMarshaler GetCustomMarshalerInstance(Type type, string cookie)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(cookie);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.NativeMethodInfoPtr_GetCustomMarshalerInstance_Internal_Static_ICustomMarshaler_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomMarshaler>(intPtr3) : null;
		}

		// Token: 0x06004254 RID: 16980 RVA: 0x00167B80 File Offset: 0x00165D80
		// Note: this type is marked as 'beforefieldinit'.
		static Marshal()
		{
			Il2CppClassPointerStore<Marshal>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "Marshal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Marshal>.NativeClassPtr);
			Marshal.NativeFieldInfoPtr_SystemMaxDBCSCharSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Marshal>.NativeClassPtr, "SystemMaxDBCSCharSize");
			Marshal.NativeFieldInfoPtr_SystemDefaultCharSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Marshal>.NativeClassPtr, "SystemDefaultCharSize");
			Marshal.NativeFieldInfoPtr_MarshalerInstanceCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Marshal>.NativeClassPtr, "MarshalerInstanceCache");
			Marshal.NativeFieldInfoPtr_MarshalerInstanceCacheLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Marshal>.NativeClassPtr, "MarshalerInstanceCacheLock");
			Marshal.NativeMethodInfoPtr_AllocHGlobal_Public_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672094);
			Marshal.NativeMethodInfoPtr_AllocHGlobal_Public_Static_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672095);
			Marshal.NativeMethodInfoPtr_copy_to_unmanaged_Internal_Static_Void_Array_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672096);
			Marshal.NativeMethodInfoPtr_copy_to_unmanaged_fixed_Private_Static_Void_Array_Int32_IntPtr_Int32_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672097);
			Marshal.NativeMethodInfoPtr_skip_fixed_Private_Static_Boolean_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672098);
			Marshal.NativeMethodInfoPtr_copy_to_unmanaged_Internal_Static_Void_Il2CppStructArray_1_Byte_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672099);
			Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Byte_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672100);
			Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Int16_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672101);
			Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Int32_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672102);
			Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Single_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672103);
			Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_IntPtr_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672104);
			Marshal.NativeMethodInfoPtr_copy_from_unmanaged_Internal_Static_Void_IntPtr_Int32_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672105);
			Marshal.NativeMethodInfoPtr_copy_from_unmanaged_fixed_Private_Static_Void_IntPtr_Int32_Array_Int32_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672106);
			Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672107);
			Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672108);
			Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672109);
			Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672110);
			Marshal.NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_IntPtr_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672111);
			Marshal.NativeMethodInfoPtr_FreeBSTR_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672112);
			Marshal.NativeMethodInfoPtr_FreeCoTaskMem_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672113);
			Marshal.NativeMethodInfoPtr_FreeHGlobal_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672114);
			Marshal.NativeMethodInfoPtr_ClearBSTR_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672115);
			Marshal.NativeMethodInfoPtr_ZeroFreeBSTR_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672116);
			Marshal.NativeMethodInfoPtr_ClearUnicode_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672117);
			Marshal.NativeMethodInfoPtr_ZeroFreeGlobalAllocUnicode_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672118);
			Marshal.NativeMethodInfoPtr_GetHRForException_Public_Static_Int32_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672119);
			Marshal.NativeMethodInfoPtr_IsComObject_Public_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672120);
			Marshal.NativeMethodInfoPtr_GetLastWin32Error_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672121);
			Marshal.NativeMethodInfoPtr_PtrToStringAnsi_Public_Static_String_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672122);
			Marshal.NativeMethodInfoPtr_PtrToStringAnsi_Public_Static_String_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672123);
			Marshal.NativeMethodInfoPtr_PtrToStringUTF8_Public_Static_String_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672124);
			Marshal.NativeMethodInfoPtr_PtrToStringAuto_Public_Static_String_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672125);
			Marshal.NativeMethodInfoPtr_PtrToStringUni_Public_Static_String_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672126);
			Marshal.NativeMethodInfoPtr_PtrToStringBSTR_Public_Static_String_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672127);
			Marshal.NativeMethodInfoPtr_PtrToStructure_Public_Static_Object_IntPtr_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672128);
			Marshal.NativeMethodInfoPtr_PtrToStructure_Public_Static_T_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672129);
			Marshal.NativeMethodInfoPtr_ReadByte_Public_Static_Byte_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672130);
			Marshal.NativeMethodInfoPtr_ReadInt16_Public_Static_Int16_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672131);
			Marshal.NativeMethodInfoPtr_ReadInt32_Public_Static_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672132);
			Marshal.NativeMethodInfoPtr_ReleaseInternal_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672133);
			Marshal.NativeMethodInfoPtr_Release_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672134);
			Marshal.NativeMethodInfoPtr_ReleaseComObjectInternal_Private_Static_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672135);
			Marshal.NativeMethodInfoPtr_ReleaseComObject_Public_Static_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672136);
			Marshal.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672137);
			Marshal.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672138);
			Marshal.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672139);
			Marshal.NativeMethodInfoPtr_StringToBSTR_Public_Static_IntPtr_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672140);
			Marshal.NativeMethodInfoPtr_StringToHGlobalAnsi_Private_Static_IntPtr_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672141);
			Marshal.NativeMethodInfoPtr_StringToHGlobalAnsi_Public_Static_IntPtr_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672142);
			Marshal.NativeMethodInfoPtr_StringToHGlobalUni_Private_Static_IntPtr_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672143);
			Marshal.NativeMethodInfoPtr_StringToHGlobalUni_Public_Static_IntPtr_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672144);
			Marshal.NativeMethodInfoPtr_SecureStringToBSTR_Public_Static_IntPtr_SecureString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672145);
			Marshal.NativeMethodInfoPtr_SecureStringGlobalAllocator_Internal_Static_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672146);
			Marshal.NativeMethodInfoPtr_SecureStringToUnicode_Internal_Static_IntPtr_SecureString_SecureStringAllocator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672147);
			Marshal.NativeMethodInfoPtr_SecureStringToGlobalAllocUnicode_Public_Static_IntPtr_SecureString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672148);
			Marshal.NativeMethodInfoPtr_StructureToPtr_Public_Static_Void_Object_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672149);
			Marshal.NativeMethodInfoPtr_StructureToPtr_Public_Static_Void_T_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672150);
			Marshal.NativeMethodInfoPtr_BufferToBSTR_Private_Static_IntPtr_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672151);
			Marshal.NativeMethodInfoPtr_UnsafeAddrOfPinnedArrayElement_Public_Static_IntPtr_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672152);
			Marshal.NativeMethodInfoPtr_UnsafeAddrOfPinnedArrayElement_Public_Static_IntPtr_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672153);
			Marshal.NativeMethodInfoPtr_WriteByte_Public_Static_Void_IntPtr_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672154);
			Marshal.NativeMethodInfoPtr_WriteInt16_Public_Static_Void_IntPtr_Int32_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672155);
			Marshal.NativeMethodInfoPtr_WriteInt32_Public_Static_Void_IntPtr_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672156);
			Marshal.NativeMethodInfoPtr_WriteInt64_Public_Static_Void_IntPtr_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672157);
			Marshal.NativeMethodInfoPtr_WriteIntPtr_Public_Static_Void_IntPtr_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672158);
			Marshal.NativeMethodInfoPtr_GetFunctionPointerForDelegateInternal_Private_Static_IntPtr_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672159);
			Marshal.NativeMethodInfoPtr_GetFunctionPointerForDelegate_Public_Static_IntPtr_TDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672160);
			Marshal.NativeMethodInfoPtr_GetCustomMarshalerInstance_Internal_Static_ICustomMarshaler_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal>.NativeClassPtr, 100672161);
		}

		// Token: 0x06004255 RID: 16981 RVA: 0x0000215C File Offset: 0x0000035C
		public Marshal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x06004256 RID: 16982 RVA: 0x00168150 File Offset: 0x00166350
		// (set) Token: 0x06004257 RID: 16983 RVA: 0x0016816E File Offset: 0x0016636E
		public unsafe static int SystemMaxDBCSCharSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Marshal.NativeFieldInfoPtr_SystemMaxDBCSCharSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Marshal.NativeFieldInfoPtr_SystemMaxDBCSCharSize, (void*)(&value));
			}
		}

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06004258 RID: 16984 RVA: 0x00168180 File Offset: 0x00166380
		// (set) Token: 0x06004259 RID: 16985 RVA: 0x0016819E File Offset: 0x0016639E
		public unsafe static int SystemDefaultCharSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Marshal.NativeFieldInfoPtr_SystemDefaultCharSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Marshal.NativeFieldInfoPtr_SystemDefaultCharSize, (void*)(&value));
			}
		}

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x0600425A RID: 16986 RVA: 0x001681B0 File Offset: 0x001663B0
		// (set) Token: 0x0600425B RID: 16987 RVA: 0x001681DB File Offset: 0x001663DB
		public unsafe static Dictionary<ValueTuple<Type, string>, ICustomMarshaler> MarshalerInstanceCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Marshal.NativeFieldInfoPtr_MarshalerInstanceCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ValueTuple<Type, string>, ICustomMarshaler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Marshal.NativeFieldInfoPtr_MarshalerInstanceCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x0600425C RID: 16988 RVA: 0x001681F0 File Offset: 0x001663F0
		// (set) Token: 0x0600425D RID: 16989 RVA: 0x0016821B File Offset: 0x0016641B
		public unsafe static Object MarshalerInstanceCacheLock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Marshal.NativeFieldInfoPtr_MarshalerInstanceCacheLock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Marshal.NativeFieldInfoPtr_MarshalerInstanceCacheLock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400378C RID: 14220
		private static readonly IntPtr NativeFieldInfoPtr_SystemMaxDBCSCharSize;

		// Token: 0x0400378D RID: 14221
		private static readonly IntPtr NativeFieldInfoPtr_SystemDefaultCharSize;

		// Token: 0x0400378E RID: 14222
		private static readonly IntPtr NativeFieldInfoPtr_MarshalerInstanceCache;

		// Token: 0x0400378F RID: 14223
		private static readonly IntPtr NativeFieldInfoPtr_MarshalerInstanceCacheLock;

		// Token: 0x04003790 RID: 14224
		private static readonly IntPtr NativeMethodInfoPtr_AllocHGlobal_Public_Static_IntPtr_IntPtr_0;

		// Token: 0x04003791 RID: 14225
		private static readonly IntPtr NativeMethodInfoPtr_AllocHGlobal_Public_Static_IntPtr_Int32_0;

		// Token: 0x04003792 RID: 14226
		private static readonly IntPtr NativeMethodInfoPtr_copy_to_unmanaged_Internal_Static_Void_Array_Int32_IntPtr_Int32_0;

		// Token: 0x04003793 RID: 14227
		private static readonly IntPtr NativeMethodInfoPtr_copy_to_unmanaged_fixed_Private_Static_Void_Array_Int32_IntPtr_Int32_ptr_Void_0;

		// Token: 0x04003794 RID: 14228
		private static readonly IntPtr NativeMethodInfoPtr_skip_fixed_Private_Static_Boolean_Array_Int32_0;

		// Token: 0x04003795 RID: 14229
		private static readonly IntPtr NativeMethodInfoPtr_copy_to_unmanaged_Internal_Static_Void_Il2CppStructArray_1_Byte_Int32_IntPtr_Int32_0;

		// Token: 0x04003796 RID: 14230
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Byte_Int32_IntPtr_Int32_0;

		// Token: 0x04003797 RID: 14231
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Int16_Int32_IntPtr_Int32_0;

		// Token: 0x04003798 RID: 14232
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Int32_Int32_IntPtr_Int32_0;

		// Token: 0x04003799 RID: 14233
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_Single_Int32_IntPtr_Int32_0;

		// Token: 0x0400379A RID: 14234
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_Il2CppStructArray_1_IntPtr_Int32_IntPtr_Int32_0;

		// Token: 0x0400379B RID: 14235
		private static readonly IntPtr NativeMethodInfoPtr_copy_from_unmanaged_Internal_Static_Void_IntPtr_Int32_Array_Int32_0;

		// Token: 0x0400379C RID: 14236
		private static readonly IntPtr NativeMethodInfoPtr_copy_from_unmanaged_fixed_Private_Static_Void_IntPtr_Int32_Array_Int32_ptr_Void_0;

		// Token: 0x0400379D RID: 14237
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x0400379E RID: 14238
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x0400379F RID: 14239
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Int32_Int32_Int32_0;

		// Token: 0x040037A0 RID: 14240
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_Single_Int32_Int32_0;

		// Token: 0x040037A1 RID: 14241
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_Void_IntPtr_Il2CppStructArray_1_IntPtr_Int32_Int32_0;

		// Token: 0x040037A2 RID: 14242
		private static readonly IntPtr NativeMethodInfoPtr_FreeBSTR_Public_Static_Void_IntPtr_0;

		// Token: 0x040037A3 RID: 14243
		private static readonly IntPtr NativeMethodInfoPtr_FreeCoTaskMem_Public_Static_Void_IntPtr_0;

		// Token: 0x040037A4 RID: 14244
		private static readonly IntPtr NativeMethodInfoPtr_FreeHGlobal_Public_Static_Void_IntPtr_0;

		// Token: 0x040037A5 RID: 14245
		private static readonly IntPtr NativeMethodInfoPtr_ClearBSTR_Private_Static_Void_IntPtr_0;

		// Token: 0x040037A6 RID: 14246
		private static readonly IntPtr NativeMethodInfoPtr_ZeroFreeBSTR_Public_Static_Void_IntPtr_0;

		// Token: 0x040037A7 RID: 14247
		private static readonly IntPtr NativeMethodInfoPtr_ClearUnicode_Private_Static_Void_IntPtr_0;

		// Token: 0x040037A8 RID: 14248
		private static readonly IntPtr NativeMethodInfoPtr_ZeroFreeGlobalAllocUnicode_Public_Static_Void_IntPtr_0;

		// Token: 0x040037A9 RID: 14249
		private static readonly IntPtr NativeMethodInfoPtr_GetHRForException_Public_Static_Int32_Exception_0;

		// Token: 0x040037AA RID: 14250
		private static readonly IntPtr NativeMethodInfoPtr_IsComObject_Public_Static_Boolean_Object_0;

		// Token: 0x040037AB RID: 14251
		private static readonly IntPtr NativeMethodInfoPtr_GetLastWin32Error_Public_Static_Int32_0;

		// Token: 0x040037AC RID: 14252
		private static readonly IntPtr NativeMethodInfoPtr_PtrToStringAnsi_Public_Static_String_IntPtr_0;

		// Token: 0x040037AD RID: 14253
		private static readonly IntPtr NativeMethodInfoPtr_PtrToStringAnsi_Public_Static_String_IntPtr_Int32_0;

		// Token: 0x040037AE RID: 14254
		private static readonly IntPtr NativeMethodInfoPtr_PtrToStringUTF8_Public_Static_String_IntPtr_0;

		// Token: 0x040037AF RID: 14255
		private static readonly IntPtr NativeMethodInfoPtr_PtrToStringAuto_Public_Static_String_IntPtr_0;

		// Token: 0x040037B0 RID: 14256
		private static readonly IntPtr NativeMethodInfoPtr_PtrToStringUni_Public_Static_String_IntPtr_0;

		// Token: 0x040037B1 RID: 14257
		private static readonly IntPtr NativeMethodInfoPtr_PtrToStringBSTR_Public_Static_String_IntPtr_0;

		// Token: 0x040037B2 RID: 14258
		private static readonly IntPtr NativeMethodInfoPtr_PtrToStructure_Public_Static_Object_IntPtr_Type_0;

		// Token: 0x040037B3 RID: 14259
		private static readonly IntPtr NativeMethodInfoPtr_PtrToStructure_Public_Static_T_IntPtr_0;

		// Token: 0x040037B4 RID: 14260
		private static readonly IntPtr NativeMethodInfoPtr_ReadByte_Public_Static_Byte_IntPtr_Int32_0;

		// Token: 0x040037B5 RID: 14261
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt16_Public_Static_Int16_IntPtr_Int32_0;

		// Token: 0x040037B6 RID: 14262
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt32_Public_Static_Int32_IntPtr_Int32_0;

		// Token: 0x040037B7 RID: 14263
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseInternal_Private_Static_Int32_IntPtr_0;

		// Token: 0x040037B8 RID: 14264
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Static_Int32_IntPtr_0;

		// Token: 0x040037B9 RID: 14265
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseComObjectInternal_Private_Static_Int32_Object_0;

		// Token: 0x040037BA RID: 14266
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseComObject_Public_Static_Int32_Object_0;

		// Token: 0x040037BB RID: 14267
		private static readonly IntPtr NativeMethodInfoPtr_SizeOf_Public_Static_Int32_Type_0;

		// Token: 0x040037BC RID: 14268
		private static readonly IntPtr NativeMethodInfoPtr_SizeOf_Public_Static_Int32_0;

		// Token: 0x040037BD RID: 14269
		private static readonly IntPtr NativeMethodInfoPtr_SizeOf_Public_Static_Int32_T_0;

		// Token: 0x040037BE RID: 14270
		private static readonly IntPtr NativeMethodInfoPtr_StringToBSTR_Public_Static_IntPtr_String_0;

		// Token: 0x040037BF RID: 14271
		private static readonly IntPtr NativeMethodInfoPtr_StringToHGlobalAnsi_Private_Static_IntPtr_ptr_Char_Int32_0;

		// Token: 0x040037C0 RID: 14272
		private static readonly IntPtr NativeMethodInfoPtr_StringToHGlobalAnsi_Public_Static_IntPtr_String_0;

		// Token: 0x040037C1 RID: 14273
		private static readonly IntPtr NativeMethodInfoPtr_StringToHGlobalUni_Private_Static_IntPtr_ptr_Char_Int32_0;

		// Token: 0x040037C2 RID: 14274
		private static readonly IntPtr NativeMethodInfoPtr_StringToHGlobalUni_Public_Static_IntPtr_String_0;

		// Token: 0x040037C3 RID: 14275
		private static readonly IntPtr NativeMethodInfoPtr_SecureStringToBSTR_Public_Static_IntPtr_SecureString_0;

		// Token: 0x040037C4 RID: 14276
		private static readonly IntPtr NativeMethodInfoPtr_SecureStringGlobalAllocator_Internal_Static_IntPtr_Int32_0;

		// Token: 0x040037C5 RID: 14277
		private static readonly IntPtr NativeMethodInfoPtr_SecureStringToUnicode_Internal_Static_IntPtr_SecureString_SecureStringAllocator_0;

		// Token: 0x040037C6 RID: 14278
		private static readonly IntPtr NativeMethodInfoPtr_SecureStringToGlobalAllocUnicode_Public_Static_IntPtr_SecureString_0;

		// Token: 0x040037C7 RID: 14279
		private static readonly IntPtr NativeMethodInfoPtr_StructureToPtr_Public_Static_Void_Object_IntPtr_Boolean_0;

		// Token: 0x040037C8 RID: 14280
		private static readonly IntPtr NativeMethodInfoPtr_StructureToPtr_Public_Static_Void_T_IntPtr_Boolean_0;

		// Token: 0x040037C9 RID: 14281
		private static readonly IntPtr NativeMethodInfoPtr_BufferToBSTR_Private_Static_IntPtr_ptr_Char_Int32_0;

		// Token: 0x040037CA RID: 14282
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeAddrOfPinnedArrayElement_Public_Static_IntPtr_Array_Int32_0;

		// Token: 0x040037CB RID: 14283
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeAddrOfPinnedArrayElement_Public_Static_IntPtr_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x040037CC RID: 14284
		private static readonly IntPtr NativeMethodInfoPtr_WriteByte_Public_Static_Void_IntPtr_Int32_Byte_0;

		// Token: 0x040037CD RID: 14285
		private static readonly IntPtr NativeMethodInfoPtr_WriteInt16_Public_Static_Void_IntPtr_Int32_Int16_0;

		// Token: 0x040037CE RID: 14286
		private static readonly IntPtr NativeMethodInfoPtr_WriteInt32_Public_Static_Void_IntPtr_Int32_Int32_0;

		// Token: 0x040037CF RID: 14287
		private static readonly IntPtr NativeMethodInfoPtr_WriteInt64_Public_Static_Void_IntPtr_Int32_Int64_0;

		// Token: 0x040037D0 RID: 14288
		private static readonly IntPtr NativeMethodInfoPtr_WriteIntPtr_Public_Static_Void_IntPtr_Int32_IntPtr_0;

		// Token: 0x040037D1 RID: 14289
		private static readonly IntPtr NativeMethodInfoPtr_GetFunctionPointerForDelegateInternal_Private_Static_IntPtr_Delegate_0;

		// Token: 0x040037D2 RID: 14290
		private static readonly IntPtr NativeMethodInfoPtr_GetFunctionPointerForDelegate_Public_Static_IntPtr_TDelegate_0;

		// Token: 0x040037D3 RID: 14291
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomMarshalerInstance_Internal_Static_ICustomMarshaler_Type_String_0;

		// Token: 0x02000545 RID: 1349
		public sealed class SecureStringAllocator : MulticastDelegate
		{
			// Token: 0x0600425E RID: 16990 RVA: 0x00168230 File Offset: 0x00166430
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1335203, RefRangeEnd = 1335205, XrefRangeStart = 1335197, XrefRangeEnd = 1335203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SecureStringAllocator(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Marshal.SecureStringAllocator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.SecureStringAllocator.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600425F RID: 16991 RVA: 0x001682A8 File Offset: 0x001664A8
			[CallerCount(0)]
			public unsafe IntPtr Invoke(int len)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref len;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.SecureStringAllocator.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004260 RID: 16992 RVA: 0x0016830A File Offset: 0x0016650A
			// Note: this type is marked as 'beforefieldinit'.
			static SecureStringAllocator()
			{
				Il2CppClassPointerStore<Marshal.SecureStringAllocator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Marshal>.NativeClassPtr, "SecureStringAllocator");
				Marshal.SecureStringAllocator.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal.SecureStringAllocator>.NativeClassPtr, 100672163);
				Marshal.SecureStringAllocator.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal.SecureStringAllocator>.NativeClassPtr, 100672164);
			}

			// Token: 0x06004261 RID: 16993 RVA: 0x00005EF1 File Offset: 0x000040F1
			public SecureStringAllocator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06004262 RID: 16994 RVA: 0x00168348 File Offset: 0x00166548
			public static implicit operator Marshal.SecureStringAllocator(Func<int, IntPtr> A_0)
			{
				return DelegateSupport.ConvertDelegate<Marshal.SecureStringAllocator>(A_0);
			}

			// Token: 0x06004263 RID: 16995 RVA: 0x00168350 File Offset: 0x00166550
			public static Marshal.SecureStringAllocator operator +(Marshal.SecureStringAllocator A_0, Marshal.SecureStringAllocator A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Marshal.SecureStringAllocator>();
			}

			// Token: 0x06004264 RID: 16996 RVA: 0x0016835E File Offset: 0x0016655E
			public static Marshal.SecureStringAllocator operator -(Marshal.SecureStringAllocator A_0, Marshal.SecureStringAllocator A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Marshal.SecureStringAllocator>();
				}
				return delegate2;
			}

			// Token: 0x040037D4 RID: 14292
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040037D5 RID: 14293
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_IntPtr_Int32_0;
		}

		// Token: 0x02000546 RID: 1350
		public class MarshalerInstanceKeyComparer : Object
		{
			// Token: 0x06004265 RID: 16997 RVA: 0x00168370 File Offset: 0x00166570
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335205, XrefRangeEnd = 1335208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Equals(ValueTuple<Type, string> lhs, ValueTuple<Type, string> rhs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.MarshalerInstanceKeyComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ValueTuple_2_Type_String_ValueTuple_2_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06004266 RID: 16998 RVA: 0x001683FC File Offset: 0x001665FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335208, XrefRangeEnd = 1335211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int GetHashCode(ValueTuple<Type, string> key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.MarshalerInstanceKeyComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_ValueTuple_2_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06004267 RID: 16999 RVA: 0x00168468 File Offset: 0x00166668
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MarshalerInstanceKeyComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Marshal.MarshalerInstanceKeyComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.MarshalerInstanceKeyComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004268 RID: 17000 RVA: 0x001684B4 File Offset: 0x001666B4
			// Note: this type is marked as 'beforefieldinit'.
			static MarshalerInstanceKeyComparer()
			{
				Il2CppClassPointerStore<Marshal.MarshalerInstanceKeyComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Marshal>.NativeClassPtr, "MarshalerInstanceKeyComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Marshal.MarshalerInstanceKeyComparer>.NativeClassPtr);
				Marshal.MarshalerInstanceKeyComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ValueTuple_2_Type_String_ValueTuple_2_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal.MarshalerInstanceKeyComparer>.NativeClassPtr, 100672165);
				Marshal.MarshalerInstanceKeyComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_ValueTuple_2_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal.MarshalerInstanceKeyComparer>.NativeClassPtr, 100672166);
				Marshal.MarshalerInstanceKeyComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal.MarshalerInstanceKeyComparer>.NativeClassPtr, 100672167);
			}

			// Token: 0x06004269 RID: 17001 RVA: 0x0000215C File Offset: 0x0000035C
			public MarshalerInstanceKeyComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040037D6 RID: 14294
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ValueTuple_2_Type_String_ValueTuple_2_Type_String_0;

			// Token: 0x040037D7 RID: 14295
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_ValueTuple_2_Type_String_0;

			// Token: 0x040037D8 RID: 14296
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000547 RID: 1351
		[ObfuscatedName("System.Runtime.InteropServices.Marshal/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique : Object
		{
			// Token: 0x0600426A RID: 17002 RVA: 0x0016851C File Offset: 0x0016671C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600426B RID: 17003 RVA: 0x00168568 File Offset: 0x00166768
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1335211, XrefRangeEnd = 1335221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Dictionary<ValueTuple<Type, string>, ICustomMarshaler> _GetCustomMarshalerInstance_b__201_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique.NativeMethodInfoPtr__GetCustomMarshalerInstance_b__201_0_Internal_Dictionary_2_ValueTuple_2_Type_String_ICustomMarshaler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<ValueTuple<Type, string>, ICustomMarshaler>>(intPtr3) : null;
			}

			// Token: 0x0600426C RID: 17004 RVA: 0x001685C0 File Offset: 0x001667C0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique()
			{
				Il2CppClassPointerStore<Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Marshal>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique>.NativeClassPtr);
				Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique>.NativeClassPtr, "<>9");
				Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique.NativeFieldInfoPtr___9__201_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique>.NativeClassPtr, "<>9__201_0");
				Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique>.NativeClassPtr, 100672169);
				Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique.NativeMethodInfoPtr__GetCustomMarshalerInstance_b__201_0_Internal_Dictionary_2_ValueTuple_2_Type_String_ICustomMarshaler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique>.NativeClassPtr, 100672170);
			}

			// Token: 0x0600426D RID: 17005 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000FCA RID: 4042
			// (get) Token: 0x0600426E RID: 17006 RVA: 0x0016863C File Offset: 0x0016683C
			// (set) Token: 0x0600426F RID: 17007 RVA: 0x00168667 File Offset: 0x00166867
			public unsafe static Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000FCB RID: 4043
			// (get) Token: 0x06004270 RID: 17008 RVA: 0x0016867C File Offset: 0x0016687C
			// (set) Token: 0x06004271 RID: 17009 RVA: 0x001686A7 File Offset: 0x001668A7
			public unsafe static Func<Dictionary<ValueTuple<Type, string>, ICustomMarshaler>> __9__201_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique.NativeFieldInfoPtr___9__201_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Dictionary<ValueTuple<Type, string>, ICustomMarshaler>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Marshal.ObjectCompilerGeneratedNPrivateSealedObFu1Di2VaTy2StICUnique.NativeFieldInfoPtr___9__201_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040037D9 RID: 14297
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040037DA RID: 14298
			private static readonly IntPtr NativeFieldInfoPtr___9__201_0;

			// Token: 0x040037DB RID: 14299
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040037DC RID: 14300
			private static readonly IntPtr NativeMethodInfoPtr__GetCustomMarshalerInstance_b__201_0_Internal_Dictionary_2_ValueTuple_2_Type_String_ICustomMarshaler_0;
		}

		// Token: 0x02000548 RID: 1352
		private sealed class MethodInfoStoreGeneric_PtrToStructure_Public_Static_T_IntPtr_0<T>
		{
			// Token: 0x040037DD RID: 14301
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Marshal.NativeMethodInfoPtr_PtrToStructure_Public_Static_T_IntPtr_0, Il2CppClassPointerStore<Marshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000549 RID: 1353
		private sealed class MethodInfoStoreGeneric_SizeOf_Public_Static_Int32_0<T>
		{
			// Token: 0x040037DE RID: 14302
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Marshal.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_0, Il2CppClassPointerStore<Marshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200054A RID: 1354
		private sealed class MethodInfoStoreGeneric_SizeOf_Public_Static_Int32_T_0<T>
		{
			// Token: 0x040037DF RID: 14303
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Marshal.NativeMethodInfoPtr_SizeOf_Public_Static_Int32_T_0, Il2CppClassPointerStore<Marshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200054B RID: 1355
		private sealed class MethodInfoStoreGeneric_StructureToPtr_Public_Static_Void_T_IntPtr_Boolean_0<T>
		{
			// Token: 0x040037E0 RID: 14304
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Marshal.NativeMethodInfoPtr_StructureToPtr_Public_Static_Void_T_IntPtr_Boolean_0, Il2CppClassPointerStore<Marshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200054C RID: 1356
		private sealed class MethodInfoStoreGeneric_UnsafeAddrOfPinnedArrayElement_Public_Static_IntPtr_Il2CppArrayBase_1_T_Int32_0<T>
		{
			// Token: 0x040037E1 RID: 14305
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Marshal.NativeMethodInfoPtr_UnsafeAddrOfPinnedArrayElement_Public_Static_IntPtr_Il2CppArrayBase_1_T_Int32_0, Il2CppClassPointerStore<Marshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200054D RID: 1357
		private sealed class MethodInfoStoreGeneric_GetFunctionPointerForDelegate_Public_Static_IntPtr_TDelegate_0<TDelegate>
		{
			// Token: 0x040037E2 RID: 14306
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Marshal.NativeMethodInfoPtr_GetFunctionPointerForDelegate_Public_Static_IntPtr_TDelegate_0, Il2CppClassPointerStore<Marshal>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TDelegate>.NativeClassPtr)) }))));
		}
	}
}
