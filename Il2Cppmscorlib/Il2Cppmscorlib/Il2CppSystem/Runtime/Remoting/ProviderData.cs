using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x0200042E RID: 1070
	public class ProviderData : Object
	{
		// Token: 0x0600344D RID: 13389 RVA: 0x0012513C File Offset: 0x0012333C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1320092, RefRangeEnd = 1320096, XrefRangeStart = 1320037, XrefRangeEnd = 1320092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyFrom(ProviderData other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProviderData.NativeMethodInfoPtr_CopyFrom_Public_Void_ProviderData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600344E RID: 13390 RVA: 0x00125198 File Offset: 0x00123398
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1320103, RefRangeEnd = 1320105, XrefRangeStart = 1320096, XrefRangeEnd = 1320103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProviderData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProviderData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProviderData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600344F RID: 13391 RVA: 0x001251E4 File Offset: 0x001233E4
		// Note: this type is marked as 'beforefieldinit'.
		static ProviderData()
		{
			Il2CppClassPointerStore<ProviderData>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "ProviderData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProviderData>.NativeClassPtr);
			ProviderData.NativeFieldInfoPtr_Ref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProviderData>.NativeClassPtr, "Ref");
			ProviderData.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProviderData>.NativeClassPtr, "Type");
			ProviderData.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProviderData>.NativeClassPtr, "Id");
			ProviderData.NativeFieldInfoPtr_CustomProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProviderData>.NativeClassPtr, "CustomProperties");
			ProviderData.NativeFieldInfoPtr_CustomData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProviderData>.NativeClassPtr, "CustomData");
			ProviderData.NativeMethodInfoPtr_CopyFrom_Public_Void_ProviderData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProviderData>.NativeClassPtr, 100670659);
			ProviderData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProviderData>.NativeClassPtr, 100670660);
		}

		// Token: 0x06003450 RID: 13392 RVA: 0x0000215C File Offset: 0x0000035C
		public ProviderData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06003451 RID: 13393 RVA: 0x001252A0 File Offset: 0x001234A0
		// (set) Token: 0x06003452 RID: 13394 RVA: 0x001252C9 File Offset: 0x001234C9
		public unsafe string Ref
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProviderData.NativeFieldInfoPtr_Ref);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProviderData.NativeFieldInfoPtr_Ref), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06003453 RID: 13395 RVA: 0x001252F0 File Offset: 0x001234F0
		// (set) Token: 0x06003454 RID: 13396 RVA: 0x00125319 File Offset: 0x00123519
		public unsafe string Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProviderData.NativeFieldInfoPtr_Type);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProviderData.NativeFieldInfoPtr_Type), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06003455 RID: 13397 RVA: 0x00125340 File Offset: 0x00123540
		// (set) Token: 0x06003456 RID: 13398 RVA: 0x00125369 File Offset: 0x00123569
		public unsafe string Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProviderData.NativeFieldInfoPtr_Id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProviderData.NativeFieldInfoPtr_Id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x00125390 File Offset: 0x00123590
		// (set) Token: 0x06003458 RID: 13400 RVA: 0x001253C4 File Offset: 0x001235C4
		public unsafe Hashtable CustomProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProviderData.NativeFieldInfoPtr_CustomProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProviderData.NativeFieldInfoPtr_CustomProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06003459 RID: 13401 RVA: 0x001253EC File Offset: 0x001235EC
		// (set) Token: 0x0600345A RID: 13402 RVA: 0x00125420 File Offset: 0x00123620
		public unsafe IList CustomData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProviderData.NativeFieldInfoPtr_CustomData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProviderData.NativeFieldInfoPtr_CustomData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002DC5 RID: 11717
		private static readonly IntPtr NativeFieldInfoPtr_Ref;

		// Token: 0x04002DC6 RID: 11718
		private static readonly IntPtr NativeFieldInfoPtr_Type;

		// Token: 0x04002DC7 RID: 11719
		private static readonly IntPtr NativeFieldInfoPtr_Id;

		// Token: 0x04002DC8 RID: 11720
		private static readonly IntPtr NativeFieldInfoPtr_CustomProperties;

		// Token: 0x04002DC9 RID: 11721
		private static readonly IntPtr NativeFieldInfoPtr_CustomData;

		// Token: 0x04002DCA RID: 11722
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Void_ProviderData_0;

		// Token: 0x04002DCB RID: 11723
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
