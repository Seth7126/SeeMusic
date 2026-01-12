using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x020001B5 RID: 437
	public class HeaderInfo : Object
	{
		// Token: 0x06001917 RID: 6423 RVA: 0x00081528 File Offset: 0x0007F728
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593434, XrefRangeEnd = 593437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HeaderInfo(string name, bool requestRestricted, bool responseRestricted, bool multi, HeaderParser p)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requestRestricted;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref responseRestricted;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref multi;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_Boolean_Boolean_HeaderParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x000815DC File Offset: 0x0007F7DC
		// Note: this type is marked as 'beforefieldinit'.
		static HeaderInfo()
		{
			Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "HeaderInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr);
			HeaderInfo.NativeFieldInfoPtr_IsRequestRestricted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, "IsRequestRestricted");
			HeaderInfo.NativeFieldInfoPtr_IsResponseRestricted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, "IsResponseRestricted");
			HeaderInfo.NativeFieldInfoPtr_Parser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, "Parser");
			HeaderInfo.NativeFieldInfoPtr_HeaderName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, "HeaderName");
			HeaderInfo.NativeFieldInfoPtr_AllowMultiValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, "AllowMultiValues");
			HeaderInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_Boolean_Boolean_HeaderParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfo>.NativeClassPtr, 100666540);
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x0000257C File Offset: 0x0000077C
		public HeaderInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x00081684 File Offset: 0x0007F884
		// (set) Token: 0x0600191B RID: 6427 RVA: 0x000816AC File Offset: 0x0007F8AC
		public unsafe bool IsRequestRestricted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_IsRequestRestricted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_IsRequestRestricted)) = value;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x0600191C RID: 6428 RVA: 0x000816D0 File Offset: 0x0007F8D0
		// (set) Token: 0x0600191D RID: 6429 RVA: 0x000816F8 File Offset: 0x0007F8F8
		public unsafe bool IsResponseRestricted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_IsResponseRestricted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_IsResponseRestricted)) = value;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x0600191E RID: 6430 RVA: 0x0008171C File Offset: 0x0007F91C
		// (set) Token: 0x0600191F RID: 6431 RVA: 0x00081750 File Offset: 0x0007F950
		public unsafe HeaderParser Parser
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_Parser);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HeaderParser>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_Parser), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001920 RID: 6432 RVA: 0x00081778 File Offset: 0x0007F978
		// (set) Token: 0x06001921 RID: 6433 RVA: 0x000817A1 File Offset: 0x0007F9A1
		public unsafe string HeaderName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_HeaderName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_HeaderName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06001922 RID: 6434 RVA: 0x000817C8 File Offset: 0x0007F9C8
		// (set) Token: 0x06001923 RID: 6435 RVA: 0x000817F0 File Offset: 0x0007F9F0
		public unsafe bool AllowMultiValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_AllowMultiValues);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HeaderInfo.NativeFieldInfoPtr_AllowMultiValues)) = value;
			}
		}

		// Token: 0x040014D7 RID: 5335
		private static readonly IntPtr NativeFieldInfoPtr_IsRequestRestricted;

		// Token: 0x040014D8 RID: 5336
		private static readonly IntPtr NativeFieldInfoPtr_IsResponseRestricted;

		// Token: 0x040014D9 RID: 5337
		private static readonly IntPtr NativeFieldInfoPtr_Parser;

		// Token: 0x040014DA RID: 5338
		private static readonly IntPtr NativeFieldInfoPtr_HeaderName;

		// Token: 0x040014DB RID: 5339
		private static readonly IntPtr NativeFieldInfoPtr_AllowMultiValues;

		// Token: 0x040014DC RID: 5340
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_Boolean_Boolean_HeaderParser_0;
	}
}
