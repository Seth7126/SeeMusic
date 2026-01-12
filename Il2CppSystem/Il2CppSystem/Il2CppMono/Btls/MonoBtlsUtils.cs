using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text;

namespace Il2CppMono.Btls
{
	// Token: 0x0200008A RID: 138
	public static class MonoBtlsUtils : Object
	{
		// Token: 0x06000567 RID: 1383 RVA: 0x0001CA20 File Offset: 0x0001AC20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 564820, XrefRangeEnd = 564821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Compare(Il2CppStructArray<byte> a, Il2CppStructArray<byte> b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsUtils.NativeMethodInfoPtr_Compare_Public_Static_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0001CA90 File Offset: 0x0001AC90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 564918, RefRangeEnd = 564920, XrefRangeStart = 564821, XrefRangeEnd = 564918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AppendEntry(StringBuilder sb, MonoBtlsX509Name name, int index, string separator, bool quotes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(separator);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quotes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsUtils.NativeMethodInfoPtr_AppendEntry_Private_Static_Boolean_StringBuilder_MonoBtlsX509Name_Int32_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0001CB40 File Offset: 0x0001AD40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 564944, RefRangeEnd = 564945, XrefRangeStart = 564920, XrefRangeEnd = 564944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatName(MonoBtlsX509Name name, bool reversed, string separator, bool quotes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reversed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(separator);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quotes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsUtils.NativeMethodInfoPtr_FormatName_Public_Static_String_MonoBtlsX509Name_Boolean_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001CBD4 File Offset: 0x0001ADD4
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsUtils()
		{
			Il2CppClassPointerStore<MonoBtlsUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsUtils>.NativeClassPtr);
			MonoBtlsUtils.NativeFieldInfoPtr_emailOid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsUtils>.NativeClassPtr, "emailOid");
			MonoBtlsUtils.NativeMethodInfoPtr_Compare_Public_Static_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsUtils>.NativeClassPtr, 100663919);
			MonoBtlsUtils.NativeMethodInfoPtr_AppendEntry_Private_Static_Boolean_StringBuilder_MonoBtlsX509Name_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsUtils>.NativeClassPtr, 100663920);
			MonoBtlsUtils.NativeMethodInfoPtr_FormatName_Public_Static_String_MonoBtlsX509Name_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsUtils>.NativeClassPtr, 100663921);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0000257C File Offset: 0x0000077C
		public MonoBtlsUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0001CC54 File Offset: 0x0001AE54
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x0001CC7F File Offset: 0x0001AE7F
		public unsafe static Il2CppStructArray<byte> emailOid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoBtlsUtils.NativeFieldInfoPtr_emailOid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoBtlsUtils.NativeFieldInfoPtr_emailOid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeFieldInfoPtr_emailOid;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr_AppendEntry_Private_Static_Boolean_StringBuilder_MonoBtlsX509Name_Int32_String_Boolean_0;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_FormatName_Public_Static_String_MonoBtlsX509Name_Boolean_String_Boolean_0;
	}
}
