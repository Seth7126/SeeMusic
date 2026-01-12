using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace NatML.API.Types
{
	// Token: 0x02000049 RID: 73
	[Serializable]
	public sealed class Tag : Object
	{
		// Token: 0x0600039B RID: 923 RVA: 0x00011FB4 File Offset: 0x000101B4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 602317, RefRangeEnd = 602327, XrefRangeStart = 602317, XrefRangeEnd = 602327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Tag(string username, string name, string variant = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Tag>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(username);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(variant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tag.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00012048 File Offset: 0x00010248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122448, XrefRangeEnd = 1122486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tag.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00012094 File Offset: 0x00010294
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1122500, RefRangeEnd = 1122502, XrefRangeStart = 1122486, XrefRangeEnd = 1122500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string input, out Tag tag)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Tag.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Tag_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			tag = ((intPtr4 == 0) ? null : new Tag(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0001211C File Offset: 0x0001031C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1122502, XrefRangeEnd = 1122503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator string(Tag tag)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Tag.NativeMethodInfoPtr_op_Implicit_Public_Static_String_Tag_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00012170 File Offset: 0x00010370
		// Note: this type is marked as 'beforefieldinit'.
		static Tag()
		{
			Il2CppClassPointerStore<Tag>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Types", "Tag");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Tag>.NativeClassPtr);
			Tag.NativeFieldInfoPtr_username = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tag>.NativeClassPtr, "username");
			Tag.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tag>.NativeClassPtr, "name");
			Tag.NativeFieldInfoPtr_variant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Tag>.NativeClassPtr, "variant");
			Tag.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tag>.NativeClassPtr, 100663617);
			Tag.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tag>.NativeClassPtr, 100663618);
			Tag.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Tag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tag>.NativeClassPtr, 100663619);
			Tag.NativeMethodInfoPtr_op_Implicit_Public_Static_String_Tag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Tag>.NativeClassPtr, 100663620);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00002833 File Offset: 0x00000A33
		public Tag(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0001222C File Offset: 0x0001042C
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x00012255 File Offset: 0x00010455
		public unsafe string username
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tag.NativeFieldInfoPtr_username);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tag.NativeFieldInfoPtr_username), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0001227C File Offset: 0x0001047C
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x000122A5 File Offset: 0x000104A5
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tag.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tag.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x000122CC File Offset: 0x000104CC
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x000122F5 File Offset: 0x000104F5
		public unsafe string variant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tag.NativeFieldInfoPtr_variant);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Tag.NativeFieldInfoPtr_variant), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeFieldInfoPtr_username;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeFieldInfoPtr_variant;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_Tag_0;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_String_Tag_0;
	}
}
