using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Net.Sockets;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppSystem.Net
{
	// Token: 0x02000208 RID: 520
	public class ServicePoint : Object
	{
		// Token: 0x06001E45 RID: 7749 RVA: 0x0009978C File Offset: 0x0009798C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598507, XrefRangeEnd = 598521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ServicePoint(ServicePointManager.SPKey key, Uri uri, int connectionLimit, int maxIdleTime)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uri);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref connectionLimit;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxIdleTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr__ctor_Internal_Void_SPKey_Uri_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x0009982C File Offset: 0x00097A2C
		public unsafe ServicePointManager.SPKey Key
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_get_Key_Internal_get_SPKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServicePointManager.SPKey>(intPtr3) : null;
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06001E47 RID: 7751 RVA: 0x00099884 File Offset: 0x00097A84
		// (set) Token: 0x06001E48 RID: 7752 RVA: 0x000998DC File Offset: 0x00097ADC
		public unsafe ServicePointScheduler Scheduler
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_get_Scheduler_Private_get_ServicePointScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServicePointScheduler>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_set_Scheduler_Private_set_Void_ServicePointScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06001E49 RID: 7753 RVA: 0x00099938 File Offset: 0x00097B38
		public unsafe Uri Address
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_get_Address_Public_get_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x00099990 File Offset: 0x00097B90
		// (set) Token: 0x06001E4B RID: 7755 RVA: 0x000999E0 File Offset: 0x00097BE0
		public unsafe int ConnectionLimit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_get_ConnectionLimit_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 598522, RefRangeEnd = 598523, XrefRangeStart = 598521, XrefRangeEnd = 598522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_set_ConnectionLimit_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x00099A34 File Offset: 0x00097C34
		public unsafe virtual Version ProtocolVersion
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ServicePoint.NativeMethodInfoPtr_get_ProtocolVersion_Public_Virtual_New_get_Version_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Version>(intPtr3) : null;
			}
		}

		// Token: 0x17000977 RID: 2423
		// (set) Token: 0x06001E4D RID: 7757 RVA: 0x00099A98 File Offset: 0x00097C98
		public unsafe bool Expect100Continue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 228009, RefRangeEnd = 228010, XrefRangeStart = 228009, XrefRangeEnd = 228010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_set_Expect100Continue_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06001E4E RID: 7758 RVA: 0x00099AEC File Offset: 0x00097CEC
		// (set) Token: 0x06001E4F RID: 7759 RVA: 0x00099B3C File Offset: 0x00097D3C
		public unsafe bool UseNagleAlgorithm
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_get_UseNagleAlgorithm_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_set_UseNagleAlgorithm_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06001E50 RID: 7760 RVA: 0x00099B90 File Offset: 0x00097D90
		// (set) Token: 0x06001E51 RID: 7761 RVA: 0x00099BE0 File Offset: 0x00097DE0
		public unsafe bool SendContinue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 598524, RefRangeEnd = 598525, XrefRangeStart = 598523, XrefRangeEnd = 598524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_get_SendContinue_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 228009, RefRangeEnd = 228010, XrefRangeStart = 228009, XrefRangeEnd = 228010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_set_SendContinue_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x00099C34 File Offset: 0x00097E34
		[CallerCount(0)]
		public unsafe void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepAliveTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepAliveInterval;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_SetTcpKeepAlive_Public_Void_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x00099CB0 File Offset: 0x00097EB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598525, XrefRangeEnd = 598532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void KeepAliveSetup(Socket socket)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(socket);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_KeepAliveSetup_Internal_Void_Socket_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x00099D0C File Offset: 0x00097F0C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 598536, RefRangeEnd = 598539, XrefRangeStart = 598532, XrefRangeEnd = 598536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PutBytes(Il2CppStructArray<byte> bytes, uint v, int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_PutBytes_Private_Static_Void_Il2CppStructArray_1_Byte_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06001E55 RID: 7765 RVA: 0x00099D7C File Offset: 0x00097F7C
		// (set) Token: 0x06001E56 RID: 7766 RVA: 0x00099DCC File Offset: 0x00097FCC
		public unsafe bool UsesProxy
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_get_UsesProxy_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_set_UsesProxy_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06001E57 RID: 7767 RVA: 0x00099E20 File Offset: 0x00098020
		// (set) Token: 0x06001E58 RID: 7768 RVA: 0x00099E70 File Offset: 0x00098070
		public unsafe bool UseConnect
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_get_UseConnect_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_set_UseConnect_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06001E59 RID: 7769 RVA: 0x00099EC4 File Offset: 0x000980C4
		public unsafe bool HasTimedOut
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598539, XrefRangeEnd = 598548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_get_HasTimedOut_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x00099F14 File Offset: 0x00098114
		public unsafe IPHostEntry HostEntry
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 598601, RefRangeEnd = 598602, XrefRangeStart = 598548, XrefRangeEnd = 598601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_get_HostEntry_Internal_get_IPHostEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPHostEntry>(intPtr3) : null;
			}
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x00099F6C File Offset: 0x0009816C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVersion(Version version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(version);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_SetVersion_Internal_Void_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x00099FC8 File Offset: 0x000981C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598607, RefRangeEnd = 598608, XrefRangeStart = 598602, XrefRangeEnd = 598607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendRequest(WebOperation operation, string groupName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(groupName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_SendRequest_Internal_Void_WebOperation_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x0009A03C File Offset: 0x0009823C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598629, RefRangeEnd = 598630, XrefRangeStart = 598608, XrefRangeEnd = 598629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CloseConnectionGroup(string connectionGroupName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(connectionGroupName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_CloseConnectionGroup_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x0009A0A4 File Offset: 0x000982A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598630, XrefRangeEnd = 598631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeServicePoint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_FreeServicePoint_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x0009A0E8 File Offset: 0x000982E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598633, RefRangeEnd = 598634, XrefRangeStart = 598631, XrefRangeEnd = 598633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateServerCertificate(X509Certificate certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_UpdateServerCertificate_Internal_Void_X509Certificate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x0009A144 File Offset: 0x00098344
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598636, RefRangeEnd = 598637, XrefRangeStart = 598634, XrefRangeEnd = 598636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateClientCertificate(X509Certificate certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_UpdateClientCertificate_Internal_Void_X509Certificate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x0009A1A0 File Offset: 0x000983A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598637, XrefRangeEnd = 598640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CallEndPointDelegate(Socket sock, IPEndPoint remote)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sock);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remote);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServicePoint.NativeMethodInfoPtr_CallEndPointDelegate_Internal_Boolean_Socket_IPEndPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x0009A220 File Offset: 0x00098420
		// Note: this type is marked as 'beforefieldinit'.
		static ServicePoint()
		{
			Il2CppClassPointerStore<ServicePoint>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ServicePoint");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr);
			ServicePoint.NativeFieldInfoPtr_uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "uri");
			ServicePoint.NativeFieldInfoPtr_lastDnsResolve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "lastDnsResolve");
			ServicePoint.NativeFieldInfoPtr_protocolVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "protocolVersion");
			ServicePoint.NativeFieldInfoPtr_host = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "host");
			ServicePoint.NativeFieldInfoPtr_usesProxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "usesProxy");
			ServicePoint.NativeFieldInfoPtr_sendContinue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "sendContinue");
			ServicePoint.NativeFieldInfoPtr_useConnect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "useConnect");
			ServicePoint.NativeFieldInfoPtr_hostE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "hostE");
			ServicePoint.NativeFieldInfoPtr_useNagle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "useNagle");
			ServicePoint.NativeFieldInfoPtr_endPointCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "endPointCallback");
			ServicePoint.NativeFieldInfoPtr_tcp_keepalive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "tcp_keepalive");
			ServicePoint.NativeFieldInfoPtr_tcp_keepalive_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "tcp_keepalive_time");
			ServicePoint.NativeFieldInfoPtr_tcp_keepalive_interval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "tcp_keepalive_interval");
			ServicePoint.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "disposed");
			ServicePoint.NativeFieldInfoPtr_connectionLeaseTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "connectionLeaseTimeout");
			ServicePoint.NativeFieldInfoPtr_receiveBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "receiveBufferSize");
			ServicePoint.NativeFieldInfoPtr_field_Private_SPKey_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "<Key>k__BackingField");
			ServicePoint.NativeFieldInfoPtr_field_Private_ServicePointScheduler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "<Scheduler>k__BackingField");
			ServicePoint.NativeFieldInfoPtr_connectionLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "connectionLimit");
			ServicePoint.NativeFieldInfoPtr_maxIdleTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "maxIdleTime");
			ServicePoint.NativeFieldInfoPtr_m_ServerCertificateOrBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "m_ServerCertificateOrBytes");
			ServicePoint.NativeFieldInfoPtr_m_ClientCertificateOrBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, "m_ClientCertificateOrBytes");
			ServicePoint.NativeMethodInfoPtr__ctor_Internal_Void_SPKey_Uri_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667061);
			ServicePoint.NativeMethodInfoPtr_get_Key_Internal_get_SPKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667062);
			ServicePoint.NativeMethodInfoPtr_get_Scheduler_Private_get_ServicePointScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667063);
			ServicePoint.NativeMethodInfoPtr_set_Scheduler_Private_set_Void_ServicePointScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667064);
			ServicePoint.NativeMethodInfoPtr_get_Address_Public_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667065);
			ServicePoint.NativeMethodInfoPtr_get_ConnectionLimit_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667066);
			ServicePoint.NativeMethodInfoPtr_set_ConnectionLimit_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667067);
			ServicePoint.NativeMethodInfoPtr_get_ProtocolVersion_Public_Virtual_New_get_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667068);
			ServicePoint.NativeMethodInfoPtr_set_Expect100Continue_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667069);
			ServicePoint.NativeMethodInfoPtr_get_UseNagleAlgorithm_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667070);
			ServicePoint.NativeMethodInfoPtr_set_UseNagleAlgorithm_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667071);
			ServicePoint.NativeMethodInfoPtr_get_SendContinue_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667072);
			ServicePoint.NativeMethodInfoPtr_set_SendContinue_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667073);
			ServicePoint.NativeMethodInfoPtr_SetTcpKeepAlive_Public_Void_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667074);
			ServicePoint.NativeMethodInfoPtr_KeepAliveSetup_Internal_Void_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667075);
			ServicePoint.NativeMethodInfoPtr_PutBytes_Private_Static_Void_Il2CppStructArray_1_Byte_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667076);
			ServicePoint.NativeMethodInfoPtr_get_UsesProxy_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667077);
			ServicePoint.NativeMethodInfoPtr_set_UsesProxy_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667078);
			ServicePoint.NativeMethodInfoPtr_get_UseConnect_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667079);
			ServicePoint.NativeMethodInfoPtr_set_UseConnect_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667080);
			ServicePoint.NativeMethodInfoPtr_get_HasTimedOut_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667081);
			ServicePoint.NativeMethodInfoPtr_get_HostEntry_Internal_get_IPHostEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667082);
			ServicePoint.NativeMethodInfoPtr_SetVersion_Internal_Void_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667083);
			ServicePoint.NativeMethodInfoPtr_SendRequest_Internal_Void_WebOperation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667084);
			ServicePoint.NativeMethodInfoPtr_CloseConnectionGroup_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667085);
			ServicePoint.NativeMethodInfoPtr_FreeServicePoint_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667086);
			ServicePoint.NativeMethodInfoPtr_UpdateServerCertificate_Internal_Void_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667087);
			ServicePoint.NativeMethodInfoPtr_UpdateClientCertificate_Internal_Void_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667088);
			ServicePoint.NativeMethodInfoPtr_CallEndPointDelegate_Internal_Boolean_Socket_IPEndPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServicePoint>.NativeClassPtr, 100667089);
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x0000257C File Offset: 0x0000077C
		public ServicePoint(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06001E64 RID: 7780 RVA: 0x0009A64C File Offset: 0x0009884C
		// (set) Token: 0x06001E65 RID: 7781 RVA: 0x0009A680 File Offset: 0x00098880
		public unsafe Uri uri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_uri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_uri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06001E66 RID: 7782 RVA: 0x0009A6A8 File Offset: 0x000988A8
		// (set) Token: 0x06001E67 RID: 7783 RVA: 0x0009A6D0 File Offset: 0x000988D0
		public unsafe DateTime lastDnsResolve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_lastDnsResolve);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_lastDnsResolve)) = value;
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06001E68 RID: 7784 RVA: 0x0009A6F4 File Offset: 0x000988F4
		// (set) Token: 0x06001E69 RID: 7785 RVA: 0x0009A728 File Offset: 0x00098928
		public unsafe Version protocolVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_protocolVersion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_protocolVersion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x0009A750 File Offset: 0x00098950
		// (set) Token: 0x06001E6B RID: 7787 RVA: 0x0009A784 File Offset: 0x00098984
		public unsafe IPHostEntry host
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_host);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPHostEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_host), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06001E6C RID: 7788 RVA: 0x0009A7AC File Offset: 0x000989AC
		// (set) Token: 0x06001E6D RID: 7789 RVA: 0x0009A7D4 File Offset: 0x000989D4
		public unsafe bool usesProxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_usesProxy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_usesProxy)) = value;
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06001E6E RID: 7790 RVA: 0x0009A7F8 File Offset: 0x000989F8
		// (set) Token: 0x06001E6F RID: 7791 RVA: 0x0009A820 File Offset: 0x00098A20
		public unsafe bool sendContinue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_sendContinue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_sendContinue)) = value;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06001E70 RID: 7792 RVA: 0x0009A844 File Offset: 0x00098A44
		// (set) Token: 0x06001E71 RID: 7793 RVA: 0x0009A86C File Offset: 0x00098A6C
		public unsafe bool useConnect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_useConnect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_useConnect)) = value;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06001E72 RID: 7794 RVA: 0x0009A890 File Offset: 0x00098A90
		// (set) Token: 0x06001E73 RID: 7795 RVA: 0x0009A8C4 File Offset: 0x00098AC4
		public unsafe Object hostE
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_hostE);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_hostE), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x0009A8EC File Offset: 0x00098AEC
		// (set) Token: 0x06001E75 RID: 7797 RVA: 0x0009A914 File Offset: 0x00098B14
		public unsafe bool useNagle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_useNagle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_useNagle)) = value;
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06001E76 RID: 7798 RVA: 0x0009A938 File Offset: 0x00098B38
		// (set) Token: 0x06001E77 RID: 7799 RVA: 0x0009A96C File Offset: 0x00098B6C
		public unsafe BindIPEndPoint endPointCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_endPointCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BindIPEndPoint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_endPointCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x0009A994 File Offset: 0x00098B94
		// (set) Token: 0x06001E79 RID: 7801 RVA: 0x0009A9BC File Offset: 0x00098BBC
		public unsafe bool tcp_keepalive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_tcp_keepalive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_tcp_keepalive)) = value;
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x0009A9E0 File Offset: 0x00098BE0
		// (set) Token: 0x06001E7B RID: 7803 RVA: 0x0009AA08 File Offset: 0x00098C08
		public unsafe int tcp_keepalive_time
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_tcp_keepalive_time);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_tcp_keepalive_time)) = value;
			}
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x0009AA2C File Offset: 0x00098C2C
		// (set) Token: 0x06001E7D RID: 7805 RVA: 0x0009AA54 File Offset: 0x00098C54
		public unsafe int tcp_keepalive_interval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_tcp_keepalive_interval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_tcp_keepalive_interval)) = value;
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x0009AA78 File Offset: 0x00098C78
		// (set) Token: 0x06001E7F RID: 7807 RVA: 0x0009AAA0 File Offset: 0x00098CA0
		public unsafe bool disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06001E80 RID: 7808 RVA: 0x0009AAC4 File Offset: 0x00098CC4
		// (set) Token: 0x06001E81 RID: 7809 RVA: 0x0009AAEC File Offset: 0x00098CEC
		public unsafe int connectionLeaseTimeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_connectionLeaseTimeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_connectionLeaseTimeout)) = value;
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06001E82 RID: 7810 RVA: 0x0009AB10 File Offset: 0x00098D10
		// (set) Token: 0x06001E83 RID: 7811 RVA: 0x0009AB38 File Offset: 0x00098D38
		public unsafe int receiveBufferSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_receiveBufferSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_receiveBufferSize)) = value;
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06001E84 RID: 7812 RVA: 0x0009AB5C File Offset: 0x00098D5C
		// (set) Token: 0x06001E85 RID: 7813 RVA: 0x0009AB90 File Offset: 0x00098D90
		public unsafe ServicePointManager.SPKey field_Private_SPKey_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_field_Private_SPKey_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServicePointManager.SPKey>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_field_Private_SPKey_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06001E86 RID: 7814 RVA: 0x0009ABB8 File Offset: 0x00098DB8
		// (set) Token: 0x06001E87 RID: 7815 RVA: 0x0009ABEC File Offset: 0x00098DEC
		public unsafe ServicePointScheduler field_Private_ServicePointScheduler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_field_Private_ServicePointScheduler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServicePointScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_field_Private_ServicePointScheduler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06001E88 RID: 7816 RVA: 0x0009AC14 File Offset: 0x00098E14
		// (set) Token: 0x06001E89 RID: 7817 RVA: 0x0009AC3C File Offset: 0x00098E3C
		public unsafe int connectionLimit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_connectionLimit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_connectionLimit)) = value;
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06001E8A RID: 7818 RVA: 0x0009AC60 File Offset: 0x00098E60
		// (set) Token: 0x06001E8B RID: 7819 RVA: 0x0009AC88 File Offset: 0x00098E88
		public unsafe int maxIdleTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_maxIdleTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_maxIdleTime)) = value;
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06001E8C RID: 7820 RVA: 0x0009ACAC File Offset: 0x00098EAC
		// (set) Token: 0x06001E8D RID: 7821 RVA: 0x0009ACE0 File Offset: 0x00098EE0
		public unsafe Object m_ServerCertificateOrBytes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_m_ServerCertificateOrBytes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_m_ServerCertificateOrBytes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06001E8E RID: 7822 RVA: 0x0009AD08 File Offset: 0x00098F08
		// (set) Token: 0x06001E8F RID: 7823 RVA: 0x0009AD3C File Offset: 0x00098F3C
		public unsafe Object m_ClientCertificateOrBytes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_m_ClientCertificateOrBytes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServicePoint.NativeFieldInfoPtr_m_ClientCertificateOrBytes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001857 RID: 6231
		private static readonly IntPtr NativeFieldInfoPtr_uri;

		// Token: 0x04001858 RID: 6232
		private static readonly IntPtr NativeFieldInfoPtr_lastDnsResolve;

		// Token: 0x04001859 RID: 6233
		private static readonly IntPtr NativeFieldInfoPtr_protocolVersion;

		// Token: 0x0400185A RID: 6234
		private static readonly IntPtr NativeFieldInfoPtr_host;

		// Token: 0x0400185B RID: 6235
		private static readonly IntPtr NativeFieldInfoPtr_usesProxy;

		// Token: 0x0400185C RID: 6236
		private static readonly IntPtr NativeFieldInfoPtr_sendContinue;

		// Token: 0x0400185D RID: 6237
		private static readonly IntPtr NativeFieldInfoPtr_useConnect;

		// Token: 0x0400185E RID: 6238
		private static readonly IntPtr NativeFieldInfoPtr_hostE;

		// Token: 0x0400185F RID: 6239
		private static readonly IntPtr NativeFieldInfoPtr_useNagle;

		// Token: 0x04001860 RID: 6240
		private static readonly IntPtr NativeFieldInfoPtr_endPointCallback;

		// Token: 0x04001861 RID: 6241
		private static readonly IntPtr NativeFieldInfoPtr_tcp_keepalive;

		// Token: 0x04001862 RID: 6242
		private static readonly IntPtr NativeFieldInfoPtr_tcp_keepalive_time;

		// Token: 0x04001863 RID: 6243
		private static readonly IntPtr NativeFieldInfoPtr_tcp_keepalive_interval;

		// Token: 0x04001864 RID: 6244
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x04001865 RID: 6245
		private static readonly IntPtr NativeFieldInfoPtr_connectionLeaseTimeout;

		// Token: 0x04001866 RID: 6246
		private static readonly IntPtr NativeFieldInfoPtr_receiveBufferSize;

		// Token: 0x04001867 RID: 6247
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SPKey_0;

		// Token: 0x04001868 RID: 6248
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ServicePointScheduler_0;

		// Token: 0x04001869 RID: 6249
		private static readonly IntPtr NativeFieldInfoPtr_connectionLimit;

		// Token: 0x0400186A RID: 6250
		private static readonly IntPtr NativeFieldInfoPtr_maxIdleTime;

		// Token: 0x0400186B RID: 6251
		private static readonly IntPtr NativeFieldInfoPtr_m_ServerCertificateOrBytes;

		// Token: 0x0400186C RID: 6252
		private static readonly IntPtr NativeFieldInfoPtr_m_ClientCertificateOrBytes;

		// Token: 0x0400186D RID: 6253
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SPKey_Uri_Int32_Int32_0;

		// Token: 0x0400186E RID: 6254
		private static readonly IntPtr NativeMethodInfoPtr_get_Key_Internal_get_SPKey_0;

		// Token: 0x0400186F RID: 6255
		private static readonly IntPtr NativeMethodInfoPtr_get_Scheduler_Private_get_ServicePointScheduler_0;

		// Token: 0x04001870 RID: 6256
		private static readonly IntPtr NativeMethodInfoPtr_set_Scheduler_Private_set_Void_ServicePointScheduler_0;

		// Token: 0x04001871 RID: 6257
		private static readonly IntPtr NativeMethodInfoPtr_get_Address_Public_get_Uri_0;

		// Token: 0x04001872 RID: 6258
		private static readonly IntPtr NativeMethodInfoPtr_get_ConnectionLimit_Public_get_Int32_0;

		// Token: 0x04001873 RID: 6259
		private static readonly IntPtr NativeMethodInfoPtr_set_ConnectionLimit_Public_set_Void_Int32_0;

		// Token: 0x04001874 RID: 6260
		private static readonly IntPtr NativeMethodInfoPtr_get_ProtocolVersion_Public_Virtual_New_get_Version_0;

		// Token: 0x04001875 RID: 6261
		private static readonly IntPtr NativeMethodInfoPtr_set_Expect100Continue_Public_set_Void_Boolean_0;

		// Token: 0x04001876 RID: 6262
		private static readonly IntPtr NativeMethodInfoPtr_get_UseNagleAlgorithm_Public_get_Boolean_0;

		// Token: 0x04001877 RID: 6263
		private static readonly IntPtr NativeMethodInfoPtr_set_UseNagleAlgorithm_Public_set_Void_Boolean_0;

		// Token: 0x04001878 RID: 6264
		private static readonly IntPtr NativeMethodInfoPtr_get_SendContinue_Internal_get_Boolean_0;

		// Token: 0x04001879 RID: 6265
		private static readonly IntPtr NativeMethodInfoPtr_set_SendContinue_Internal_set_Void_Boolean_0;

		// Token: 0x0400187A RID: 6266
		private static readonly IntPtr NativeMethodInfoPtr_SetTcpKeepAlive_Public_Void_Boolean_Int32_Int32_0;

		// Token: 0x0400187B RID: 6267
		private static readonly IntPtr NativeMethodInfoPtr_KeepAliveSetup_Internal_Void_Socket_0;

		// Token: 0x0400187C RID: 6268
		private static readonly IntPtr NativeMethodInfoPtr_PutBytes_Private_Static_Void_Il2CppStructArray_1_Byte_UInt32_Int32_0;

		// Token: 0x0400187D RID: 6269
		private static readonly IntPtr NativeMethodInfoPtr_get_UsesProxy_Internal_get_Boolean_0;

		// Token: 0x0400187E RID: 6270
		private static readonly IntPtr NativeMethodInfoPtr_set_UsesProxy_Internal_set_Void_Boolean_0;

		// Token: 0x0400187F RID: 6271
		private static readonly IntPtr NativeMethodInfoPtr_get_UseConnect_Internal_get_Boolean_0;

		// Token: 0x04001880 RID: 6272
		private static readonly IntPtr NativeMethodInfoPtr_set_UseConnect_Internal_set_Void_Boolean_0;

		// Token: 0x04001881 RID: 6273
		private static readonly IntPtr NativeMethodInfoPtr_get_HasTimedOut_Private_get_Boolean_0;

		// Token: 0x04001882 RID: 6274
		private static readonly IntPtr NativeMethodInfoPtr_get_HostEntry_Internal_get_IPHostEntry_0;

		// Token: 0x04001883 RID: 6275
		private static readonly IntPtr NativeMethodInfoPtr_SetVersion_Internal_Void_Version_0;

		// Token: 0x04001884 RID: 6276
		private static readonly IntPtr NativeMethodInfoPtr_SendRequest_Internal_Void_WebOperation_String_0;

		// Token: 0x04001885 RID: 6277
		private static readonly IntPtr NativeMethodInfoPtr_CloseConnectionGroup_Public_Boolean_String_0;

		// Token: 0x04001886 RID: 6278
		private static readonly IntPtr NativeMethodInfoPtr_FreeServicePoint_Internal_Void_0;

		// Token: 0x04001887 RID: 6279
		private static readonly IntPtr NativeMethodInfoPtr_UpdateServerCertificate_Internal_Void_X509Certificate_0;

		// Token: 0x04001888 RID: 6280
		private static readonly IntPtr NativeMethodInfoPtr_UpdateClientCertificate_Internal_Void_X509Certificate_0;

		// Token: 0x04001889 RID: 6281
		private static readonly IntPtr NativeMethodInfoPtr_CallEndPointDelegate_Internal_Boolean_Socket_IPEndPoint_0;
	}
}
