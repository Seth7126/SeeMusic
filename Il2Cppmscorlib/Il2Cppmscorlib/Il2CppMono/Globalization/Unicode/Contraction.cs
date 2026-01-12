using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Globalization.Unicode
{
	// Token: 0x02000053 RID: 83
	public class Contraction : Object
	{
		// Token: 0x060001B8 RID: 440 RVA: 0x0000BA1C File Offset: 0x00009C1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187578, RefRangeEnd = 1187580, XrefRangeStart = 1187574, XrefRangeEnd = 1187578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Contraction(int index, Il2CppStructArray<char> source, string replacement, Il2CppStructArray<byte> sortkey)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Contraction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(replacement);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sortkey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Contraction.NativeMethodInfoPtr__ctor_Public_Void_Int32_Il2CppStructArray_1_Char_String_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000BAC4 File Offset: 0x00009CC4
		// Note: this type is marked as 'beforefieldinit'.
		static Contraction()
		{
			Il2CppClassPointerStore<Contraction>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Globalization.Unicode", "Contraction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Contraction>.NativeClassPtr);
			Contraction.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Contraction>.NativeClassPtr, "Index");
			Contraction.NativeFieldInfoPtr_Source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Contraction>.NativeClassPtr, "Source");
			Contraction.NativeFieldInfoPtr_Replacement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Contraction>.NativeClassPtr, "Replacement");
			Contraction.NativeFieldInfoPtr_SortKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Contraction>.NativeClassPtr, "SortKey");
			Contraction.NativeMethodInfoPtr__ctor_Public_Void_Int32_Il2CppStructArray_1_Char_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Contraction>.NativeClassPtr, 100663500);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000215C File Offset: 0x0000035C
		public Contraction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000BB58 File Offset: 0x00009D58
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000BB80 File Offset: 0x00009D80
		public unsafe int Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Contraction.NativeFieldInfoPtr_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Contraction.NativeFieldInfoPtr_Index)) = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000BBA4 File Offset: 0x00009DA4
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000BBD8 File Offset: 0x00009DD8
		public unsafe Il2CppStructArray<char> Source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Contraction.NativeFieldInfoPtr_Source);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Contraction.NativeFieldInfoPtr_Source), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000BC00 File Offset: 0x00009E00
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000BC29 File Offset: 0x00009E29
		public unsafe string Replacement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Contraction.NativeFieldInfoPtr_Replacement);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Contraction.NativeFieldInfoPtr_Replacement), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000BC50 File Offset: 0x00009E50
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000BC84 File Offset: 0x00009E84
		public unsafe Il2CppStructArray<byte> SortKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Contraction.NativeFieldInfoPtr_SortKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Contraction.NativeFieldInfoPtr_SortKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeFieldInfoPtr_Source;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeFieldInfoPtr_Replacement;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeFieldInfoPtr_SortKey;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Il2CppStructArray_1_Char_String_Il2CppStructArray_1_Byte_0;
	}
}
