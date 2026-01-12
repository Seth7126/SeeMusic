using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x0200045F RID: 1119
	[Serializable]
	public class CrossAppDomainChannel : Object
	{
		// Token: 0x0600368E RID: 13966 RVA: 0x00130348 File Offset: 0x0012E548
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1323544, RefRangeEnd = 1323545, XrefRangeStart = 1323526, XrefRangeEnd = 1323544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterCrossAppDomainChannel()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossAppDomainChannel.NativeMethodInfoPtr_RegisterCrossAppDomainChannel_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x0600368F RID: 13967 RVA: 0x0013037C File Offset: 0x0012E57C
		public unsafe virtual string ChannelName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323545, XrefRangeEnd = 1323547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CrossAppDomainChannel.NativeMethodInfoPtr_get_ChannelName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x06003690 RID: 13968 RVA: 0x001303D4 File Offset: 0x0012E5D4
		public unsafe virtual int ChannelPriority
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CrossAppDomainChannel.NativeMethodInfoPtr_get_ChannelPriority_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x06003691 RID: 13969 RVA: 0x00130430 File Offset: 0x0012E630
		public unsafe virtual Object ChannelData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323547, XrefRangeEnd = 1323561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CrossAppDomainChannel.NativeMethodInfoPtr_get_ChannelData_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x00130494 File Offset: 0x0012E694
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void StartListening(Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CrossAppDomainChannel.NativeMethodInfoPtr_StartListening_Public_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x001304F8 File Offset: 0x0012E6F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323561, XrefRangeEnd = 1323576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMessageSink CreateMessageSink(string url, Object data, out string uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CrossAppDomainChannel.NativeMethodInfoPtr_CreateMessageSink_Public_Virtual_New_IMessageSink_String_Object_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			uri = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr4) : null;
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x001305B0 File Offset: 0x0012E7B0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CrossAppDomainChannel()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CrossAppDomainChannel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossAppDomainChannel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x001305FC File Offset: 0x0012E7FC
		// Note: this type is marked as 'beforefieldinit'.
		static CrossAppDomainChannel()
		{
			Il2CppClassPointerStore<CrossAppDomainChannel>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "CrossAppDomainChannel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CrossAppDomainChannel>.NativeClassPtr);
			CrossAppDomainChannel.NativeFieldInfoPtr_s_lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossAppDomainChannel>.NativeClassPtr, "s_lock");
			CrossAppDomainChannel.NativeMethodInfoPtr_RegisterCrossAppDomainChannel_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainChannel>.NativeClassPtr, 100670937);
			CrossAppDomainChannel.NativeMethodInfoPtr_get_ChannelName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainChannel>.NativeClassPtr, 100670938);
			CrossAppDomainChannel.NativeMethodInfoPtr_get_ChannelPriority_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainChannel>.NativeClassPtr, 100670939);
			CrossAppDomainChannel.NativeMethodInfoPtr_get_ChannelData_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainChannel>.NativeClassPtr, 100670940);
			CrossAppDomainChannel.NativeMethodInfoPtr_StartListening_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainChannel>.NativeClassPtr, 100670941);
			CrossAppDomainChannel.NativeMethodInfoPtr_CreateMessageSink_Public_Virtual_New_IMessageSink_String_Object_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainChannel>.NativeClassPtr, 100670942);
			CrossAppDomainChannel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainChannel>.NativeClassPtr, 100670943);
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x0000215C File Offset: 0x0000035C
		public CrossAppDomainChannel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06003697 RID: 13975 RVA: 0x001306CC File Offset: 0x0012E8CC
		// (set) Token: 0x06003698 RID: 13976 RVA: 0x001306F7 File Offset: 0x0012E8F7
		public unsafe static Object s_lock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CrossAppDomainChannel.NativeFieldInfoPtr_s_lock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CrossAppDomainChannel.NativeFieldInfoPtr_s_lock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002F44 RID: 12100
		private static readonly IntPtr NativeFieldInfoPtr_s_lock;

		// Token: 0x04002F45 RID: 12101
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCrossAppDomainChannel_Internal_Static_Void_0;

		// Token: 0x04002F46 RID: 12102
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelName_Public_Virtual_New_get_String_0;

		// Token: 0x04002F47 RID: 12103
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelPriority_Public_Virtual_New_get_Int32_0;

		// Token: 0x04002F48 RID: 12104
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelData_Public_Virtual_New_get_Object_0;

		// Token: 0x04002F49 RID: 12105
		private static readonly IntPtr NativeMethodInfoPtr_StartListening_Public_Virtual_New_Void_Object_0;

		// Token: 0x04002F4A RID: 12106
		private static readonly IntPtr NativeMethodInfoPtr_CreateMessageSink_Public_Virtual_New_IMessageSink_String_Object_byref_String_0;

		// Token: 0x04002F4B RID: 12107
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
