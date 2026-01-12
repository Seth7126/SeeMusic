using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Assertions
{
	// Token: 0x020009E8 RID: 2536
	public class AssertionMessageUtil : Object
	{
		// Token: 0x0600359B RID: 13723 RVA: 0x000AE594 File Offset: 0x000AC794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847211, XrefRangeEnd = 847230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMessage(string failureMessage)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(failureMessage);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssertionMessageUtil.NativeMethodInfoPtr_GetMessage_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x000AE5E8 File Offset: 0x000AC7E8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 847275, RefRangeEnd = 847281, XrefRangeStart = 847230, XrefRangeEnd = 847275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMessage(string failureMessage, string expected)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(failureMessage);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expected);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssertionMessageUtil.NativeMethodInfoPtr_GetMessage_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600359D RID: 13725 RVA: 0x000AE654 File Offset: 0x000AC854
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 847319, RefRangeEnd = 847325, XrefRangeStart = 847281, XrefRangeEnd = 847319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetEqualityMessage(Object actual, Object expected, bool expectEqual)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(actual);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectEqual;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssertionMessageUtil.NativeMethodInfoPtr_GetEqualityMessage_Public_Static_String_Object_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600359E RID: 13726 RVA: 0x000AE6D4 File Offset: 0x000AC8D4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 847352, RefRangeEnd = 847356, XrefRangeStart = 847325, XrefRangeEnd = 847352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string NullFailureMessage(Object value, bool expectNull)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssertionMessageUtil.NativeMethodInfoPtr_NullFailureMessage_Public_Static_String_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600359F RID: 13727 RVA: 0x000AE73C File Offset: 0x000AC93C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 847356, XrefRangeEnd = 847365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BooleanFailureMessage(bool expected)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expected;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssertionMessageUtil.NativeMethodInfoPtr_BooleanFailureMessage_Public_Static_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060035A0 RID: 13728 RVA: 0x000AE78C File Offset: 0x000AC98C
		// Note: this type is marked as 'beforefieldinit'.
		static AssertionMessageUtil()
		{
			Il2CppClassPointerStore<AssertionMessageUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Assertions", "AssertionMessageUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssertionMessageUtil>.NativeClassPtr);
			AssertionMessageUtil.NativeMethodInfoPtr_GetMessage_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssertionMessageUtil>.NativeClassPtr, 100667295);
			AssertionMessageUtil.NativeMethodInfoPtr_GetMessage_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssertionMessageUtil>.NativeClassPtr, 100667296);
			AssertionMessageUtil.NativeMethodInfoPtr_GetEqualityMessage_Public_Static_String_Object_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssertionMessageUtil>.NativeClassPtr, 100667297);
			AssertionMessageUtil.NativeMethodInfoPtr_NullFailureMessage_Public_Static_String_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssertionMessageUtil>.NativeClassPtr, 100667298);
			AssertionMessageUtil.NativeMethodInfoPtr_BooleanFailureMessage_Public_Static_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssertionMessageUtil>.NativeClassPtr, 100667299);
		}

		// Token: 0x060035A1 RID: 13729 RVA: 0x000039F2 File Offset: 0x00001BF2
		public AssertionMessageUtil(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002333 RID: 9011
		private static readonly IntPtr NativeMethodInfoPtr_GetMessage_Public_Static_String_String_0;

		// Token: 0x04002334 RID: 9012
		private static readonly IntPtr NativeMethodInfoPtr_GetMessage_Public_Static_String_String_String_0;

		// Token: 0x04002335 RID: 9013
		private static readonly IntPtr NativeMethodInfoPtr_GetEqualityMessage_Public_Static_String_Object_Object_Boolean_0;

		// Token: 0x04002336 RID: 9014
		private static readonly IntPtr NativeMethodInfoPtr_NullFailureMessage_Public_Static_String_Object_Boolean_0;

		// Token: 0x04002337 RID: 9015
		private static readonly IntPtr NativeMethodInfoPtr_BooleanFailureMessage_Public_Static_String_Boolean_0;
	}
}
