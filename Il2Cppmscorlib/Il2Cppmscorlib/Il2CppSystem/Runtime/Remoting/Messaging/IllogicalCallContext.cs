using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x0200047B RID: 1147
	public class IllogicalCallContext : Object
	{
		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06003764 RID: 14180 RVA: 0x00133DDC File Offset: 0x00131FDC
		public unsafe Hashtable Datastore
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1324244, RefRangeEnd = 1324246, XrefRangeStart = 1324239, XrefRangeEnd = 1324244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IllogicalCallContext.NativeMethodInfoPtr_get_Datastore_Private_get_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr3) : null;
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06003765 RID: 14181 RVA: 0x00133E34 File Offset: 0x00132034
		// (set) Token: 0x06003766 RID: 14182 RVA: 0x00133E8C File Offset: 0x0013208C
		public unsafe Object HostContext
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IllogicalCallContext.NativeMethodInfoPtr_get_HostContext_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IllogicalCallContext.NativeMethodInfoPtr_set_HostContext_Internal_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06003767 RID: 14183 RVA: 0x00133EE8 File Offset: 0x001320E8
		public unsafe bool HasUserData
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1324246, RefRangeEnd = 1324248, XrefRangeStart = 1324246, XrefRangeEnd = 1324246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IllogicalCallContext.NativeMethodInfoPtr_get_HasUserData_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x00133F38 File Offset: 0x00132138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324248, XrefRangeEnd = 1324250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeNamedDataSlot(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IllogicalCallContext.NativeMethodInfoPtr_FreeNamedDataSlot_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003769 RID: 14185 RVA: 0x00133F94 File Offset: 0x00132194
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1324274, RefRangeEnd = 1324275, XrefRangeStart = 1324250, XrefRangeEnd = 1324274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IllogicalCallContext CreateCopy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IllogicalCallContext.NativeMethodInfoPtr_CreateCopy_Public_IllogicalCallContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IllogicalCallContext>(intPtr3) : null;
		}

		// Token: 0x0600376A RID: 14186 RVA: 0x00133FEC File Offset: 0x001321EC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IllogicalCallContext()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IllogicalCallContext.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600376B RID: 14187 RVA: 0x00134038 File Offset: 0x00132238
		// Note: this type is marked as 'beforefieldinit'.
		static IllogicalCallContext()
		{
			Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "IllogicalCallContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr);
			IllogicalCallContext.NativeFieldInfoPtr_m_Datastore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr, "m_Datastore");
			IllogicalCallContext.NativeFieldInfoPtr_m_HostContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr, "m_HostContext");
			IllogicalCallContext.NativeMethodInfoPtr_get_Datastore_Private_get_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr, 100671028);
			IllogicalCallContext.NativeMethodInfoPtr_get_HostContext_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr, 100671029);
			IllogicalCallContext.NativeMethodInfoPtr_set_HostContext_Internal_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr, 100671030);
			IllogicalCallContext.NativeMethodInfoPtr_get_HasUserData_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr, 100671031);
			IllogicalCallContext.NativeMethodInfoPtr_FreeNamedDataSlot_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr, 100671032);
			IllogicalCallContext.NativeMethodInfoPtr_CreateCopy_Public_IllogicalCallContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr, 100671033);
			IllogicalCallContext.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IllogicalCallContext>.NativeClassPtr, 100671034);
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x0000215C File Offset: 0x0000035C
		public IllogicalCallContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x0600376D RID: 14189 RVA: 0x0013411C File Offset: 0x0013231C
		// (set) Token: 0x0600376E RID: 14190 RVA: 0x00134150 File Offset: 0x00132350
		public unsafe Hashtable m_Datastore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IllogicalCallContext.NativeFieldInfoPtr_m_Datastore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IllogicalCallContext.NativeFieldInfoPtr_m_Datastore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x0600376F RID: 14191 RVA: 0x00134178 File Offset: 0x00132378
		// (set) Token: 0x06003770 RID: 14192 RVA: 0x001341AC File Offset: 0x001323AC
		public unsafe Object m_HostContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IllogicalCallContext.NativeFieldInfoPtr_m_HostContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IllogicalCallContext.NativeFieldInfoPtr_m_HostContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002FBF RID: 12223
		private static readonly IntPtr NativeFieldInfoPtr_m_Datastore;

		// Token: 0x04002FC0 RID: 12224
		private static readonly IntPtr NativeFieldInfoPtr_m_HostContext;

		// Token: 0x04002FC1 RID: 12225
		private static readonly IntPtr NativeMethodInfoPtr_get_Datastore_Private_get_Hashtable_0;

		// Token: 0x04002FC2 RID: 12226
		private static readonly IntPtr NativeMethodInfoPtr_get_HostContext_Internal_get_Object_0;

		// Token: 0x04002FC3 RID: 12227
		private static readonly IntPtr NativeMethodInfoPtr_set_HostContext_Internal_set_Void_Object_0;

		// Token: 0x04002FC4 RID: 12228
		private static readonly IntPtr NativeMethodInfoPtr_get_HasUserData_Internal_get_Boolean_0;

		// Token: 0x04002FC5 RID: 12229
		private static readonly IntPtr NativeMethodInfoPtr_FreeNamedDataSlot_Public_Void_String_0;

		// Token: 0x04002FC6 RID: 12230
		private static readonly IntPtr NativeMethodInfoPtr_CreateCopy_Public_IllogicalCallContext_0;

		// Token: 0x04002FC7 RID: 12231
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
