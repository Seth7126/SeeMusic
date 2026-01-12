using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.X509;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000166 RID: 358
	public sealed class X509Store : Object
	{
		// Token: 0x060014AF RID: 5295 RVA: 0x0006B36C File Offset: 0x0006956C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 587939, RefRangeEnd = 587944, XrefRangeStart = 587930, XrefRangeEnd = 587939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Store(StoreName storeName, StoreLocation storeLocation)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Store>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref storeName;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storeLocation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Store.NativeMethodInfoPtr__ctor_Public_Void_StoreName_StoreLocation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x0006B3DC File Offset: 0x000695DC
		public unsafe X509Certificate2Collection Certificates
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 587946, RefRangeEnd = 587952, XrefRangeStart = 587944, XrefRangeEnd = 587946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Store.NativeMethodInfoPtr_get_Certificates_Public_get_X509Certificate2Collection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2Collection>(intPtr3) : null;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x0006B434 File Offset: 0x00069634
		public unsafe X509Stores Factory
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587952, XrefRangeEnd = 587954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Store.NativeMethodInfoPtr_get_Factory_Private_get_X509Stores_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Stores>(intPtr3) : null;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x0006B48C File Offset: 0x0006968C
		public unsafe X509Store Store
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Store.NativeMethodInfoPtr_get_Store_Internal_get_X509Store_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr3) : null;
			}
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x0006B4E4 File Offset: 0x000696E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 587954, XrefRangeEnd = 587956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Store.NativeMethodInfoPtr_Close_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x0006B528 File Offset: 0x00069728
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Store.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x0006B56C File Offset: 0x0006976C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 587989, RefRangeEnd = 587994, XrefRangeStart = 587956, XrefRangeEnd = 587989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Open(OpenFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Store.NativeMethodInfoPtr_Open_Public_Void_OpenFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x0006B5C0 File Offset: 0x000697C0
		// Note: this type is marked as 'beforefieldinit'.
		static X509Store()
		{
			Il2CppClassPointerStore<X509Store>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509Store");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509Store>.NativeClassPtr);
			X509Store.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Store>.NativeClassPtr, "_name");
			X509Store.NativeFieldInfoPtr__location = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Store>.NativeClassPtr, "_location");
			X509Store.NativeFieldInfoPtr_list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Store>.NativeClassPtr, "list");
			X509Store.NativeFieldInfoPtr__flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Store>.NativeClassPtr, "_flags");
			X509Store.NativeFieldInfoPtr_store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Store>.NativeClassPtr, "store");
			X509Store.NativeMethodInfoPtr__ctor_Public_Void_StoreName_StoreLocation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Store>.NativeClassPtr, 100666000);
			X509Store.NativeMethodInfoPtr_get_Certificates_Public_get_X509Certificate2Collection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Store>.NativeClassPtr, 100666001);
			X509Store.NativeMethodInfoPtr_get_Factory_Private_get_X509Stores_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Store>.NativeClassPtr, 100666002);
			X509Store.NativeMethodInfoPtr_get_Store_Internal_get_X509Store_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Store>.NativeClassPtr, 100666003);
			X509Store.NativeMethodInfoPtr_Close_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Store>.NativeClassPtr, 100666004);
			X509Store.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Store>.NativeClassPtr, 100666005);
			X509Store.NativeMethodInfoPtr_Open_Public_Void_OpenFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Store>.NativeClassPtr, 100666006);
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x0000257C File Offset: 0x0000077C
		public X509Store(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x060014B8 RID: 5304 RVA: 0x0006B6E0 File Offset: 0x000698E0
		// (set) Token: 0x060014B9 RID: 5305 RVA: 0x0006B709 File Offset: 0x00069909
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Store.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Store.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x0006B730 File Offset: 0x00069930
		// (set) Token: 0x060014BB RID: 5307 RVA: 0x0006B758 File Offset: 0x00069958
		public unsafe StoreLocation _location
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Store.NativeFieldInfoPtr__location);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Store.NativeFieldInfoPtr__location)) = value;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x0006B77C File Offset: 0x0006997C
		// (set) Token: 0x060014BD RID: 5309 RVA: 0x0006B7B0 File Offset: 0x000699B0
		public unsafe X509Certificate2Collection list
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Store.NativeFieldInfoPtr_list);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Certificate2Collection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Store.NativeFieldInfoPtr_list), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x0006B7D8 File Offset: 0x000699D8
		// (set) Token: 0x060014BF RID: 5311 RVA: 0x0006B800 File Offset: 0x00069A00
		public unsafe OpenFlags _flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Store.NativeFieldInfoPtr__flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Store.NativeFieldInfoPtr__flags)) = value;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x0006B824 File Offset: 0x00069A24
		// (set) Token: 0x060014C1 RID: 5313 RVA: 0x0006B858 File Offset: 0x00069A58
		public unsafe X509Store store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Store.NativeFieldInfoPtr_store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Store.NativeFieldInfoPtr_store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040010D7 RID: 4311
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x040010D8 RID: 4312
		private static readonly IntPtr NativeFieldInfoPtr__location;

		// Token: 0x040010D9 RID: 4313
		private static readonly IntPtr NativeFieldInfoPtr_list;

		// Token: 0x040010DA RID: 4314
		private static readonly IntPtr NativeFieldInfoPtr__flags;

		// Token: 0x040010DB RID: 4315
		private static readonly IntPtr NativeFieldInfoPtr_store;

		// Token: 0x040010DC RID: 4316
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StoreName_StoreLocation_0;

		// Token: 0x040010DD RID: 4317
		private static readonly IntPtr NativeMethodInfoPtr_get_Certificates_Public_get_X509Certificate2Collection_0;

		// Token: 0x040010DE RID: 4318
		private static readonly IntPtr NativeMethodInfoPtr_get_Factory_Private_get_X509Stores_0;

		// Token: 0x040010DF RID: 4319
		private static readonly IntPtr NativeMethodInfoPtr_get_Store_Internal_get_X509Store_0;

		// Token: 0x040010E0 RID: 4320
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_0;

		// Token: 0x040010E1 RID: 4321
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040010E2 RID: 4322
		private static readonly IntPtr NativeMethodInfoPtr_Open_Public_Void_OpenFlags_0;
	}
}
