using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000AF RID: 175
	public sealed class StringReference : ValueType
	{
		// Token: 0x17000214 RID: 532
		public unsafe char this[int i]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringReference.NativeMethodInfoPtr_get_Item_Public_get_Char_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x0002B6A0 File Offset: 0x000298A0
		public unsafe Il2CppStructArray<char> Chars
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringReference.NativeMethodInfoPtr_get_Chars_Public_get_Il2CppStructArray_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x0002B6FC File Offset: 0x000298FC
		public unsafe int StartIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringReference.NativeMethodInfoPtr_get_StartIndex_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x0002B754 File Offset: 0x00029954
		public unsafe int Length
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringReference.NativeMethodInfoPtr_get_Length_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0002B7AC File Offset: 0x000299AC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 693727, RefRangeEnd = 693735, XrefRangeStart = 693727, XrefRangeEnd = 693735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringReference(Il2CppStructArray<char> chars, int startIndex, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringReference>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringReference.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x0002B83C File Offset: 0x00029A3C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 887111, RefRangeEnd = 887124, XrefRangeStart = 887110, XrefRangeEnd = 887111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringReference.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0002B88C File Offset: 0x00029A8C
		// Note: this type is marked as 'beforefieldinit'.
		static StringReference()
		{
			Il2CppClassPointerStore<StringReference>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "StringReference");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringReference>.NativeClassPtr);
			StringReference.NativeFieldInfoPtr__chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringReference>.NativeClassPtr, "_chars");
			StringReference.NativeFieldInfoPtr__startIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringReference>.NativeClassPtr, "_startIndex");
			StringReference.NativeFieldInfoPtr__length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringReference>.NativeClassPtr, "_length");
			StringReference.NativeMethodInfoPtr_get_Item_Public_get_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringReference>.NativeClassPtr, 100664279);
			StringReference.NativeMethodInfoPtr_get_Chars_Public_get_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringReference>.NativeClassPtr, 100664280);
			StringReference.NativeMethodInfoPtr_get_StartIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringReference>.NativeClassPtr, 100664281);
			StringReference.NativeMethodInfoPtr_get_Length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringReference>.NativeClassPtr, 100664282);
			StringReference.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringReference>.NativeClassPtr, 100664283);
			StringReference.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringReference>.NativeClassPtr, 100664284);
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00005830 File Offset: 0x00003A30
		public StringReference(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0002B970 File Offset: 0x00029B70
		public StringReference()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringReference>.NativeClassPtr))
		{
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x0002B984 File Offset: 0x00029B84
		// (set) Token: 0x060007D6 RID: 2006 RVA: 0x0002B9B8 File Offset: 0x00029BB8
		public unsafe Il2CppStructArray<char> _chars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringReference.NativeFieldInfoPtr__chars);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringReference.NativeFieldInfoPtr__chars), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0002B9E0 File Offset: 0x00029BE0
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x0002BA08 File Offset: 0x00029C08
		public unsafe int _startIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringReference.NativeFieldInfoPtr__startIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringReference.NativeFieldInfoPtr__startIndex)) = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0002BA2C File Offset: 0x00029C2C
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x0002BA54 File Offset: 0x00029C54
		public unsafe int _length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringReference.NativeFieldInfoPtr__length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringReference.NativeFieldInfoPtr__length)) = value;
			}
		}

		// Token: 0x04000622 RID: 1570
		private static readonly IntPtr NativeFieldInfoPtr__chars;

		// Token: 0x04000623 RID: 1571
		private static readonly IntPtr NativeFieldInfoPtr__startIndex;

		// Token: 0x04000624 RID: 1572
		private static readonly IntPtr NativeFieldInfoPtr__length;

		// Token: 0x04000625 RID: 1573
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Char_Int32_0;

		// Token: 0x04000626 RID: 1574
		private static readonly IntPtr NativeMethodInfoPtr_get_Chars_Public_get_Il2CppStructArray_1_Char_0;

		// Token: 0x04000627 RID: 1575
		private static readonly IntPtr NativeMethodInfoPtr_get_StartIndex_Public_get_Int32_0;

		// Token: 0x04000628 RID: 1576
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int32_0;

		// Token: 0x04000629 RID: 1577
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x0400062A RID: 1578
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
