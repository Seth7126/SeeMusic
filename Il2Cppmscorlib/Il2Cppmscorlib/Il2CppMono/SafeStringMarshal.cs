using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono
{
	// Token: 0x02000048 RID: 72
	public sealed class SafeStringMarshal : ValueType
	{
		// Token: 0x06000124 RID: 292 RVA: 0x00008DE8 File Offset: 0x00006FE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187152, XrefRangeEnd = 1187153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr StringToUtf8_icall(ref string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(str);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SafeStringMarshal.NativeMethodInfoPtr_StringToUtf8_icall_Private_Static_IntPtr_byref_String_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				str = IL2CPP.Il2CppStringToManaged(intPtr);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00008E58 File Offset: 0x00007058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187153, XrefRangeEnd = 1187154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr StringToUtf8(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeStringMarshal.NativeMethodInfoPtr_StringToUtf8_Public_Static_IntPtr_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00008EB0 File Offset: 0x000070B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187154, XrefRangeEnd = 1187155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GFree(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeStringMarshal.NativeMethodInfoPtr_GFree_Public_Static_Void_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00008EF8 File Offset: 0x000070F8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1187158, RefRangeEnd = 1187163, XrefRangeStart = 1187155, XrefRangeEnd = 1187158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeStringMarshal(string str)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeStringMarshal.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00008F60 File Offset: 0x00007160
		public unsafe IntPtr Value
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1187167, RefRangeEnd = 1187174, XrefRangeStart = 1187163, XrefRangeEnd = 1187167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeStringMarshal.NativeMethodInfoPtr_get_Value_Public_get_IntPtr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00008FB8 File Offset: 0x000071B8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1187179, RefRangeEnd = 1187193, XrefRangeStart = 1187174, XrefRangeEnd = 1187179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeStringMarshal.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00009000 File Offset: 0x00007200
		// Note: this type is marked as 'beforefieldinit'.
		static SafeStringMarshal()
		{
			Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "SafeStringMarshal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr);
			SafeStringMarshal.NativeFieldInfoPtr_str = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr, "str");
			SafeStringMarshal.NativeFieldInfoPtr_marshaled_string = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr, "marshaled_string");
			SafeStringMarshal.NativeMethodInfoPtr_StringToUtf8_icall_Private_Static_IntPtr_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr, 100663433);
			SafeStringMarshal.NativeMethodInfoPtr_StringToUtf8_Public_Static_IntPtr_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr, 100663434);
			SafeStringMarshal.NativeMethodInfoPtr_GFree_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr, 100663435);
			SafeStringMarshal.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr, 100663436);
			SafeStringMarshal.NativeMethodInfoPtr_get_Value_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr, 100663437);
			SafeStringMarshal.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr, 100663438);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00007B0B File Offset: 0x00005D0B
		public SafeStringMarshal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000090D0 File Offset: 0x000072D0
		public SafeStringMarshal()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeStringMarshal>.NativeClassPtr))
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000090E4 File Offset: 0x000072E4
		// (set) Token: 0x0600012E RID: 302 RVA: 0x0000910D File Offset: 0x0000730D
		public unsafe string str
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeStringMarshal.NativeFieldInfoPtr_str);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeStringMarshal.NativeFieldInfoPtr_str), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00009134 File Offset: 0x00007334
		// (set) Token: 0x06000130 RID: 304 RVA: 0x0000915C File Offset: 0x0000735C
		public unsafe IntPtr marshaled_string
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeStringMarshal.NativeFieldInfoPtr_marshaled_string);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeStringMarshal.NativeFieldInfoPtr_marshaled_string)) = value;
			}
		}

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeFieldInfoPtr_str;

		// Token: 0x04000237 RID: 567
		private static readonly IntPtr NativeFieldInfoPtr_marshaled_string;

		// Token: 0x04000238 RID: 568
		private static readonly IntPtr NativeMethodInfoPtr_StringToUtf8_icall_Private_Static_IntPtr_byref_String_0;

		// Token: 0x04000239 RID: 569
		private static readonly IntPtr NativeMethodInfoPtr_StringToUtf8_Public_Static_IntPtr_String_0;

		// Token: 0x0400023A RID: 570
		private static readonly IntPtr NativeMethodInfoPtr_GFree_Public_Static_Void_IntPtr_0;

		// Token: 0x0400023B RID: 571
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400023C RID: 572
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_IntPtr_0;

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
	}
}
