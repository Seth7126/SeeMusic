using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x0200018F RID: 399
	public class Authorization : Object
	{
		// Token: 0x06001789 RID: 6025 RVA: 0x00079B08 File Offset: 0x00077D08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591757, RefRangeEnd = 591759, XrefRangeStart = 591752, XrefRangeEnd = 591757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Authorization(string token)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Authorization>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(token);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Authorization.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x00079B6C File Offset: 0x00077D6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591759, XrefRangeEnd = 591764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Authorization(string token, bool finished)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Authorization>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(token);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref finished;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Authorization.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x0600178B RID: 6027 RVA: 0x00079BE4 File Offset: 0x00077DE4
		public unsafe string Message
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Authorization.NativeMethodInfoPtr_get_Message_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x0600178C RID: 6028 RVA: 0x00079C30 File Offset: 0x00077E30
		public unsafe bool Complete
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Authorization.NativeMethodInfoPtr_get_Complete_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x00079C80 File Offset: 0x00077E80
		// Note: this type is marked as 'beforefieldinit'.
		static Authorization()
		{
			Il2CppClassPointerStore<Authorization>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "Authorization");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Authorization>.NativeClassPtr);
			Authorization.NativeFieldInfoPtr_m_Message = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Authorization>.NativeClassPtr, "m_Message");
			Authorization.NativeFieldInfoPtr_m_Complete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Authorization>.NativeClassPtr, "m_Complete");
			Authorization.NativeFieldInfoPtr_ModuleAuthenticationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Authorization>.NativeClassPtr, "ModuleAuthenticationType");
			Authorization.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Authorization>.NativeClassPtr, 100666343);
			Authorization.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Authorization>.NativeClassPtr, 100666344);
			Authorization.NativeMethodInfoPtr_get_Message_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Authorization>.NativeClassPtr, 100666345);
			Authorization.NativeMethodInfoPtr_get_Complete_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Authorization>.NativeClassPtr, 100666346);
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x0000257C File Offset: 0x0000077C
		public Authorization(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x0600178F RID: 6031 RVA: 0x00079D3C File Offset: 0x00077F3C
		// (set) Token: 0x06001790 RID: 6032 RVA: 0x00079D65 File Offset: 0x00077F65
		public unsafe string m_Message
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Authorization.NativeFieldInfoPtr_m_Message);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Authorization.NativeFieldInfoPtr_m_Message), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001791 RID: 6033 RVA: 0x00079D8C File Offset: 0x00077F8C
		// (set) Token: 0x06001792 RID: 6034 RVA: 0x00079DB4 File Offset: 0x00077FB4
		public unsafe bool m_Complete
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Authorization.NativeFieldInfoPtr_m_Complete);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Authorization.NativeFieldInfoPtr_m_Complete)) = value;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001793 RID: 6035 RVA: 0x00079DD8 File Offset: 0x00077FD8
		// (set) Token: 0x06001794 RID: 6036 RVA: 0x00079E01 File Offset: 0x00078001
		public unsafe string ModuleAuthenticationType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Authorization.NativeFieldInfoPtr_ModuleAuthenticationType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Authorization.NativeFieldInfoPtr_ModuleAuthenticationType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400134F RID: 4943
		private static readonly IntPtr NativeFieldInfoPtr_m_Message;

		// Token: 0x04001350 RID: 4944
		private static readonly IntPtr NativeFieldInfoPtr_m_Complete;

		// Token: 0x04001351 RID: 4945
		private static readonly IntPtr NativeFieldInfoPtr_ModuleAuthenticationType;

		// Token: 0x04001352 RID: 4946
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04001353 RID: 4947
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

		// Token: 0x04001354 RID: 4948
		private static readonly IntPtr NativeMethodInfoPtr_get_Message_Public_get_String_0;

		// Token: 0x04001355 RID: 4949
		private static readonly IntPtr NativeMethodInfoPtr_get_Complete_Public_get_Boolean_0;
	}
}
