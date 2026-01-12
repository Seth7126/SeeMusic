using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x02000184 RID: 388
	public class FtpMethodInfo : Object
	{
		// Token: 0x0600167C RID: 5756 RVA: 0x000749D8 File Offset: 0x00072BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 590631, XrefRangeEnd = 590634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FtpMethodInfo(string method, FtpOperation operation, FtpMethodFlags flags, string httpCommand)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref operation;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(httpCommand);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpMethodInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_FtpOperation_FtpMethodFlags_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x00074A78 File Offset: 0x00072C78
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 590634, RefRangeEnd = 590640, XrefRangeStart = 590634, XrefRangeEnd = 590634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasFlag(FtpMethodFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpMethodInfo.NativeMethodInfoPtr_HasFlag_Internal_Boolean_FtpMethodFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x0600167E RID: 5758 RVA: 0x00074ADC File Offset: 0x00072CDC
		public unsafe bool IsCommandOnly
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 590640, RefRangeEnd = 590642, XrefRangeStart = 590640, XrefRangeEnd = 590640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpMethodInfo.NativeMethodInfoPtr_get_IsCommandOnly_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x0600167F RID: 5759 RVA: 0x00074B2C File Offset: 0x00072D2C
		public unsafe bool IsUpload
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 590642, RefRangeEnd = 590643, XrefRangeStart = 590642, XrefRangeEnd = 590642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpMethodInfo.NativeMethodInfoPtr_get_IsUpload_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001680 RID: 5760 RVA: 0x00074B7C File Offset: 0x00072D7C
		public unsafe bool IsDownload
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 494293, RefRangeEnd = 494302, XrefRangeStart = 494293, XrefRangeEnd = 494302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpMethodInfo.NativeMethodInfoPtr_get_IsDownload_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001681 RID: 5761 RVA: 0x00074BCC File Offset: 0x00072DCC
		public unsafe bool ShouldParseForResponseUri
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpMethodInfo.NativeMethodInfoPtr_get_ShouldParseForResponseUri_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x00074C1C File Offset: 0x00072E1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 590654, RefRangeEnd = 590656, XrefRangeStart = 590643, XrefRangeEnd = 590654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FtpMethodInfo GetMethodInfo(string method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FtpMethodInfo.NativeMethodInfoPtr_GetMethodInfo_Internal_Static_FtpMethodInfo_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FtpMethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x00074C7C File Offset: 0x00072E7C
		// Note: this type is marked as 'beforefieldinit'.
		static FtpMethodInfo()
		{
			Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "FtpMethodInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr);
			FtpMethodInfo.NativeFieldInfoPtr_Method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, "Method");
			FtpMethodInfo.NativeFieldInfoPtr_Operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, "Operation");
			FtpMethodInfo.NativeFieldInfoPtr_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, "Flags");
			FtpMethodInfo.NativeFieldInfoPtr_HttpCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, "HttpCommand");
			FtpMethodInfo.NativeFieldInfoPtr_s_knownMethodInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, "s_knownMethodInfo");
			FtpMethodInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_FtpOperation_FtpMethodFlags_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, 100666227);
			FtpMethodInfo.NativeMethodInfoPtr_HasFlag_Internal_Boolean_FtpMethodFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, 100666228);
			FtpMethodInfo.NativeMethodInfoPtr_get_IsCommandOnly_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, 100666229);
			FtpMethodInfo.NativeMethodInfoPtr_get_IsUpload_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, 100666230);
			FtpMethodInfo.NativeMethodInfoPtr_get_IsDownload_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, 100666231);
			FtpMethodInfo.NativeMethodInfoPtr_get_ShouldParseForResponseUri_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, 100666232);
			FtpMethodInfo.NativeMethodInfoPtr_GetMethodInfo_Internal_Static_FtpMethodInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FtpMethodInfo>.NativeClassPtr, 100666233);
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x0000257C File Offset: 0x0000077C
		public FtpMethodInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001685 RID: 5765 RVA: 0x00074D9C File Offset: 0x00072F9C
		// (set) Token: 0x06001686 RID: 5766 RVA: 0x00074DC5 File Offset: 0x00072FC5
		public unsafe string Method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpMethodInfo.NativeFieldInfoPtr_Method);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpMethodInfo.NativeFieldInfoPtr_Method), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001687 RID: 5767 RVA: 0x00074DEC File Offset: 0x00072FEC
		// (set) Token: 0x06001688 RID: 5768 RVA: 0x00074E14 File Offset: 0x00073014
		public unsafe FtpOperation Operation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpMethodInfo.NativeFieldInfoPtr_Operation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpMethodInfo.NativeFieldInfoPtr_Operation)) = value;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001689 RID: 5769 RVA: 0x00074E38 File Offset: 0x00073038
		// (set) Token: 0x0600168A RID: 5770 RVA: 0x00074E60 File Offset: 0x00073060
		public unsafe FtpMethodFlags Flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpMethodInfo.NativeFieldInfoPtr_Flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpMethodInfo.NativeFieldInfoPtr_Flags)) = value;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x0600168B RID: 5771 RVA: 0x00074E84 File Offset: 0x00073084
		// (set) Token: 0x0600168C RID: 5772 RVA: 0x00074EAD File Offset: 0x000730AD
		public unsafe string HttpCommand
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpMethodInfo.NativeFieldInfoPtr_HttpCommand);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FtpMethodInfo.NativeFieldInfoPtr_HttpCommand), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x0600168D RID: 5773 RVA: 0x00074ED4 File Offset: 0x000730D4
		// (set) Token: 0x0600168E RID: 5774 RVA: 0x00074EFF File Offset: 0x000730FF
		public unsafe static Il2CppReferenceArray<FtpMethodInfo> s_knownMethodInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FtpMethodInfo.NativeFieldInfoPtr_s_knownMethodInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FtpMethodInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FtpMethodInfo.NativeFieldInfoPtr_s_knownMethodInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400128D RID: 4749
		private static readonly IntPtr NativeFieldInfoPtr_Method;

		// Token: 0x0400128E RID: 4750
		private static readonly IntPtr NativeFieldInfoPtr_Operation;

		// Token: 0x0400128F RID: 4751
		private static readonly IntPtr NativeFieldInfoPtr_Flags;

		// Token: 0x04001290 RID: 4752
		private static readonly IntPtr NativeFieldInfoPtr_HttpCommand;

		// Token: 0x04001291 RID: 4753
		private static readonly IntPtr NativeFieldInfoPtr_s_knownMethodInfo;

		// Token: 0x04001292 RID: 4754
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_FtpOperation_FtpMethodFlags_String_0;

		// Token: 0x04001293 RID: 4755
		private static readonly IntPtr NativeMethodInfoPtr_HasFlag_Internal_Boolean_FtpMethodFlags_0;

		// Token: 0x04001294 RID: 4756
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCommandOnly_Internal_get_Boolean_0;

		// Token: 0x04001295 RID: 4757
		private static readonly IntPtr NativeMethodInfoPtr_get_IsUpload_Internal_get_Boolean_0;

		// Token: 0x04001296 RID: 4758
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDownload_Internal_get_Boolean_0;

		// Token: 0x04001297 RID: 4759
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldParseForResponseUri_Internal_get_Boolean_0;

		// Token: 0x04001298 RID: 4760
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodInfo_Internal_Static_FtpMethodInfo_String_0;
	}
}
