using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200065E RID: 1630
	[Serializable]
	public class CultureNotFoundException : ArgumentException
	{
		// Token: 0x06004CA7 RID: 19623 RVA: 0x001A1478 File Offset: 0x0019F678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348261, XrefRangeEnd = 1348264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureNotFoundException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004CA8 RID: 19624 RVA: 0x001A14C4 File Offset: 0x0019F6C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1348265, RefRangeEnd = 1348267, XrefRangeStart = 1348264, XrefRangeEnd = 1348265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureNotFoundException(string paramName, string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(paramName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004CA9 RID: 19625 RVA: 0x001A1540 File Offset: 0x0019F740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348267, XrefRangeEnd = 1348291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureNotFoundException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureNotFoundException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004CAA RID: 19626 RVA: 0x001A15C0 File Offset: 0x0019F7C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348291, XrefRangeEnd = 1348310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureNotFoundException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x06004CAB RID: 19627 RVA: 0x001A1644 File Offset: 0x0019F844
		public unsafe virtual Nullable<int> InvalidCultureId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureNotFoundException.NativeMethodInfoPtr_get_InvalidCultureId_Public_Virtual_New_get_Nullable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
		}

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x06004CAC RID: 19628 RVA: 0x001A169C File Offset: 0x0019F89C
		public unsafe virtual string InvalidCultureName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureNotFoundException.NativeMethodInfoPtr_get_InvalidCultureName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x06004CAD RID: 19629 RVA: 0x001A16F4 File Offset: 0x0019F8F4
		public unsafe static string DefaultMessage
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348310, XrefRangeEnd = 1348312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureNotFoundException.NativeMethodInfoPtr_get_DefaultMessage_Private_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x06004CAE RID: 19630 RVA: 0x001A1730 File Offset: 0x0019F930
		public unsafe string FormatedInvalidCultureId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348312, XrefRangeEnd = 1348326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureNotFoundException.NativeMethodInfoPtr_get_FormatedInvalidCultureId_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x06004CAF RID: 19631 RVA: 0x001A177C File Offset: 0x0019F97C
		public unsafe override string Message
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348326, XrefRangeEnd = 1348348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureNotFoundException.NativeMethodInfoPtr_get_Message_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004CB0 RID: 19632 RVA: 0x001A17D4 File Offset: 0x0019F9D4
		// Note: this type is marked as 'beforefieldinit'.
		static CultureNotFoundException()
		{
			Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "CultureNotFoundException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr);
			CultureNotFoundException.NativeFieldInfoPtr__invalidCultureName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr, "_invalidCultureName");
			CultureNotFoundException.NativeFieldInfoPtr__invalidCultureId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr, "_invalidCultureId");
			CultureNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr, 100673643);
			CultureNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr, 100673644);
			CultureNotFoundException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr, 100673645);
			CultureNotFoundException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr, 100673646);
			CultureNotFoundException.NativeMethodInfoPtr_get_InvalidCultureId_Public_Virtual_New_get_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr, 100673647);
			CultureNotFoundException.NativeMethodInfoPtr_get_InvalidCultureName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr, 100673648);
			CultureNotFoundException.NativeMethodInfoPtr_get_DefaultMessage_Private_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr, 100673649);
			CultureNotFoundException.NativeMethodInfoPtr_get_FormatedInvalidCultureId_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr, 100673650);
			CultureNotFoundException.NativeMethodInfoPtr_get_Message_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureNotFoundException>.NativeClassPtr, 100673651);
		}

		// Token: 0x06004CB1 RID: 19633 RVA: 0x00030C94 File Offset: 0x0002EE94
		public CultureNotFoundException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x06004CB2 RID: 19634 RVA: 0x001A18E0 File Offset: 0x0019FAE0
		// (set) Token: 0x06004CB3 RID: 19635 RVA: 0x001A1909 File Offset: 0x0019FB09
		public unsafe string _invalidCultureName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureNotFoundException.NativeFieldInfoPtr__invalidCultureName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureNotFoundException.NativeFieldInfoPtr__invalidCultureName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x06004CB4 RID: 19636 RVA: 0x001A1930 File Offset: 0x0019FB30
		// (set) Token: 0x06004CB5 RID: 19637 RVA: 0x001A1962 File Offset: 0x0019FB62
		public Nullable<int> _invalidCultureId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureNotFoundException.NativeFieldInfoPtr__invalidCultureId);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureNotFoundException.NativeFieldInfoPtr__invalidCultureId), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040040DA RID: 16602
		private static readonly IntPtr NativeFieldInfoPtr__invalidCultureName;

		// Token: 0x040040DB RID: 16603
		private static readonly IntPtr NativeFieldInfoPtr__invalidCultureId;

		// Token: 0x040040DC RID: 16604
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040040DD RID: 16605
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x040040DE RID: 16606
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040040DF RID: 16607
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040040E0 RID: 16608
		private static readonly IntPtr NativeMethodInfoPtr_get_InvalidCultureId_Public_Virtual_New_get_Nullable_1_Int32_0;

		// Token: 0x040040E1 RID: 16609
		private static readonly IntPtr NativeMethodInfoPtr_get_InvalidCultureName_Public_Virtual_New_get_String_0;

		// Token: 0x040040E2 RID: 16610
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultMessage_Private_Static_get_String_0;

		// Token: 0x040040E3 RID: 16611
		private static readonly IntPtr NativeMethodInfoPtr_get_FormatedInvalidCultureId_Private_get_String_0;

		// Token: 0x040040E4 RID: 16612
		private static readonly IntPtr NativeMethodInfoPtr_get_Message_Public_Virtual_get_String_0;
	}
}
