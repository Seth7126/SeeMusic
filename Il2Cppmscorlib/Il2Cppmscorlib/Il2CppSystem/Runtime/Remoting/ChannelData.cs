using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x0200042D RID: 1069
	public class ChannelData : Object
	{
		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06003438 RID: 13368 RVA: 0x00124C18 File Offset: 0x00122E18
		public unsafe ArrayList ServerProviders
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1319912, RefRangeEnd = 1319914, XrefRangeStart = 1319907, XrefRangeEnd = 1319912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelData.NativeMethodInfoPtr_get_ServerProviders_Internal_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06003439 RID: 13369 RVA: 0x00124C70 File Offset: 0x00122E70
		public unsafe ArrayList ClientProviders
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1319919, RefRangeEnd = 1319920, XrefRangeStart = 1319914, XrefRangeEnd = 1319919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelData.NativeMethodInfoPtr_get_ClientProviders_Public_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x0600343A RID: 13370 RVA: 0x00124CC8 File Offset: 0x00122EC8
		public unsafe Hashtable CustomProperties
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1319925, RefRangeEnd = 1319927, XrefRangeStart = 1319920, XrefRangeEnd = 1319925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelData.NativeMethodInfoPtr_get_CustomProperties_Public_get_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr3) : null;
			}
		}

		// Token: 0x0600343B RID: 13371 RVA: 0x00124D20 File Offset: 0x00122F20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1320020, RefRangeEnd = 1320021, XrefRangeStart = 1319927, XrefRangeEnd = 1320020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyFrom(ChannelData other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelData.NativeMethodInfoPtr_CopyFrom_Public_Void_ChannelData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600343C RID: 13372 RVA: 0x00124D7C File Offset: 0x00122F7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320021, XrefRangeEnd = 1320037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ChannelData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChannelData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600343D RID: 13373 RVA: 0x00124DC8 File Offset: 0x00122FC8
		// Note: this type is marked as 'beforefieldinit'.
		static ChannelData()
		{
			Il2CppClassPointerStore<ChannelData>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "ChannelData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChannelData>.NativeClassPtr);
			ChannelData.NativeFieldInfoPtr_Ref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, "Ref");
			ChannelData.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, "Type");
			ChannelData.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, "Id");
			ChannelData.NativeFieldInfoPtr_DelayLoadAsClientChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, "DelayLoadAsClientChannel");
			ChannelData.NativeFieldInfoPtr__serverProviders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, "_serverProviders");
			ChannelData.NativeFieldInfoPtr__clientProviders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, "_clientProviders");
			ChannelData.NativeFieldInfoPtr__customProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, "_customProperties");
			ChannelData.NativeMethodInfoPtr_get_ServerProviders_Internal_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, 100670654);
			ChannelData.NativeMethodInfoPtr_get_ClientProviders_Public_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, 100670655);
			ChannelData.NativeMethodInfoPtr_get_CustomProperties_Public_get_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, 100670656);
			ChannelData.NativeMethodInfoPtr_CopyFrom_Public_Void_ChannelData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, 100670657);
			ChannelData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelData>.NativeClassPtr, 100670658);
		}

		// Token: 0x0600343E RID: 13374 RVA: 0x0000215C File Offset: 0x0000035C
		public ChannelData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x0600343F RID: 13375 RVA: 0x00124EE8 File Offset: 0x001230E8
		// (set) Token: 0x06003440 RID: 13376 RVA: 0x00124F11 File Offset: 0x00123111
		public unsafe string Ref
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr_Ref);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr_Ref), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06003441 RID: 13377 RVA: 0x00124F38 File Offset: 0x00123138
		// (set) Token: 0x06003442 RID: 13378 RVA: 0x00124F61 File Offset: 0x00123161
		public unsafe string Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr_Type);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr_Type), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06003443 RID: 13379 RVA: 0x00124F88 File Offset: 0x00123188
		// (set) Token: 0x06003444 RID: 13380 RVA: 0x00124FB1 File Offset: 0x001231B1
		public unsafe string Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr_Id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr_Id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06003445 RID: 13381 RVA: 0x00124FD8 File Offset: 0x001231D8
		// (set) Token: 0x06003446 RID: 13382 RVA: 0x00125001 File Offset: 0x00123201
		public unsafe string DelayLoadAsClientChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr_DelayLoadAsClientChannel);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr_DelayLoadAsClientChannel), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06003447 RID: 13383 RVA: 0x00125028 File Offset: 0x00123228
		// (set) Token: 0x06003448 RID: 13384 RVA: 0x0012505C File Offset: 0x0012325C
		public unsafe ArrayList _serverProviders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr__serverProviders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr__serverProviders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06003449 RID: 13385 RVA: 0x00125084 File Offset: 0x00123284
		// (set) Token: 0x0600344A RID: 13386 RVA: 0x001250B8 File Offset: 0x001232B8
		public unsafe ArrayList _clientProviders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr__clientProviders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr__clientProviders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x0600344B RID: 13387 RVA: 0x001250E0 File Offset: 0x001232E0
		// (set) Token: 0x0600344C RID: 13388 RVA: 0x00125114 File Offset: 0x00123314
		public unsafe Hashtable _customProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr__customProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelData.NativeFieldInfoPtr__customProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002DB9 RID: 11705
		private static readonly IntPtr NativeFieldInfoPtr_Ref;

		// Token: 0x04002DBA RID: 11706
		private static readonly IntPtr NativeFieldInfoPtr_Type;

		// Token: 0x04002DBB RID: 11707
		private static readonly IntPtr NativeFieldInfoPtr_Id;

		// Token: 0x04002DBC RID: 11708
		private static readonly IntPtr NativeFieldInfoPtr_DelayLoadAsClientChannel;

		// Token: 0x04002DBD RID: 11709
		private static readonly IntPtr NativeFieldInfoPtr__serverProviders;

		// Token: 0x04002DBE RID: 11710
		private static readonly IntPtr NativeFieldInfoPtr__clientProviders;

		// Token: 0x04002DBF RID: 11711
		private static readonly IntPtr NativeFieldInfoPtr__customProperties;

		// Token: 0x04002DC0 RID: 11712
		private static readonly IntPtr NativeMethodInfoPtr_get_ServerProviders_Internal_get_ArrayList_0;

		// Token: 0x04002DC1 RID: 11713
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientProviders_Public_get_ArrayList_0;

		// Token: 0x04002DC2 RID: 11714
		private static readonly IntPtr NativeMethodInfoPtr_get_CustomProperties_Public_get_Hashtable_0;

		// Token: 0x04002DC3 RID: 11715
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Void_ChannelData_0;

		// Token: 0x04002DC4 RID: 11716
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
