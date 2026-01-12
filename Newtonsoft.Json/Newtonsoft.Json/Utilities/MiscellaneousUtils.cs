using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text.RegularExpressions;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000096 RID: 150
	public static class MiscellaneousUtils : Object
	{
		// Token: 0x06000708 RID: 1800 RVA: 0x000270B4 File Offset: 0x000252B4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 885974, RefRangeEnd = 885980, XrefRangeStart = 885962, XrefRangeEnd = 885974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ValueEquals(Object objA, Object objB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objB);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiscellaneousUtils.NativeMethodInfoPtr_ValueEquals_Public_Static_Boolean_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00027124 File Offset: 0x00025324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885980, XrefRangeEnd = 885993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(string paramName, Object actualValue, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(paramName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actualValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiscellaneousUtils.NativeMethodInfoPtr_CreateArgumentOutOfRangeException_Public_Static_ArgumentOutOfRangeException_String_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentOutOfRangeException>(intPtr3) : null;
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x000271B4 File Offset: 0x000253B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885993, XrefRangeEnd = 885999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiscellaneousUtils.NativeMethodInfoPtr_ToString_Public_Static_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00027208 File Offset: 0x00025408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885999, XrefRangeEnd = 886002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ByteArrayCompare(Il2CppStructArray<byte> a1, Il2CppStructArray<byte> a2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiscellaneousUtils.NativeMethodInfoPtr_ByteArrayCompare_Public_Static_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00027278 File Offset: 0x00025478
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886009, RefRangeEnd = 886011, XrefRangeStart = 886002, XrefRangeEnd = 886009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPrefix(string qualifiedName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(qualifiedName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiscellaneousUtils.NativeMethodInfoPtr_GetPrefix_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000272CC File Offset: 0x000254CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886018, RefRangeEnd = 886020, XrefRangeStart = 886011, XrefRangeEnd = 886018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetLocalName(string qualifiedName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(qualifiedName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiscellaneousUtils.NativeMethodInfoPtr_GetLocalName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00027320 File Offset: 0x00025520
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 886028, RefRangeEnd = 886029, XrefRangeStart = 886020, XrefRangeEnd = 886028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetQualifiedNameParts(string qualifiedName, out string prefix, out string localName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(qualifiedName);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(MiscellaneousUtils.NativeMethodInfoPtr_GetQualifiedNameParts_Public_Static_Void_String_byref_String_byref_String_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			prefix = IL2CPP.Il2CppStringToManaged(intPtr);
			localName = IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x000273B8 File Offset: 0x000255B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 886034, RefRangeEnd = 886036, XrefRangeStart = 886029, XrefRangeEnd = 886034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegexOptions GetRegexOptions(string optionsText)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(optionsText);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiscellaneousUtils.NativeMethodInfoPtr_GetRegexOptions_Internal_Static_RegexOptions_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00027410 File Offset: 0x00025610
		// Note: this type is marked as 'beforefieldinit'.
		static MiscellaneousUtils()
		{
			Il2CppClassPointerStore<MiscellaneousUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "MiscellaneousUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiscellaneousUtils>.NativeClassPtr);
			MiscellaneousUtils.NativeMethodInfoPtr_ValueEquals_Public_Static_Boolean_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiscellaneousUtils>.NativeClassPtr, 100664167);
			MiscellaneousUtils.NativeMethodInfoPtr_CreateArgumentOutOfRangeException_Public_Static_ArgumentOutOfRangeException_String_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiscellaneousUtils>.NativeClassPtr, 100664168);
			MiscellaneousUtils.NativeMethodInfoPtr_ToString_Public_Static_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiscellaneousUtils>.NativeClassPtr, 100664169);
			MiscellaneousUtils.NativeMethodInfoPtr_ByteArrayCompare_Public_Static_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiscellaneousUtils>.NativeClassPtr, 100664170);
			MiscellaneousUtils.NativeMethodInfoPtr_GetPrefix_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiscellaneousUtils>.NativeClassPtr, 100664171);
			MiscellaneousUtils.NativeMethodInfoPtr_GetLocalName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiscellaneousUtils>.NativeClassPtr, 100664172);
			MiscellaneousUtils.NativeMethodInfoPtr_GetQualifiedNameParts_Public_Static_Void_String_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiscellaneousUtils>.NativeClassPtr, 100664173);
			MiscellaneousUtils.NativeMethodInfoPtr_GetRegexOptions_Internal_Static_RegexOptions_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiscellaneousUtils>.NativeClassPtr, 100664174);
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00002B3B File Offset: 0x00000D3B
		public MiscellaneousUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000593 RID: 1427
		private static readonly IntPtr NativeMethodInfoPtr_ValueEquals_Public_Static_Boolean_Object_Object_0;

		// Token: 0x04000594 RID: 1428
		private static readonly IntPtr NativeMethodInfoPtr_CreateArgumentOutOfRangeException_Public_Static_ArgumentOutOfRangeException_String_Object_String_0;

		// Token: 0x04000595 RID: 1429
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Object_0;

		// Token: 0x04000596 RID: 1430
		private static readonly IntPtr NativeMethodInfoPtr_ByteArrayCompare_Public_Static_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000597 RID: 1431
		private static readonly IntPtr NativeMethodInfoPtr_GetPrefix_Public_Static_String_String_0;

		// Token: 0x04000598 RID: 1432
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalName_Public_Static_String_String_0;

		// Token: 0x04000599 RID: 1433
		private static readonly IntPtr NativeMethodInfoPtr_GetQualifiedNameParts_Public_Static_Void_String_byref_String_byref_String_0;

		// Token: 0x0400059A RID: 1434
		private static readonly IntPtr NativeMethodInfoPtr_GetRegexOptions_Internal_Static_RegexOptions_String_0;
	}
}
