using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x0200019B RID: 411
	public static class NclUtilities : Object
	{
		// Token: 0x060017C5 RID: 6085 RVA: 0x0007AB18 File Offset: 0x00078D18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591827, RefRangeEnd = 591829, XrefRangeStart = 591824, XrefRangeEnd = 591827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsFatal(Exception exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NclUtilities.NativeMethodInfoPtr_IsFatal_Internal_Static_Boolean_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x0007AB70 File Offset: 0x00078D70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 591832, RefRangeEnd = 591833, XrefRangeStart = 591829, XrefRangeEnd = 591832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAddressLocal(IPAddress ipAddress)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ipAddress);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NclUtilities.NativeMethodInfoPtr_IsAddressLocal_Internal_Static_Boolean_IPAddress_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x0007ABC8 File Offset: 0x00078DC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591833, XrefRangeEnd = 591835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPHostEntry GetLocalHost()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NclUtilities.NativeMethodInfoPtr_GetLocalHost_Private_Static_IPHostEntry_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPHostEntry>(intPtr3) : null;
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060017C8 RID: 6088 RVA: 0x0007AC10 File Offset: 0x00078E10
		public unsafe static Il2CppReferenceArray<IPAddress> LocalAddresses
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 591899, RefRangeEnd = 591900, XrefRangeStart = 591835, XrefRangeEnd = 591899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NclUtilities.NativeMethodInfoPtr_get_LocalAddresses_Internal_Static_get_Il2CppReferenceArray_1_IPAddress_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPAddress>>(intPtr3) : null;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060017C9 RID: 6089 RVA: 0x0007AC58 File Offset: 0x00078E58
		public unsafe static Object LocalAddressesLock
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591900, XrefRangeEnd = 591909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NclUtilities.NativeMethodInfoPtr_get_LocalAddressesLock_Private_Static_get_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x0007ACA0 File Offset: 0x00078EA0
		// Note: this type is marked as 'beforefieldinit'.
		static NclUtilities()
		{
			Il2CppClassPointerStore<NclUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "NclUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NclUtilities>.NativeClassPtr);
			NclUtilities.NativeFieldInfoPtr__LocalAddresses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NclUtilities>.NativeClassPtr, "_LocalAddresses");
			NclUtilities.NativeFieldInfoPtr__LocalAddressesLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NclUtilities>.NativeClassPtr, "_LocalAddressesLock");
			NclUtilities.NativeFieldInfoPtr__LocalDomainName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NclUtilities>.NativeClassPtr, "_LocalDomainName");
			NclUtilities.NativeMethodInfoPtr_IsFatal_Internal_Static_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NclUtilities>.NativeClassPtr, 100666368);
			NclUtilities.NativeMethodInfoPtr_IsAddressLocal_Internal_Static_Boolean_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NclUtilities>.NativeClassPtr, 100666369);
			NclUtilities.NativeMethodInfoPtr_GetLocalHost_Private_Static_IPHostEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NclUtilities>.NativeClassPtr, 100666370);
			NclUtilities.NativeMethodInfoPtr_get_LocalAddresses_Internal_Static_get_Il2CppReferenceArray_1_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NclUtilities>.NativeClassPtr, 100666371);
			NclUtilities.NativeMethodInfoPtr_get_LocalAddressesLock_Private_Static_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NclUtilities>.NativeClassPtr, 100666372);
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x0000257C File Offset: 0x0000077C
		public NclUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060017CC RID: 6092 RVA: 0x0007AD70 File Offset: 0x00078F70
		// (set) Token: 0x060017CD RID: 6093 RVA: 0x0007AD9B File Offset: 0x00078F9B
		public unsafe static Il2CppReferenceArray<IPAddress> _LocalAddresses
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NclUtilities.NativeFieldInfoPtr__LocalAddresses, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPAddress>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NclUtilities.NativeFieldInfoPtr__LocalAddresses, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060017CE RID: 6094 RVA: 0x0007ADB0 File Offset: 0x00078FB0
		// (set) Token: 0x060017CF RID: 6095 RVA: 0x0007ADDB File Offset: 0x00078FDB
		public unsafe static Object _LocalAddressesLock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NclUtilities.NativeFieldInfoPtr__LocalAddressesLock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NclUtilities.NativeFieldInfoPtr__LocalAddressesLock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060017D0 RID: 6096 RVA: 0x0007ADF0 File Offset: 0x00078FF0
		// (set) Token: 0x060017D1 RID: 6097 RVA: 0x0007AE10 File Offset: 0x00079010
		public unsafe static string _LocalDomainName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NclUtilities.NativeFieldInfoPtr__LocalDomainName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NclUtilities.NativeFieldInfoPtr__LocalDomainName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040013BF RID: 5055
		private static readonly IntPtr NativeFieldInfoPtr__LocalAddresses;

		// Token: 0x040013C0 RID: 5056
		private static readonly IntPtr NativeFieldInfoPtr__LocalAddressesLock;

		// Token: 0x040013C1 RID: 5057
		private static readonly IntPtr NativeFieldInfoPtr__LocalDomainName;

		// Token: 0x040013C2 RID: 5058
		private static readonly IntPtr NativeMethodInfoPtr_IsFatal_Internal_Static_Boolean_Exception_0;

		// Token: 0x040013C3 RID: 5059
		private static readonly IntPtr NativeMethodInfoPtr_IsAddressLocal_Internal_Static_Boolean_IPAddress_0;

		// Token: 0x040013C4 RID: 5060
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalHost_Private_Static_IPHostEntry_0;

		// Token: 0x040013C5 RID: 5061
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalAddresses_Internal_Static_get_Il2CppReferenceArray_1_IPAddress_0;

		// Token: 0x040013C6 RID: 5062
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalAddressesLock_Private_Static_get_Object_0;
	}
}
