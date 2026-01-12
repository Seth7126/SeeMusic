using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x02000460 RID: 1120
	public class CrossAppDomainSink : Object
	{
		// Token: 0x06003699 RID: 13977 RVA: 0x0013070C File Offset: 0x0012E90C
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CrossAppDomainSink(int domainID)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref domainID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossAppDomainSink.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x0013076C File Offset: 0x0012E96C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1323606, RefRangeEnd = 1323607, XrefRangeStart = 1323576, XrefRangeEnd = 1323606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CrossAppDomainSink GetSink(int domainID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref domainID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossAppDomainSink.NativeMethodInfoPtr_GetSink_Internal_Static_CrossAppDomainSink_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CrossAppDomainSink>(intPtr3) : null;
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x0600369B RID: 13979 RVA: 0x001307C8 File Offset: 0x0012E9C8
		public unsafe int TargetDomainId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossAppDomainSink.NativeMethodInfoPtr_get_TargetDomainId_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600369C RID: 13980 RVA: 0x00130818 File Offset: 0x0012EA18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323607, XrefRangeEnd = 1323618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CrossAppDomainSink.ProcessMessageRes ProcessMessageInDomain(Il2CppStructArray<byte> arrRequest, CADMethodCallMessage cadMsg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arrRequest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cadMsg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossAppDomainSink.NativeMethodInfoPtr_ProcessMessageInDomain_Private_Static_ProcessMessageRes_Il2CppStructArray_1_Byte_CADMethodCallMessage_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new CrossAppDomainSink.ProcessMessageRes(intPtr);
		}

		// Token: 0x0600369D RID: 13981 RVA: 0x00130884 File Offset: 0x0012EA84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323618, XrefRangeEnd = 1323661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMessage SyncProcessMessage(IMessage msgRequest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msgRequest);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CrossAppDomainSink.NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_New_IMessage_IMessage_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
			}
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x001308FC File Offset: 0x0012EAFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323661, XrefRangeEnd = 1323674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMessageCtrl AsyncProcessMessage(IMessage reqMsg, IMessageSink replySink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reqMsg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(replySink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CrossAppDomainSink.NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_New_IMessageCtrl_IMessage_IMessageSink_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageCtrl>(intPtr3) : null;
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x0013098C File Offset: 0x0012EB8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323674, XrefRangeEnd = 1323681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendAsyncMessage(Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossAppDomainSink.NativeMethodInfoPtr_SendAsyncMessage_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060036A0 RID: 13984 RVA: 0x001309E8 File Offset: 0x0012EBE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323681, XrefRangeEnd = 1323687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _AsyncProcessMessage_b__10_0(Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossAppDomainSink.NativeMethodInfoPtr__AsyncProcessMessage_b__10_0_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x00130A44 File Offset: 0x0012EC44
		// Note: this type is marked as 'beforefieldinit'.
		static CrossAppDomainSink()
		{
			Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "CrossAppDomainSink");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr);
			CrossAppDomainSink.NativeFieldInfoPtr_s_sinks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, "s_sinks");
			CrossAppDomainSink.NativeFieldInfoPtr_processMessageMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, "processMessageMethod");
			CrossAppDomainSink.NativeFieldInfoPtr__domainID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, "_domainID");
			CrossAppDomainSink.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, 100670945);
			CrossAppDomainSink.NativeMethodInfoPtr_GetSink_Internal_Static_CrossAppDomainSink_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, 100670946);
			CrossAppDomainSink.NativeMethodInfoPtr_get_TargetDomainId_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, 100670947);
			CrossAppDomainSink.NativeMethodInfoPtr_ProcessMessageInDomain_Private_Static_ProcessMessageRes_Il2CppStructArray_1_Byte_CADMethodCallMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, 100670948);
			CrossAppDomainSink.NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_New_IMessage_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, 100670949);
			CrossAppDomainSink.NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_New_IMessageCtrl_IMessage_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, 100670950);
			CrossAppDomainSink.NativeMethodInfoPtr_SendAsyncMessage_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, 100670951);
			CrossAppDomainSink.NativeMethodInfoPtr__AsyncProcessMessage_b__10_0_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, 100670953);
		}

		// Token: 0x060036A2 RID: 13986 RVA: 0x0000215C File Offset: 0x0000035C
		public CrossAppDomainSink(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x060036A3 RID: 13987 RVA: 0x00130B50 File Offset: 0x0012ED50
		// (set) Token: 0x060036A4 RID: 13988 RVA: 0x00130B7B File Offset: 0x0012ED7B
		public unsafe static Hashtable s_sinks
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CrossAppDomainSink.NativeFieldInfoPtr_s_sinks, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CrossAppDomainSink.NativeFieldInfoPtr_s_sinks, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x060036A5 RID: 13989 RVA: 0x00130B90 File Offset: 0x0012ED90
		// (set) Token: 0x060036A6 RID: 13990 RVA: 0x00130BBB File Offset: 0x0012EDBB
		public unsafe static MethodInfo processMessageMethod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CrossAppDomainSink.NativeFieldInfoPtr_processMessageMethod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CrossAppDomainSink.NativeFieldInfoPtr_processMessageMethod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x060036A7 RID: 13991 RVA: 0x00130BD0 File Offset: 0x0012EDD0
		// (set) Token: 0x060036A8 RID: 13992 RVA: 0x00130BF8 File Offset: 0x0012EDF8
		public unsafe int _domainID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainSink.NativeFieldInfoPtr__domainID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainSink.NativeFieldInfoPtr__domainID)) = value;
			}
		}

		// Token: 0x04002F4C RID: 12108
		private static readonly IntPtr NativeFieldInfoPtr_s_sinks;

		// Token: 0x04002F4D RID: 12109
		private static readonly IntPtr NativeFieldInfoPtr_processMessageMethod;

		// Token: 0x04002F4E RID: 12110
		private static readonly IntPtr NativeFieldInfoPtr__domainID;

		// Token: 0x04002F4F RID: 12111
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x04002F50 RID: 12112
		private static readonly IntPtr NativeMethodInfoPtr_GetSink_Internal_Static_CrossAppDomainSink_Int32_0;

		// Token: 0x04002F51 RID: 12113
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetDomainId_Internal_get_Int32_0;

		// Token: 0x04002F52 RID: 12114
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMessageInDomain_Private_Static_ProcessMessageRes_Il2CppStructArray_1_Byte_CADMethodCallMessage_0;

		// Token: 0x04002F53 RID: 12115
		private static readonly IntPtr NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_New_IMessage_IMessage_0;

		// Token: 0x04002F54 RID: 12116
		private static readonly IntPtr NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_New_IMessageCtrl_IMessage_IMessageSink_0;

		// Token: 0x04002F55 RID: 12117
		private static readonly IntPtr NativeMethodInfoPtr_SendAsyncMessage_Public_Void_Object_0;

		// Token: 0x04002F56 RID: 12118
		private static readonly IntPtr NativeMethodInfoPtr__AsyncProcessMessage_b__10_0_Private_Void_Object_0;

		// Token: 0x02000461 RID: 1121
		public sealed class ProcessMessageRes : ValueType
		{
			// Token: 0x060036A9 RID: 13993 RVA: 0x00130C1C File Offset: 0x0012EE1C
			// Note: this type is marked as 'beforefieldinit'.
			static ProcessMessageRes()
			{
				Il2CppClassPointerStore<CrossAppDomainSink.ProcessMessageRes>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CrossAppDomainSink>.NativeClassPtr, "ProcessMessageRes");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CrossAppDomainSink.ProcessMessageRes>.NativeClassPtr);
				CrossAppDomainSink.ProcessMessageRes.NativeFieldInfoPtr_arrResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossAppDomainSink.ProcessMessageRes>.NativeClassPtr, "arrResponse");
				CrossAppDomainSink.ProcessMessageRes.NativeFieldInfoPtr_cadMrm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CrossAppDomainSink.ProcessMessageRes>.NativeClassPtr, "cadMrm");
			}

			// Token: 0x060036AA RID: 13994 RVA: 0x00007B0B File Offset: 0x00005D0B
			public ProcessMessageRes(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060036AB RID: 13995 RVA: 0x00130C6F File Offset: 0x0012EE6F
			public ProcessMessageRes()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CrossAppDomainSink.ProcessMessageRes>.NativeClassPtr))
			{
			}

			// Token: 0x17000C1B RID: 3099
			// (get) Token: 0x060036AC RID: 13996 RVA: 0x00130C84 File Offset: 0x0012EE84
			// (set) Token: 0x060036AD RID: 13997 RVA: 0x00130CB8 File Offset: 0x0012EEB8
			public unsafe Il2CppStructArray<byte> arrResponse
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainSink.ProcessMessageRes.NativeFieldInfoPtr_arrResponse);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainSink.ProcessMessageRes.NativeFieldInfoPtr_arrResponse), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C1C RID: 3100
			// (get) Token: 0x060036AE RID: 13998 RVA: 0x00130CE0 File Offset: 0x0012EEE0
			// (set) Token: 0x060036AF RID: 13999 RVA: 0x00130D14 File Offset: 0x0012EF14
			public unsafe CADMethodReturnMessage cadMrm
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainSink.ProcessMessageRes.NativeFieldInfoPtr_cadMrm);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CADMethodReturnMessage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CrossAppDomainSink.ProcessMessageRes.NativeFieldInfoPtr_cadMrm), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002F57 RID: 12119
			private static readonly IntPtr NativeFieldInfoPtr_arrResponse;

			// Token: 0x04002F58 RID: 12120
			private static readonly IntPtr NativeFieldInfoPtr_cadMrm;
		}
	}
}
