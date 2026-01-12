using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x0200047F RID: 1151
	[Serializable]
	public class CallContextRemotingData : Object
	{
		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x060037A0 RID: 14240 RVA: 0x00134F0C File Offset: 0x0013310C
		// (set) Token: 0x060037A1 RID: 14241 RVA: 0x00134F58 File Offset: 0x00133158
		public unsafe string LogicalCallID
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContextRemotingData.NativeMethodInfoPtr_get_LogicalCallID_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContextRemotingData.NativeMethodInfoPtr_set_LogicalCallID_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x060037A2 RID: 14242 RVA: 0x00134FB4 File Offset: 0x001331B4
		public unsafe bool HasInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContextRemotingData.NativeMethodInfoPtr_get_HasInfo_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060037A3 RID: 14243 RVA: 0x00135004 File Offset: 0x00133204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324475, XrefRangeEnd = 1324480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContextRemotingData.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060037A4 RID: 14244 RVA: 0x0013505C File Offset: 0x0013325C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallContextRemotingData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallContextRemotingData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContextRemotingData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060037A5 RID: 14245 RVA: 0x001350A8 File Offset: 0x001332A8
		// Note: this type is marked as 'beforefieldinit'.
		static CallContextRemotingData()
		{
			Il2CppClassPointerStore<CallContextRemotingData>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "CallContextRemotingData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallContextRemotingData>.NativeClassPtr);
			CallContextRemotingData.NativeFieldInfoPtr__logicalCallID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallContextRemotingData>.NativeClassPtr, "_logicalCallID");
			CallContextRemotingData.NativeMethodInfoPtr_get_LogicalCallID_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContextRemotingData>.NativeClassPtr, 100671054);
			CallContextRemotingData.NativeMethodInfoPtr_set_LogicalCallID_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContextRemotingData>.NativeClassPtr, 100671055);
			CallContextRemotingData.NativeMethodInfoPtr_get_HasInfo_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContextRemotingData>.NativeClassPtr, 100671056);
			CallContextRemotingData.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContextRemotingData>.NativeClassPtr, 100671057);
			CallContextRemotingData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContextRemotingData>.NativeClassPtr, 100671058);
		}

		// Token: 0x060037A6 RID: 14246 RVA: 0x0000215C File Offset: 0x0000035C
		public CallContextRemotingData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x060037A7 RID: 14247 RVA: 0x00135150 File Offset: 0x00133350
		// (set) Token: 0x060037A8 RID: 14248 RVA: 0x00135179 File Offset: 0x00133379
		public unsafe string _logicalCallID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallContextRemotingData.NativeFieldInfoPtr__logicalCallID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallContextRemotingData.NativeFieldInfoPtr__logicalCallID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002FE5 RID: 12261
		private static readonly IntPtr NativeFieldInfoPtr__logicalCallID;

		// Token: 0x04002FE6 RID: 12262
		private static readonly IntPtr NativeMethodInfoPtr_get_LogicalCallID_Internal_get_String_0;

		// Token: 0x04002FE7 RID: 12263
		private static readonly IntPtr NativeMethodInfoPtr_set_LogicalCallID_Internal_set_Void_String_0;

		// Token: 0x04002FE8 RID: 12264
		private static readonly IntPtr NativeMethodInfoPtr_get_HasInfo_Internal_get_Boolean_0;

		// Token: 0x04002FE9 RID: 12265
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

		// Token: 0x04002FEA RID: 12266
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
