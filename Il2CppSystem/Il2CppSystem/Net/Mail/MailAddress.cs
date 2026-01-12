using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Net.Mime;
using Il2CppSystem.Text;

namespace Il2CppSystem.Net.Mail
{
	// Token: 0x02000272 RID: 626
	public class MailAddress : Object
	{
		// Token: 0x060025CB RID: 9675 RVA: 0x000BC374 File Offset: 0x000BA574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605645, XrefRangeEnd = 605653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MailAddress(string displayName, string userName, string domain)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MailAddress>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(userName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(domain);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddress.NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x000BC408 File Offset: 0x000BA608
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 605654, RefRangeEnd = 605655, XrefRangeStart = 605653, XrefRangeEnd = 605654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MailAddress(string address)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MailAddress>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(address);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddress.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x000BC46C File Offset: 0x000BA66C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 605677, RefRangeEnd = 605678, XrefRangeStart = 605655, XrefRangeEnd = 605677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MailAddress(string address, string displayName, Encoding displayNameEncoding)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MailAddress>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(displayName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(displayNameEncoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddress.NativeMethodInfoPtr__ctor_Public_Void_String_String_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060025CE RID: 9678 RVA: 0x000BC500 File Offset: 0x000BA700
		public unsafe string DisplayName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddress.NativeMethodInfoPtr_get_DisplayName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060025CF RID: 9679 RVA: 0x000BC54C File Offset: 0x000BA74C
		public unsafe string Address
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605678, XrefRangeEnd = 605681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddress.NativeMethodInfoPtr_get_Address_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060025D0 RID: 9680 RVA: 0x000BC598 File Offset: 0x000BA798
		public unsafe string SmtpAddress
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605681, XrefRangeEnd = 605689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddress.NativeMethodInfoPtr_get_SmtpAddress_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x000BC5E4 File Offset: 0x000BA7E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605689, XrefRangeEnd = 605703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MailAddress.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x000BC63C File Offset: 0x000BA83C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605703, XrefRangeEnd = 605704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MailAddress.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x000BC6B0 File Offset: 0x000BA8B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605704, XrefRangeEnd = 605705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MailAddress.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x000BC70C File Offset: 0x000BA90C
		// Note: this type is marked as 'beforefieldinit'.
		static MailAddress()
		{
			Il2CppClassPointerStore<MailAddress>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Mail", "MailAddress");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MailAddress>.NativeClassPtr);
			MailAddress.NativeFieldInfoPtr__displayNameEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, "_displayNameEncoding");
			MailAddress.NativeFieldInfoPtr__displayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, "_displayName");
			MailAddress.NativeFieldInfoPtr__userName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, "_userName");
			MailAddress.NativeFieldInfoPtr__host = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, "_host");
			MailAddress.NativeFieldInfoPtr_s_encoderFactory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, "s_encoderFactory");
			MailAddress.NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, 100667768);
			MailAddress.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, 100667769);
			MailAddress.NativeMethodInfoPtr__ctor_Public_Void_String_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, 100667770);
			MailAddress.NativeMethodInfoPtr_get_DisplayName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, 100667771);
			MailAddress.NativeMethodInfoPtr_get_Address_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, 100667772);
			MailAddress.NativeMethodInfoPtr_get_SmtpAddress_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, 100667773);
			MailAddress.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, 100667774);
			MailAddress.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, 100667775);
			MailAddress.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddress>.NativeClassPtr, 100667776);
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x0000257C File Offset: 0x0000077C
		public MailAddress(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x000BC854 File Offset: 0x000BAA54
		// (set) Token: 0x060025D7 RID: 9687 RVA: 0x000BC888 File Offset: 0x000BAA88
		public unsafe Encoding _displayNameEncoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MailAddress.NativeFieldInfoPtr__displayNameEncoding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MailAddress.NativeFieldInfoPtr__displayNameEncoding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x060025D8 RID: 9688 RVA: 0x000BC8B0 File Offset: 0x000BAAB0
		// (set) Token: 0x060025D9 RID: 9689 RVA: 0x000BC8D9 File Offset: 0x000BAAD9
		public unsafe string _displayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MailAddress.NativeFieldInfoPtr__displayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MailAddress.NativeFieldInfoPtr__displayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x060025DA RID: 9690 RVA: 0x000BC900 File Offset: 0x000BAB00
		// (set) Token: 0x060025DB RID: 9691 RVA: 0x000BC929 File Offset: 0x000BAB29
		public unsafe string _userName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MailAddress.NativeFieldInfoPtr__userName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MailAddress.NativeFieldInfoPtr__userName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x060025DC RID: 9692 RVA: 0x000BC950 File Offset: 0x000BAB50
		// (set) Token: 0x060025DD RID: 9693 RVA: 0x000BC979 File Offset: 0x000BAB79
		public unsafe string _host
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MailAddress.NativeFieldInfoPtr__host);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MailAddress.NativeFieldInfoPtr__host), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x060025DE RID: 9694 RVA: 0x000BC9A0 File Offset: 0x000BABA0
		// (set) Token: 0x060025DF RID: 9695 RVA: 0x000BC9CB File Offset: 0x000BABCB
		public unsafe static EncodedStreamFactory s_encoderFactory
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MailAddress.NativeFieldInfoPtr_s_encoderFactory, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EncodedStreamFactory>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MailAddress.NativeFieldInfoPtr_s_encoderFactory, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001E2E RID: 7726
		private static readonly IntPtr NativeFieldInfoPtr__displayNameEncoding;

		// Token: 0x04001E2F RID: 7727
		private static readonly IntPtr NativeFieldInfoPtr__displayName;

		// Token: 0x04001E30 RID: 7728
		private static readonly IntPtr NativeFieldInfoPtr__userName;

		// Token: 0x04001E31 RID: 7729
		private static readonly IntPtr NativeFieldInfoPtr__host;

		// Token: 0x04001E32 RID: 7730
		private static readonly IntPtr NativeFieldInfoPtr_s_encoderFactory;

		// Token: 0x04001E33 RID: 7731
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_0;

		// Token: 0x04001E34 RID: 7732
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04001E35 RID: 7733
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Encoding_0;

		// Token: 0x04001E36 RID: 7734
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_get_String_0;

		// Token: 0x04001E37 RID: 7735
		private static readonly IntPtr NativeMethodInfoPtr_get_Address_Public_get_String_0;

		// Token: 0x04001E38 RID: 7736
		private static readonly IntPtr NativeMethodInfoPtr_get_SmtpAddress_Private_get_String_0;

		// Token: 0x04001E39 RID: 7737
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001E3A RID: 7738
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001E3B RID: 7739
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
