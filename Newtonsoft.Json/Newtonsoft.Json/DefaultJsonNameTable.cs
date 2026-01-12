using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json
{
	// Token: 0x0200000C RID: 12
	public class DefaultJsonNameTable : JsonNameTable
	{
		// Token: 0x0600001A RID: 26 RVA: 0x0000257C File Offset: 0x0000077C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 878189, RefRangeEnd = 878191, XrefRangeStart = 878184, XrefRangeEnd = 878189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultJsonNameTable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultJsonNameTable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000025C8 File Offset: 0x000007C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878191, XrefRangeEnd = 878201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string Get(Il2CppStructArray<char> key, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultJsonNameTable.NativeMethodInfoPtr_Get_Public_Virtual_String_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000265C File Offset: 0x0000085C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 878210, RefRangeEnd = 878211, XrefRangeStart = 878201, XrefRangeEnd = 878210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Add(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultJsonNameTable.NativeMethodInfoPtr_Add_Public_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000026C0 File Offset: 0x000008C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 878228, RefRangeEnd = 878229, XrefRangeStart = 878211, XrefRangeEnd = 878228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string AddEntry(string str, int hashCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultJsonNameTable.NativeMethodInfoPtr_AddEntry_Private_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002738 File Offset: 0x00000938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878229, XrefRangeEnd = 878238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Grow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultJsonNameTable.NativeMethodInfoPtr_Grow_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000277C File Offset: 0x0000097C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TextEquals(string str1, Il2CppStructArray<char> str2, int str2Start, int str2Length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(str2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref str2Start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref str2Length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultJsonNameTable.NativeMethodInfoPtr_TextEquals_Private_Static_Boolean_String_Il2CppStructArray_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002814 File Offset: 0x00000A14
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultJsonNameTable()
		{
			Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "DefaultJsonNameTable");
			DefaultJsonNameTable.NativeFieldInfoPtr_HashCodeRandomizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr, "HashCodeRandomizer");
			DefaultJsonNameTable.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr, "_count");
			DefaultJsonNameTable.NativeFieldInfoPtr__entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr, "_entries");
			DefaultJsonNameTable.NativeFieldInfoPtr__mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr, "_mask");
			DefaultJsonNameTable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr, 100663305);
			DefaultJsonNameTable.NativeMethodInfoPtr_Get_Public_Virtual_String_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr, 100663306);
			DefaultJsonNameTable.NativeMethodInfoPtr_Add_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr, 100663307);
			DefaultJsonNameTable.NativeMethodInfoPtr_AddEntry_Private_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr, 100663308);
			DefaultJsonNameTable.NativeMethodInfoPtr_Grow_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr, 100663309);
			DefaultJsonNameTable.NativeMethodInfoPtr_TextEquals_Private_Static_Boolean_String_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr, 100663310);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002902 File Offset: 0x00000B02
		public DefaultJsonNameTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000022 RID: 34 RVA: 0x0000290C File Offset: 0x00000B0C
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000292A File Offset: 0x00000B2A
		public unsafe static int HashCodeRandomizer
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DefaultJsonNameTable.NativeFieldInfoPtr_HashCodeRandomizer, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultJsonNameTable.NativeFieldInfoPtr_HashCodeRandomizer, (void*)(&value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000024 RID: 36 RVA: 0x0000293C File Offset: 0x00000B3C
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002964 File Offset: 0x00000B64
		public unsafe int _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.NativeFieldInfoPtr__count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.NativeFieldInfoPtr__count)) = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002988 File Offset: 0x00000B88
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000029BC File Offset: 0x00000BBC
		public unsafe Il2CppReferenceArray<DefaultJsonNameTable.Entry> _entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.NativeFieldInfoPtr__entries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DefaultJsonNameTable.Entry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.NativeFieldInfoPtr__entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000029E4 File Offset: 0x00000BE4
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002A0C File Offset: 0x00000C0C
		public unsafe int _mask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.NativeFieldInfoPtr__mask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.NativeFieldInfoPtr__mask)) = value;
			}
		}

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr_HashCodeRandomizer;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr__entries;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr__mask;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Virtual_String_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_String_String_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_AddEntry_Private_String_String_Int32_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_Grow_Private_Void_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_TextEquals_Private_Static_Boolean_String_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x0200000D RID: 13
		public class Entry : Object
		{
			// Token: 0x0600002A RID: 42 RVA: 0x00002A30 File Offset: 0x00000C30
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 506592, RefRangeEnd = 506610, XrefRangeStart = 506592, XrefRangeEnd = 506610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Entry(string value, int hashCode, DefaultJsonNameTable.Entry next)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultJsonNameTable.Entry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashCode;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(next);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultJsonNameTable.Entry.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Entry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600002B RID: 43 RVA: 0x00002AC0 File Offset: 0x00000CC0
			// Note: this type is marked as 'beforefieldinit'.
			static Entry()
			{
				Il2CppClassPointerStore<DefaultJsonNameTable.Entry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultJsonNameTable>.NativeClassPtr, "Entry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultJsonNameTable.Entry>.NativeClassPtr);
				DefaultJsonNameTable.Entry.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultJsonNameTable.Entry>.NativeClassPtr, "Value");
				DefaultJsonNameTable.Entry.NativeFieldInfoPtr_HashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultJsonNameTable.Entry>.NativeClassPtr, "HashCode");
				DefaultJsonNameTable.Entry.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultJsonNameTable.Entry>.NativeClassPtr, "Next");
				DefaultJsonNameTable.Entry.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Entry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultJsonNameTable.Entry>.NativeClassPtr, 100663311);
			}

			// Token: 0x0600002C RID: 44 RVA: 0x00002B3B File Offset: 0x00000D3B
			public Entry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x0600002D RID: 45 RVA: 0x00002B44 File Offset: 0x00000D44
			// (set) Token: 0x0600002E RID: 46 RVA: 0x00002B6D File Offset: 0x00000D6D
			public unsafe string Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.Entry.NativeFieldInfoPtr_Value);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.Entry.NativeFieldInfoPtr_Value), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x0600002F RID: 47 RVA: 0x00002B94 File Offset: 0x00000D94
			// (set) Token: 0x06000030 RID: 48 RVA: 0x00002BBC File Offset: 0x00000DBC
			public unsafe int HashCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.Entry.NativeFieldInfoPtr_HashCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.Entry.NativeFieldInfoPtr_HashCode)) = value;
				}
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x06000031 RID: 49 RVA: 0x00002BE0 File Offset: 0x00000DE0
			// (set) Token: 0x06000032 RID: 50 RVA: 0x00002C14 File Offset: 0x00000E14
			public unsafe DefaultJsonNameTable.Entry Next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.Entry.NativeFieldInfoPtr_Next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultJsonNameTable.Entry>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultJsonNameTable.Entry.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000024 RID: 36
			private static readonly IntPtr NativeFieldInfoPtr_Value;

			// Token: 0x04000025 RID: 37
			private static readonly IntPtr NativeFieldInfoPtr_HashCode;

			// Token: 0x04000026 RID: 38
			private static readonly IntPtr NativeFieldInfoPtr_Next;

			// Token: 0x04000027 RID: 39
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Entry_0;
		}
	}
}
