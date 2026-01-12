using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x0200013C RID: 316
	public sealed class OidEnumerator : Object
	{
		// Token: 0x060012A1 RID: 4769 RVA: 0x00060434 File Offset: 0x0005E634
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 570488, RefRangeEnd = 570490, XrefRangeStart = 570488, XrefRangeEnd = 570490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OidEnumerator(OidCollection oids)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OidEnumerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oids);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_OidCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x00060498 File Offset: 0x0005E698
		public unsafe Oid Current
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 584641, RefRangeEnd = 584644, XrefRangeStart = 584637, XrefRangeEnd = 584641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidEnumerator.NativeMethodInfoPtr_get_Current_Public_get_Oid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Oid>(intPtr3) : null;
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x060012A3 RID: 4771 RVA: 0x000604F0 File Offset: 0x0005E6F0
		public unsafe Object System.Collections.IEnumerator.Current
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 584641, RefRangeEnd = 584644, XrefRangeStart = 584641, XrefRangeEnd = 584644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00060548 File Offset: 0x0005E748
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 584645, RefRangeEnd = 584648, XrefRangeStart = 584644, XrefRangeEnd = 584645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00060598 File Offset: 0x0005E798
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505479, RefRangeEnd = 505481, XrefRangeStart = 505479, XrefRangeEnd = 505481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OidEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x000605DC File Offset: 0x0005E7DC
		// Note: this type is marked as 'beforefieldinit'.
		static OidEnumerator()
		{
			Il2CppClassPointerStore<OidEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography", "OidEnumerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OidEnumerator>.NativeClassPtr);
			OidEnumerator.NativeFieldInfoPtr__oids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OidEnumerator>.NativeClassPtr, "_oids");
			OidEnumerator.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OidEnumerator>.NativeClassPtr, "_current");
			OidEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_OidCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidEnumerator>.NativeClassPtr, 100665683);
			OidEnumerator.NativeMethodInfoPtr_get_Current_Public_get_Oid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidEnumerator>.NativeClassPtr, 100665684);
			OidEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidEnumerator>.NativeClassPtr, 100665685);
			OidEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidEnumerator>.NativeClassPtr, 100665686);
			OidEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OidEnumerator>.NativeClassPtr, 100665687);
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0000257C File Offset: 0x0000077C
		public OidEnumerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x00060698 File Offset: 0x0005E898
		// (set) Token: 0x060012A9 RID: 4777 RVA: 0x000606CC File Offset: 0x0005E8CC
		public unsafe OidCollection _oids
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OidEnumerator.NativeFieldInfoPtr__oids);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OidCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OidEnumerator.NativeFieldInfoPtr__oids), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060012AA RID: 4778 RVA: 0x000606F4 File Offset: 0x0005E8F4
		// (set) Token: 0x060012AB RID: 4779 RVA: 0x0006071C File Offset: 0x0005E91C
		public unsafe int _current
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OidEnumerator.NativeFieldInfoPtr__current);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OidEnumerator.NativeFieldInfoPtr__current)) = value;
			}
		}

		// Token: 0x04000EC9 RID: 3785
		private static readonly IntPtr NativeFieldInfoPtr__oids;

		// Token: 0x04000ECA RID: 3786
		private static readonly IntPtr NativeFieldInfoPtr__current;

		// Token: 0x04000ECB RID: 3787
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_OidCollection_0;

		// Token: 0x04000ECC RID: 3788
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_get_Oid_0;

		// Token: 0x04000ECD RID: 3789
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04000ECE RID: 3790
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000ECF RID: 3791
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;
	}
}
