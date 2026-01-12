using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax
{
	// Token: 0x0200002D RID: 45
	public sealed class NameTable : Object
	{
		// Token: 0x06000206 RID: 518 RVA: 0x0000E4D0 File Offset: 0x0000C6D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964203, XrefRangeEnd = 964208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameTable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameTable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameTable.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000E51C File Offset: 0x0000C71C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964208, XrefRangeEnd = 964217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Name Add(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameTable.NativeMethodInfoPtr_Add_Public_Name_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000E58C File Offset: 0x0000C78C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964217, XrefRangeEnd = 964228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Name Add(string key, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameTable.NativeMethodInfoPtr_Add_Public_Name_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000E60C File Offset: 0x0000C80C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964228, XrefRangeEnd = 964232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(Name name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameTable.NativeMethodInfoPtr_Add_Internal_Void_Name_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000E668 File Offset: 0x0000C868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964232, XrefRangeEnd = 964234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ComputeHashCode(string key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameTable.NativeMethodInfoPtr_ComputeHashCode_Private_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000E6C0 File Offset: 0x0000C8C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964234, XrefRangeEnd = 964235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ComputeHashCode(string key, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameTable.NativeMethodInfoPtr_ComputeHashCode_Private_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000E72C File Offset: 0x0000C92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964235, XrefRangeEnd = 964238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Equals(string candidate, string key, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(candidate);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameTable.NativeMethodInfoPtr_Equals_Private_Static_Boolean_String_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000E7B0 File Offset: 0x0000C9B0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 964254, RefRangeEnd = 964260, XrefRangeStart = 964238, XrefRangeEnd = 964254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Name AddEntry(Name name, int hashCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameTable.NativeMethodInfoPtr_AddEntry_Private_Name_Name_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000E830 File Offset: 0x0000CA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 964260, XrefRangeEnd = 964268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Grow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameTable.NativeMethodInfoPtr_Grow_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000E874 File Offset: 0x0000CA74
		// Note: this type is marked as 'beforefieldinit'.
		static NameTable()
		{
			Il2CppClassPointerStore<NameTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Syntax", "NameTable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NameTable>.NativeClassPtr);
			NameTable.NativeFieldInfoPtr__entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameTable>.NativeClassPtr, "_entries");
			NameTable.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameTable>.NativeClassPtr, "_count");
			NameTable.NativeFieldInfoPtr__mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameTable>.NativeClassPtr, "_mask");
			NameTable.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameTable>.NativeClassPtr, 100663608);
			NameTable.NativeMethodInfoPtr_Add_Public_Name_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameTable>.NativeClassPtr, 100663609);
			NameTable.NativeMethodInfoPtr_Add_Public_Name_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameTable>.NativeClassPtr, 100663610);
			NameTable.NativeMethodInfoPtr_Add_Internal_Void_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameTable>.NativeClassPtr, 100663611);
			NameTable.NativeMethodInfoPtr_ComputeHashCode_Private_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameTable>.NativeClassPtr, 100663612);
			NameTable.NativeMethodInfoPtr_ComputeHashCode_Private_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameTable>.NativeClassPtr, 100663613);
			NameTable.NativeMethodInfoPtr_Equals_Private_Static_Boolean_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameTable>.NativeClassPtr, 100663614);
			NameTable.NativeMethodInfoPtr_AddEntry_Private_Name_Name_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameTable>.NativeClassPtr, 100663615);
			NameTable.NativeMethodInfoPtr_Grow_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameTable>.NativeClassPtr, 100663616);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000020F4 File Offset: 0x000002F4
		public NameTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000E994 File Offset: 0x0000CB94
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0000E9C8 File Offset: 0x0000CBC8
		public unsafe Il2CppReferenceArray<NameTable.Entry> _entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.NativeFieldInfoPtr__entries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<NameTable.Entry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.NativeFieldInfoPtr__entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000E9F0 File Offset: 0x0000CBF0
		// (set) Token: 0x06000214 RID: 532 RVA: 0x0000EA18 File Offset: 0x0000CC18
		public unsafe int _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.NativeFieldInfoPtr__count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.NativeFieldInfoPtr__count)) = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000EA3C File Offset: 0x0000CC3C
		// (set) Token: 0x06000216 RID: 534 RVA: 0x0000EA64 File Offset: 0x0000CC64
		public unsafe int _mask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.NativeFieldInfoPtr__mask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.NativeFieldInfoPtr__mask)) = value;
			}
		}

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr__entries;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeFieldInfoPtr__mask;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Name_String_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Name_String_Int32_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_Name_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_ComputeHashCode_Private_Static_Int32_String_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_ComputeHashCode_Private_Static_Int32_String_Int32_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Private_Static_Boolean_String_String_Int32_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_AddEntry_Private_Name_Name_Int32_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_Grow_Private_Void_0;

		// Token: 0x0200002E RID: 46
		public sealed class Entry : Object
		{
			// Token: 0x06000217 RID: 535 RVA: 0x0000EA88 File Offset: 0x0000CC88
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 506592, RefRangeEnd = 506610, XrefRangeStart = 506592, XrefRangeEnd = 506610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Entry(Name name, int hashCode, NameTable.Entry next)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameTable.Entry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashCode;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(next);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameTable.Entry.NativeMethodInfoPtr__ctor_Public_Void_Name_Int32_Entry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000218 RID: 536 RVA: 0x0000EB18 File Offset: 0x0000CD18
			// Note: this type is marked as 'beforefieldinit'.
			static Entry()
			{
				Il2CppClassPointerStore<NameTable.Entry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NameTable>.NativeClassPtr, "Entry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NameTable.Entry>.NativeClassPtr);
				NameTable.Entry.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameTable.Entry>.NativeClassPtr, "Name");
				NameTable.Entry.NativeFieldInfoPtr_HashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameTable.Entry>.NativeClassPtr, "HashCode");
				NameTable.Entry.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameTable.Entry>.NativeClassPtr, "Next");
				NameTable.Entry.NativeMethodInfoPtr__ctor_Public_Void_Name_Int32_Entry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameTable.Entry>.NativeClassPtr, 100663617);
			}

			// Token: 0x06000219 RID: 537 RVA: 0x000020F4 File Offset: 0x000002F4
			public Entry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x0600021A RID: 538 RVA: 0x0000EB94 File Offset: 0x0000CD94
			// (set) Token: 0x0600021B RID: 539 RVA: 0x0000EBC8 File Offset: 0x0000CDC8
			public unsafe Name Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.Entry.NativeFieldInfoPtr_Name);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.Entry.NativeFieldInfoPtr_Name), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x0600021C RID: 540 RVA: 0x0000EBF0 File Offset: 0x0000CDF0
			// (set) Token: 0x0600021D RID: 541 RVA: 0x0000EC18 File Offset: 0x0000CE18
			public unsafe int HashCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.Entry.NativeFieldInfoPtr_HashCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.Entry.NativeFieldInfoPtr_HashCode)) = value;
				}
			}

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x0600021E RID: 542 RVA: 0x0000EC3C File Offset: 0x0000CE3C
			// (set) Token: 0x0600021F RID: 543 RVA: 0x0000EC70 File Offset: 0x0000CE70
			public unsafe NameTable.Entry Next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.Entry.NativeFieldInfoPtr_Next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NameTable.Entry>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameTable.Entry.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001A5 RID: 421
			private static readonly IntPtr NativeFieldInfoPtr_Name;

			// Token: 0x040001A6 RID: 422
			private static readonly IntPtr NativeFieldInfoPtr_HashCode;

			// Token: 0x040001A7 RID: 423
			private static readonly IntPtr NativeFieldInfoPtr_Next;

			// Token: 0x040001A8 RID: 424
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Name_Int32_Entry_0;
		}
	}
}
