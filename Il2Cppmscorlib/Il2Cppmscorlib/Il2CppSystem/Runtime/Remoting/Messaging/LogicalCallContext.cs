using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x0200047C RID: 1148
	[Serializable]
	public sealed class LogicalCallContext : Object
	{
		// Token: 0x06003771 RID: 14193 RVA: 0x001341D4 File Offset: 0x001323D4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LogicalCallContext()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x00134220 File Offset: 0x00132420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324278, XrefRangeEnd = 1324325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LogicalCallContext(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x001342A0 File Offset: 0x001324A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324325, XrefRangeEnd = 1324357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetObjectData(SerializationInfo info, StreamingContext context)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x00134318 File Offset: 0x00132518
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1324424, RefRangeEnd = 1324428, XrefRangeStart = 1324357, XrefRangeEnd = 1324424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x00134370 File Offset: 0x00132570
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324448, RefRangeEnd = 1324449, XrefRangeStart = 1324428, XrefRangeEnd = 1324448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Merge(LogicalCallContext lc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.NativeMethodInfoPtr_Merge_Internal_Void_LogicalCallContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06003776 RID: 14198 RVA: 0x001343CC File Offset: 0x001325CC
		public unsafe bool HasInfo
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1324449, RefRangeEnd = 1324451, XrefRangeStart = 1324449, XrefRangeEnd = 1324449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.NativeMethodInfoPtr_get_HasInfo_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06003777 RID: 14199 RVA: 0x0013441C File Offset: 0x0013261C
		public unsafe bool HasUserData
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1324246, RefRangeEnd = 1324248, XrefRangeStart = 1324246, XrefRangeEnd = 1324248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.NativeMethodInfoPtr_get_HasUserData_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06003778 RID: 14200 RVA: 0x0013446C File Offset: 0x0013266C
		public unsafe Hashtable Datastore
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1324456, RefRangeEnd = 1324464, XrefRangeStart = 1324451, XrefRangeEnd = 1324456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.NativeMethodInfoPtr_get_Datastore_Private_get_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr3) : null;
			}
		}

		// Token: 0x06003779 RID: 14201 RVA: 0x001344C4 File Offset: 0x001326C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324464, XrefRangeEnd = 1324466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetData(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.NativeMethodInfoPtr_GetData_Public_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600377A RID: 14202 RVA: 0x00134534 File Offset: 0x00132734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324466, XrefRangeEnd = 1324470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetData(string name, Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.NativeMethodInfoPtr_SetData_Public_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600377B RID: 14203 RVA: 0x001345A8 File Offset: 0x001327A8
		// Note: this type is marked as 'beforefieldinit'.
		static LogicalCallContext()
		{
			Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "LogicalCallContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr);
			LogicalCallContext.NativeFieldInfoPtr_s_callContextType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, "s_callContextType");
			LogicalCallContext.NativeFieldInfoPtr_s_CorrelationMgrSlotName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, "s_CorrelationMgrSlotName");
			LogicalCallContext.NativeFieldInfoPtr_m_Datastore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, "m_Datastore");
			LogicalCallContext.NativeFieldInfoPtr_m_RemotingData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, "m_RemotingData");
			LogicalCallContext.NativeFieldInfoPtr_m_SecurityData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, "m_SecurityData");
			LogicalCallContext.NativeFieldInfoPtr_m_HostContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, "m_HostContext");
			LogicalCallContext.NativeFieldInfoPtr_m_IsCorrelationMgr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, "m_IsCorrelationMgr");
			LogicalCallContext.NativeFieldInfoPtr__sendHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, "_sendHeaders");
			LogicalCallContext.NativeFieldInfoPtr__recvHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, "_recvHeaders");
			LogicalCallContext.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, 100671035);
			LogicalCallContext.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, 100671036);
			LogicalCallContext.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, 100671037);
			LogicalCallContext.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, 100671038);
			LogicalCallContext.NativeMethodInfoPtr_Merge_Internal_Void_LogicalCallContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, 100671039);
			LogicalCallContext.NativeMethodInfoPtr_get_HasInfo_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, 100671040);
			LogicalCallContext.NativeMethodInfoPtr_get_HasUserData_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, 100671041);
			LogicalCallContext.NativeMethodInfoPtr_get_Datastore_Private_get_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, 100671042);
			LogicalCallContext.NativeMethodInfoPtr_GetData_Public_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, 100671043);
			LogicalCallContext.NativeMethodInfoPtr_SetData_Public_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, 100671044);
		}

		// Token: 0x0600377C RID: 14204 RVA: 0x0000215C File Offset: 0x0000035C
		public LogicalCallContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x0600377D RID: 14205 RVA: 0x00134754 File Offset: 0x00132954
		// (set) Token: 0x0600377E RID: 14206 RVA: 0x0013477F File Offset: 0x0013297F
		public unsafe static Type s_callContextType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LogicalCallContext.NativeFieldInfoPtr_s_callContextType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LogicalCallContext.NativeFieldInfoPtr_s_callContextType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x0600377F RID: 14207 RVA: 0x00134794 File Offset: 0x00132994
		// (set) Token: 0x06003780 RID: 14208 RVA: 0x001347B4 File Offset: 0x001329B4
		public unsafe static string s_CorrelationMgrSlotName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LogicalCallContext.NativeFieldInfoPtr_s_CorrelationMgrSlotName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LogicalCallContext.NativeFieldInfoPtr_s_CorrelationMgrSlotName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06003781 RID: 14209 RVA: 0x001347CC File Offset: 0x001329CC
		// (set) Token: 0x06003782 RID: 14210 RVA: 0x00134800 File Offset: 0x00132A00
		public unsafe Hashtable m_Datastore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr_m_Datastore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr_m_Datastore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06003783 RID: 14211 RVA: 0x00134828 File Offset: 0x00132A28
		// (set) Token: 0x06003784 RID: 14212 RVA: 0x0013485C File Offset: 0x00132A5C
		public unsafe CallContextRemotingData m_RemotingData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr_m_RemotingData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallContextRemotingData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr_m_RemotingData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06003785 RID: 14213 RVA: 0x00134884 File Offset: 0x00132A84
		// (set) Token: 0x06003786 RID: 14214 RVA: 0x001348B8 File Offset: 0x00132AB8
		public unsafe CallContextSecurityData m_SecurityData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr_m_SecurityData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallContextSecurityData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr_m_SecurityData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06003787 RID: 14215 RVA: 0x001348E0 File Offset: 0x00132AE0
		// (set) Token: 0x06003788 RID: 14216 RVA: 0x00134914 File Offset: 0x00132B14
		public unsafe Object m_HostContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr_m_HostContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr_m_HostContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06003789 RID: 14217 RVA: 0x0013493C File Offset: 0x00132B3C
		// (set) Token: 0x0600378A RID: 14218 RVA: 0x00134964 File Offset: 0x00132B64
		public unsafe bool m_IsCorrelationMgr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr_m_IsCorrelationMgr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr_m_IsCorrelationMgr)) = value;
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x0600378B RID: 14219 RVA: 0x00134988 File Offset: 0x00132B88
		// (set) Token: 0x0600378C RID: 14220 RVA: 0x001349BC File Offset: 0x00132BBC
		public unsafe Il2CppReferenceArray<Header> _sendHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr__sendHeaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Header>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr__sendHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x0600378D RID: 14221 RVA: 0x001349E4 File Offset: 0x00132BE4
		// (set) Token: 0x0600378E RID: 14222 RVA: 0x00134A18 File Offset: 0x00132C18
		public unsafe Il2CppReferenceArray<Header> _recvHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr__recvHeaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Header>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.NativeFieldInfoPtr__recvHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002FC8 RID: 12232
		private static readonly IntPtr NativeFieldInfoPtr_s_callContextType;

		// Token: 0x04002FC9 RID: 12233
		private static readonly IntPtr NativeFieldInfoPtr_s_CorrelationMgrSlotName;

		// Token: 0x04002FCA RID: 12234
		private static readonly IntPtr NativeFieldInfoPtr_m_Datastore;

		// Token: 0x04002FCB RID: 12235
		private static readonly IntPtr NativeFieldInfoPtr_m_RemotingData;

		// Token: 0x04002FCC RID: 12236
		private static readonly IntPtr NativeFieldInfoPtr_m_SecurityData;

		// Token: 0x04002FCD RID: 12237
		private static readonly IntPtr NativeFieldInfoPtr_m_HostContext;

		// Token: 0x04002FCE RID: 12238
		private static readonly IntPtr NativeFieldInfoPtr_m_IsCorrelationMgr;

		// Token: 0x04002FCF RID: 12239
		private static readonly IntPtr NativeFieldInfoPtr__sendHeaders;

		// Token: 0x04002FD0 RID: 12240
		private static readonly IntPtr NativeFieldInfoPtr__recvHeaders;

		// Token: 0x04002FD1 RID: 12241
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04002FD2 RID: 12242
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002FD3 RID: 12243
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002FD4 RID: 12244
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

		// Token: 0x04002FD5 RID: 12245
		private static readonly IntPtr NativeMethodInfoPtr_Merge_Internal_Void_LogicalCallContext_0;

		// Token: 0x04002FD6 RID: 12246
		private static readonly IntPtr NativeMethodInfoPtr_get_HasInfo_Public_get_Boolean_0;

		// Token: 0x04002FD7 RID: 12247
		private static readonly IntPtr NativeMethodInfoPtr_get_HasUserData_Private_get_Boolean_0;

		// Token: 0x04002FD8 RID: 12248
		private static readonly IntPtr NativeMethodInfoPtr_get_Datastore_Private_get_Hashtable_0;

		// Token: 0x04002FD9 RID: 12249
		private static readonly IntPtr NativeMethodInfoPtr_GetData_Public_Object_String_0;

		// Token: 0x04002FDA RID: 12250
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Public_Void_String_Object_0;

		// Token: 0x0200047D RID: 1149
		public sealed class Reader : ValueType
		{
			// Token: 0x0600378F RID: 14223 RVA: 0x00134A40 File Offset: 0x00132C40
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Reader(LogicalCallContext ctx)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LogicalCallContext.Reader>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctx);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.Reader.NativeMethodInfoPtr__ctor_Public_Void_LogicalCallContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000C6A RID: 3178
			// (get) Token: 0x06003790 RID: 14224 RVA: 0x00134AA8 File Offset: 0x00132CA8
			public unsafe bool IsNull
			{
				[CallerCount(10)]
				[CachedScanResults(RefRangeStart = 706239, RefRangeEnd = 706249, XrefRangeStart = 706239, XrefRangeEnd = 706249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.Reader.NativeMethodInfoPtr_get_IsNull_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000C6B RID: 3179
			// (get) Token: 0x06003791 RID: 14225 RVA: 0x00134B00 File Offset: 0x00132D00
			public unsafe bool HasInfo
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.Reader.NativeMethodInfoPtr_get_HasInfo_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003792 RID: 14226 RVA: 0x00134B58 File Offset: 0x00132D58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324275, XrefRangeEnd = 1324278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LogicalCallContext Clone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.Reader.NativeMethodInfoPtr_Clone_Public_LogicalCallContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LogicalCallContext>(intPtr3) : null;
			}

			// Token: 0x06003793 RID: 14227 RVA: 0x00134BB4 File Offset: 0x00132DB4
			[CallerCount(0)]
			public unsafe Object GetData(string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalCallContext.Reader.NativeMethodInfoPtr_GetData_Public_Object_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06003794 RID: 14228 RVA: 0x00134C28 File Offset: 0x00132E28
			// Note: this type is marked as 'beforefieldinit'.
			static Reader()
			{
				Il2CppClassPointerStore<LogicalCallContext.Reader>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LogicalCallContext>.NativeClassPtr, "Reader");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LogicalCallContext.Reader>.NativeClassPtr);
				LogicalCallContext.Reader.NativeFieldInfoPtr_m_ctx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LogicalCallContext.Reader>.NativeClassPtr, "m_ctx");
				LogicalCallContext.Reader.NativeMethodInfoPtr__ctor_Public_Void_LogicalCallContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext.Reader>.NativeClassPtr, 100671046);
				LogicalCallContext.Reader.NativeMethodInfoPtr_get_IsNull_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext.Reader>.NativeClassPtr, 100671047);
				LogicalCallContext.Reader.NativeMethodInfoPtr_get_HasInfo_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext.Reader>.NativeClassPtr, 100671048);
				LogicalCallContext.Reader.NativeMethodInfoPtr_Clone_Public_LogicalCallContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext.Reader>.NativeClassPtr, 100671049);
				LogicalCallContext.Reader.NativeMethodInfoPtr_GetData_Public_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalCallContext.Reader>.NativeClassPtr, 100671050);
			}

			// Token: 0x06003795 RID: 14229 RVA: 0x00007B0B File Offset: 0x00005D0B
			public Reader(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06003796 RID: 14230 RVA: 0x00134CCB File Offset: 0x00132ECB
			public Reader()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LogicalCallContext.Reader>.NativeClassPtr))
			{
			}

			// Token: 0x17000C69 RID: 3177
			// (get) Token: 0x06003797 RID: 14231 RVA: 0x00134CE0 File Offset: 0x00132EE0
			// (set) Token: 0x06003798 RID: 14232 RVA: 0x00134D14 File Offset: 0x00132F14
			public unsafe LogicalCallContext m_ctx
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.Reader.NativeFieldInfoPtr_m_ctx);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LogicalCallContext>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalCallContext.Reader.NativeFieldInfoPtr_m_ctx), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002FDB RID: 12251
			private static readonly IntPtr NativeFieldInfoPtr_m_ctx;

			// Token: 0x04002FDC RID: 12252
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LogicalCallContext_0;

			// Token: 0x04002FDD RID: 12253
			private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_get_Boolean_0;

			// Token: 0x04002FDE RID: 12254
			private static readonly IntPtr NativeMethodInfoPtr_get_HasInfo_Public_get_Boolean_0;

			// Token: 0x04002FDF RID: 12255
			private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_LogicalCallContext_0;

			// Token: 0x04002FE0 RID: 12256
			private static readonly IntPtr NativeMethodInfoPtr_GetData_Public_Object_String_0;
		}
	}
}
