using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000FC RID: 252
	public class KeyHelper : Object
	{
		// Token: 0x06001511 RID: 5393 RVA: 0x00077004 File Offset: 0x00075204
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 514259, RefRangeEnd = 514294, XrefRangeStart = 514249, XrefRangeEnd = 514259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddField(StringBuilder sb, int n, string val)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(val);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x0007707C File Offset: 0x0007527C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 514304, RefRangeEnd = 514312, XrefRangeStart = 514294, XrefRangeEnd = 514304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddField(StringBuilder sb, int n, string val, string def)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(val);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(def);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x0007710C File Offset: 0x0007530C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 514314, RefRangeEnd = 514324, XrefRangeStart = 514312, XrefRangeEnd = 514314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddField(StringBuilder sb, int n, bool val)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0007717C File Offset: 0x0007537C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 514326, RefRangeEnd = 514328, XrefRangeStart = 514324, XrefRangeEnd = 514326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddField(StringBuilder sb, int n, bool val, bool def)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref def;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x00077200 File Offset: 0x00075400
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 514336, RefRangeEnd = 514338, XrefRangeStart = 514328, XrefRangeEnd = 514336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddField(StringBuilder sb, int n, int val, int def)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref def;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x00077284 File Offset: 0x00075484
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 514349, RefRangeEnd = 514356, XrefRangeStart = 514338, XrefRangeEnd = 514349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddField(StringBuilder sb, int n, Type val)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x000772FC File Offset: 0x000754FC
		// Note: this type is marked as 'beforefieldinit'.
		static KeyHelper()
		{
			Il2CppClassPointerStore<KeyHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "KeyHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyHelper>.NativeClassPtr);
			KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyHelper>.NativeClassPtr, 100666361);
			KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyHelper>.NativeClassPtr, 100666362);
			KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyHelper>.NativeClassPtr, 100666363);
			KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyHelper>.NativeClassPtr, 100666364);
			KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyHelper>.NativeClassPtr, 100666365);
			KeyHelper.NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyHelper>.NativeClassPtr, 100666366);
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x000021EC File Offset: 0x000003EC
		public KeyHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011D5 RID: 4565
		private static readonly IntPtr NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_String_0;

		// Token: 0x040011D6 RID: 4566
		private static readonly IntPtr NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_String_String_0;

		// Token: 0x040011D7 RID: 4567
		private static readonly IntPtr NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Boolean_0;

		// Token: 0x040011D8 RID: 4568
		private static readonly IntPtr NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Boolean_Boolean_0;

		// Token: 0x040011D9 RID: 4569
		private static readonly IntPtr NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Int32_Int32_0;

		// Token: 0x040011DA RID: 4570
		private static readonly IntPtr NativeMethodInfoPtr_AddField_Public_Static_Void_StringBuilder_Int32_Type_0;
	}
}
