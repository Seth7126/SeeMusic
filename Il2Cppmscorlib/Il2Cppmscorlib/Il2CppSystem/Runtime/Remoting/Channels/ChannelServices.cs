using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.Remoting.Contexts;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x0200045D RID: 1117
	public sealed class ChannelServices : Object
	{
		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x0600366B RID: 13931 RVA: 0x0012F920 File Offset: 0x0012DB20
		public unsafe static CrossContextChannel CrossContextChannel
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322992, XrefRangeEnd = 1322996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_get_CrossContextChannel_Internal_Static_get_CrossContextChannel_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CrossContextChannel>(intPtr3) : null;
			}
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x0012F968 File Offset: 0x0012DB68
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1323088, RefRangeEnd = 1323091, XrefRangeStart = 1322996, XrefRangeEnd = 1323088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMessageSink CreateClientChannelSinkChain(string url, Object remoteChannelData, out string objectUri)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remoteChannelData);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_CreateClientChannelSinkChain_Internal_Static_IMessageSink_String_Object_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			objectUri = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr4) : null;
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x0012FA08 File Offset: 0x0012DC08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323091, XrefRangeEnd = 1323100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMessageSink CreateClientChannelSinkChain(IChannelSender sender, string url, Il2CppReferenceArray<Object> channelDataArray, out string objectUri)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(channelDataArray);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_CreateClientChannelSinkChain_Internal_Static_IMessageSink_IChannelSender_String_Il2CppReferenceArray_1_Object_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			objectUri = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr4) : null;
		}

		// Token: 0x0600366E RID: 13934 RVA: 0x0012FAC0 File Offset: 0x0012DCC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1323104, RefRangeEnd = 1323105, XrefRangeStart = 1323100, XrefRangeEnd = 1323104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterChannel(IChannel chnl)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chnl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_RegisterChannel_Public_Static_Void_IChannel_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600366F RID: 13935 RVA: 0x0012FB0C File Offset: 0x0012DD0C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1323162, RefRangeEnd = 1323165, XrefRangeStart = 1323105, XrefRangeEnd = 1323162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterChannel(IChannel chnl, bool ensureSecurity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chnl);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ensureSecurity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_RegisterChannel_Public_Static_Void_IChannel_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003670 RID: 13936 RVA: 0x0012FB6C File Offset: 0x0012DD6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1323339, RefRangeEnd = 1323340, XrefRangeStart = 1323165, XrefRangeEnd = 1323339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterChannelConfig(ChannelData channel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(channel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_RegisterChannelConfig_Internal_Static_Void_ChannelData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003671 RID: 13937 RVA: 0x0012FBB8 File Offset: 0x0012DDB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1323357, RefRangeEnd = 1323359, XrefRangeStart = 1323340, XrefRangeEnd = 1323357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateProvider(ProviderData prov)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prov);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_CreateProvider_Private_Static_Object_ProviderData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003672 RID: 13938 RVA: 0x0012FC18 File Offset: 0x0012DE18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1323421, RefRangeEnd = 1323422, XrefRangeStart = 1323359, XrefRangeEnd = 1323421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMessage SyncDispatchMessage(IMessage msg)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_SyncDispatchMessage_Public_Static_IMessage_IMessage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
			}
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x0012FC78 File Offset: 0x0012DE78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1323440, RefRangeEnd = 1323441, XrefRangeStart = 1323422, XrefRangeEnd = 1323440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReturnMessage CheckIncomingMessage(IMessage msg)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_CheckIncomingMessage_Private_Static_ReturnMessage_IMessage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReturnMessage>(intPtr3) : null;
			}
		}

		// Token: 0x06003674 RID: 13940 RVA: 0x0012FCD8 File Offset: 0x0012DED8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1323467, RefRangeEnd = 1323468, XrefRangeStart = 1323441, XrefRangeEnd = 1323467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMessage CheckReturnMessage(IMessage callMsg, IMessage retMsg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callMsg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(retMsg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_CheckReturnMessage_Internal_Static_IMessage_IMessage_IMessage_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x0012FD50 File Offset: 0x0012DF50
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLocalCall(IMessage callMsg)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callMsg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_IsLocalCall_Private_Static_Boolean_IMessage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003676 RID: 13942 RVA: 0x0012FDA8 File Offset: 0x0012DFA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1323512, RefRangeEnd = 1323515, XrefRangeStart = 1323468, XrefRangeEnd = 1323512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Object> GetCurrentChannelInfo()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelServices.NativeMethodInfoPtr_GetCurrentChannelInfo_Internal_Static_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x0012FDF0 File Offset: 0x0012DFF0
		// Note: this type is marked as 'beforefieldinit'.
		static ChannelServices()
		{
			Il2CppClassPointerStore<ChannelServices>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "ChannelServices");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr);
			ChannelServices.NativeFieldInfoPtr_registeredChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, "registeredChannels");
			ChannelServices.NativeFieldInfoPtr_delayedClientChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, "delayedClientChannels");
			ChannelServices.NativeFieldInfoPtr__crossContextSink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, "_crossContextSink");
			ChannelServices.NativeFieldInfoPtr_CrossContextUrl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, "CrossContextUrl");
			ChannelServices.NativeFieldInfoPtr_oldStartModeTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, "oldStartModeTypes");
			ChannelServices.NativeMethodInfoPtr_get_CrossContextChannel_Internal_Static_get_CrossContextChannel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670921);
			ChannelServices.NativeMethodInfoPtr_CreateClientChannelSinkChain_Internal_Static_IMessageSink_String_Object_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670922);
			ChannelServices.NativeMethodInfoPtr_CreateClientChannelSinkChain_Internal_Static_IMessageSink_IChannelSender_String_Il2CppReferenceArray_1_Object_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670923);
			ChannelServices.NativeMethodInfoPtr_RegisterChannel_Public_Static_Void_IChannel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670924);
			ChannelServices.NativeMethodInfoPtr_RegisterChannel_Public_Static_Void_IChannel_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670925);
			ChannelServices.NativeMethodInfoPtr_RegisterChannelConfig_Internal_Static_Void_ChannelData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670926);
			ChannelServices.NativeMethodInfoPtr_CreateProvider_Private_Static_Object_ProviderData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670927);
			ChannelServices.NativeMethodInfoPtr_SyncDispatchMessage_Public_Static_IMessage_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670928);
			ChannelServices.NativeMethodInfoPtr_CheckIncomingMessage_Private_Static_ReturnMessage_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670929);
			ChannelServices.NativeMethodInfoPtr_CheckReturnMessage_Internal_Static_IMessage_IMessage_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670930);
			ChannelServices.NativeMethodInfoPtr_IsLocalCall_Private_Static_Boolean_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670931);
			ChannelServices.NativeMethodInfoPtr_GetCurrentChannelInfo_Internal_Static_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelServices>.NativeClassPtr, 100670932);
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x0000215C File Offset: 0x0000035C
		public ChannelServices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06003679 RID: 13945 RVA: 0x0012FF74 File Offset: 0x0012E174
		// (set) Token: 0x0600367A RID: 13946 RVA: 0x0012FF9F File Offset: 0x0012E19F
		public unsafe static ArrayList registeredChannels
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ChannelServices.NativeFieldInfoPtr_registeredChannels, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ChannelServices.NativeFieldInfoPtr_registeredChannels, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x0600367B RID: 13947 RVA: 0x0012FFB4 File Offset: 0x0012E1B4
		// (set) Token: 0x0600367C RID: 13948 RVA: 0x0012FFDF File Offset: 0x0012E1DF
		public unsafe static ArrayList delayedClientChannels
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ChannelServices.NativeFieldInfoPtr_delayedClientChannels, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ChannelServices.NativeFieldInfoPtr_delayedClientChannels, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x0600367D RID: 13949 RVA: 0x0012FFF4 File Offset: 0x0012E1F4
		// (set) Token: 0x0600367E RID: 13950 RVA: 0x0013001F File Offset: 0x0012E21F
		public unsafe static CrossContextChannel _crossContextSink
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ChannelServices.NativeFieldInfoPtr__crossContextSink, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CrossContextChannel>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ChannelServices.NativeFieldInfoPtr__crossContextSink, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x0600367F RID: 13951 RVA: 0x00130034 File Offset: 0x0012E234
		// (set) Token: 0x06003680 RID: 13952 RVA: 0x00130054 File Offset: 0x0012E254
		public unsafe static string CrossContextUrl
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ChannelServices.NativeFieldInfoPtr_CrossContextUrl, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ChannelServices.NativeFieldInfoPtr_CrossContextUrl, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06003681 RID: 13953 RVA: 0x0013006C File Offset: 0x0012E26C
		// (set) Token: 0x06003682 RID: 13954 RVA: 0x00130097 File Offset: 0x0012E297
		public unsafe static IList oldStartModeTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ChannelServices.NativeFieldInfoPtr_oldStartModeTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ChannelServices.NativeFieldInfoPtr_oldStartModeTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002F2D RID: 12077
		private static readonly IntPtr NativeFieldInfoPtr_registeredChannels;

		// Token: 0x04002F2E RID: 12078
		private static readonly IntPtr NativeFieldInfoPtr_delayedClientChannels;

		// Token: 0x04002F2F RID: 12079
		private static readonly IntPtr NativeFieldInfoPtr__crossContextSink;

		// Token: 0x04002F30 RID: 12080
		private static readonly IntPtr NativeFieldInfoPtr_CrossContextUrl;

		// Token: 0x04002F31 RID: 12081
		private static readonly IntPtr NativeFieldInfoPtr_oldStartModeTypes;

		// Token: 0x04002F32 RID: 12082
		private static readonly IntPtr NativeMethodInfoPtr_get_CrossContextChannel_Internal_Static_get_CrossContextChannel_0;

		// Token: 0x04002F33 RID: 12083
		private static readonly IntPtr NativeMethodInfoPtr_CreateClientChannelSinkChain_Internal_Static_IMessageSink_String_Object_byref_String_0;

		// Token: 0x04002F34 RID: 12084
		private static readonly IntPtr NativeMethodInfoPtr_CreateClientChannelSinkChain_Internal_Static_IMessageSink_IChannelSender_String_Il2CppReferenceArray_1_Object_byref_String_0;

		// Token: 0x04002F35 RID: 12085
		private static readonly IntPtr NativeMethodInfoPtr_RegisterChannel_Public_Static_Void_IChannel_0;

		// Token: 0x04002F36 RID: 12086
		private static readonly IntPtr NativeMethodInfoPtr_RegisterChannel_Public_Static_Void_IChannel_Boolean_0;

		// Token: 0x04002F37 RID: 12087
		private static readonly IntPtr NativeMethodInfoPtr_RegisterChannelConfig_Internal_Static_Void_ChannelData_0;

		// Token: 0x04002F38 RID: 12088
		private static readonly IntPtr NativeMethodInfoPtr_CreateProvider_Private_Static_Object_ProviderData_0;

		// Token: 0x04002F39 RID: 12089
		private static readonly IntPtr NativeMethodInfoPtr_SyncDispatchMessage_Public_Static_IMessage_IMessage_0;

		// Token: 0x04002F3A RID: 12090
		private static readonly IntPtr NativeMethodInfoPtr_CheckIncomingMessage_Private_Static_ReturnMessage_IMessage_0;

		// Token: 0x04002F3B RID: 12091
		private static readonly IntPtr NativeMethodInfoPtr_CheckReturnMessage_Internal_Static_IMessage_IMessage_IMessage_0;

		// Token: 0x04002F3C RID: 12092
		private static readonly IntPtr NativeMethodInfoPtr_IsLocalCall_Private_Static_Boolean_IMessage_0;

		// Token: 0x04002F3D RID: 12093
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentChannelInfo_Internal_Static_Il2CppReferenceArray_1_Object_0;
	}
}
