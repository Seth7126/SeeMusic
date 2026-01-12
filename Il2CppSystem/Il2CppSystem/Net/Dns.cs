using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net
{
	// Token: 0x020001EE RID: 494
	public static class Dns : Object
	{
		// Token: 0x06001C18 RID: 7192 RVA: 0x0008F6D0 File Offset: 0x0008D8D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596586, XrefRangeEnd = 596604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IAsyncResult BeginGetHostAddresses(string hostNameOrAddress, AsyncCallback requestCallback, Object state)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hostNameOrAddress);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(requestCallback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_BeginGetHostAddresses_Public_Static_IAsyncResult_String_AsyncCallback_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x0008F760 File Offset: 0x0008D960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596604, XrefRangeEnd = 596619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<IPAddress> EndGetHostAddresses(IAsyncResult asyncResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_EndGetHostAddresses_Public_Static_Il2CppReferenceArray_1_IPAddress_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPAddress>>(intPtr3) : null;
			}
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x0008F7C0 File Offset: 0x0008D9C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596619, XrefRangeEnd = 596620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetHostByName_icall(string host, out string h_name, out Il2CppStringArray h_aliases, out Il2CppStringArray h_addr_list, int hint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(host);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hint;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_GetHostByName_icall_Private_Static_Boolean_String_byref_String_byref_Il2CppStringArray_byref_Il2CppStringArray_Int32_0, 0, (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			h_name = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr6 = intPtr2;
			h_aliases = ((intPtr6 == 0) ? null : new Il2CppStringArray(intPtr6));
			IntPtr intPtr7 = intPtr3;
			h_addr_list = ((intPtr7 == 0) ? null : new Il2CppStringArray(intPtr7));
			return *IL2CPP.il2cpp_object_unbox(intPtr4);
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x0008F8B0 File Offset: 0x0008DAB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596620, XrefRangeEnd = 596621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetHostByAddr_icall(string addr, out string h_name, out Il2CppStringArray h_aliases, out Il2CppStringArray h_addr_list, int hint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(addr);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hint;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_GetHostByAddr_icall_Private_Static_Boolean_String_byref_String_byref_Il2CppStringArray_byref_Il2CppStringArray_Int32_0, 0, (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			h_name = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr6 = intPtr2;
			h_aliases = ((intPtr6 == 0) ? null : new Il2CppStringArray(intPtr6));
			IntPtr intPtr7 = intPtr3;
			h_addr_list = ((intPtr7 == 0) ? null : new Il2CppStringArray(intPtr7));
			return *IL2CPP.il2cpp_object_unbox(intPtr4);
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x0008F9A0 File Offset: 0x0008DBA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596621, XrefRangeEnd = 596622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetHostName_icall(out string h_name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_GetHostName_icall_Private_Static_Boolean_byref_String_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				h_name = IL2CPP.Il2CppStringToManaged(intPtr);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x0008FA08 File Offset: 0x0008DC08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596622, XrefRangeEnd = 596630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Error_11001(string hostName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hostName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_Error_11001_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x0008FA54 File Offset: 0x0008DC54
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 596665, RefRangeEnd = 596669, XrefRangeStart = 596630, XrefRangeEnd = 596665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPHostEntry hostent_to_IPHostEntry(string originalHostName, string h_name, Il2CppStringArray h_aliases, Il2CppStringArray h_addrlist)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(originalHostName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(h_name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(h_aliases);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(h_addrlist);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_hostent_to_IPHostEntry_Private_Static_IPHostEntry_String_String_Il2CppStringArray_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPHostEntry>(intPtr3) : null;
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x0008FAFC File Offset: 0x0008DCFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596669, XrefRangeEnd = 596685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPHostEntry GetHostByAddressFromString(string address, bool parse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_GetHostByAddressFromString_Private_Static_IPHostEntry_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPHostEntry>(intPtr3) : null;
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x0008FB70 File Offset: 0x0008DD70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 596707, RefRangeEnd = 596708, XrefRangeStart = 596685, XrefRangeEnd = 596707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPHostEntry GetHostEntry(string hostNameOrAddress)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hostNameOrAddress);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_GetHostEntry_Public_Static_IPHostEntry_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPHostEntry>(intPtr3) : null;
			}
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x0008FBD0 File Offset: 0x0008DDD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596708, XrefRangeEnd = 596720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPHostEntry GetHostEntry(IPAddress address)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_GetHostEntry_Public_Static_IPHostEntry_IPAddress_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPHostEntry>(intPtr3) : null;
			}
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x0008FC30 File Offset: 0x0008DE30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 596735, RefRangeEnd = 596737, XrefRangeStart = 596720, XrefRangeEnd = 596735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<IPAddress> GetHostAddresses(string hostNameOrAddress)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hostNameOrAddress);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_GetHostAddresses_Public_Static_Il2CppReferenceArray_1_IPAddress_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPAddress>>(intPtr3) : null;
			}
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x0008FC90 File Offset: 0x0008DE90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 596743, RefRangeEnd = 596745, XrefRangeStart = 596737, XrefRangeEnd = 596743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPHostEntry GetHostByName(string hostName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hostName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_GetHostByName_Public_Static_IPHostEntry_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPHostEntry>(intPtr3) : null;
			}
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x0008FCF0 File Offset: 0x0008DEF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 596746, RefRangeEnd = 596748, XrefRangeStart = 596745, XrefRangeEnd = 596746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetHostName()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_GetHostName_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x0008FD2C File Offset: 0x0008DF2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 596766, RefRangeEnd = 596767, XrefRangeStart = 596748, XrefRangeEnd = 596766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Il2CppReferenceArray<IPAddress>> GetHostAddressesAsync(string hostNameOrAddress)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hostNameOrAddress);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.NativeMethodInfoPtr_GetHostAddressesAsync_Public_Static_Task_1_Il2CppReferenceArray_1_IPAddress_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<IPAddress>>>(intPtr3) : null;
			}
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x0008FD8C File Offset: 0x0008DF8C
		// Note: this type is marked as 'beforefieldinit'.
		static Dns()
		{
			Il2CppClassPointerStore<Dns>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "Dns");
			Dns.NativeMethodInfoPtr_BeginGetHostAddresses_Public_Static_IAsyncResult_String_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666871);
			Dns.NativeMethodInfoPtr_EndGetHostAddresses_Public_Static_Il2CppReferenceArray_1_IPAddress_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666872);
			Dns.NativeMethodInfoPtr_GetHostByName_icall_Private_Static_Boolean_String_byref_String_byref_Il2CppStringArray_byref_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666873);
			Dns.NativeMethodInfoPtr_GetHostByAddr_icall_Private_Static_Boolean_String_byref_String_byref_Il2CppStringArray_byref_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666874);
			Dns.NativeMethodInfoPtr_GetHostName_icall_Private_Static_Boolean_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666875);
			Dns.NativeMethodInfoPtr_Error_11001_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666876);
			Dns.NativeMethodInfoPtr_hostent_to_IPHostEntry_Private_Static_IPHostEntry_String_String_Il2CppStringArray_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666877);
			Dns.NativeMethodInfoPtr_GetHostByAddressFromString_Private_Static_IPHostEntry_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666878);
			Dns.NativeMethodInfoPtr_GetHostEntry_Public_Static_IPHostEntry_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666879);
			Dns.NativeMethodInfoPtr_GetHostEntry_Public_Static_IPHostEntry_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666880);
			Dns.NativeMethodInfoPtr_GetHostAddresses_Public_Static_Il2CppReferenceArray_1_IPAddress_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666881);
			Dns.NativeMethodInfoPtr_GetHostByName_Public_Static_IPHostEntry_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666882);
			Dns.NativeMethodInfoPtr_GetHostName_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666883);
			Dns.NativeMethodInfoPtr_GetHostAddressesAsync_Public_Static_Task_1_Il2CppReferenceArray_1_IPAddress_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns>.NativeClassPtr, 100666884);
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x0000257C File Offset: 0x0000077C
		public Dns(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040016F0 RID: 5872
		private static readonly IntPtr NativeMethodInfoPtr_BeginGetHostAddresses_Public_Static_IAsyncResult_String_AsyncCallback_Object_0;

		// Token: 0x040016F1 RID: 5873
		private static readonly IntPtr NativeMethodInfoPtr_EndGetHostAddresses_Public_Static_Il2CppReferenceArray_1_IPAddress_IAsyncResult_0;

		// Token: 0x040016F2 RID: 5874
		private static readonly IntPtr NativeMethodInfoPtr_GetHostByName_icall_Private_Static_Boolean_String_byref_String_byref_Il2CppStringArray_byref_Il2CppStringArray_Int32_0;

		// Token: 0x040016F3 RID: 5875
		private static readonly IntPtr NativeMethodInfoPtr_GetHostByAddr_icall_Private_Static_Boolean_String_byref_String_byref_Il2CppStringArray_byref_Il2CppStringArray_Int32_0;

		// Token: 0x040016F4 RID: 5876
		private static readonly IntPtr NativeMethodInfoPtr_GetHostName_icall_Private_Static_Boolean_byref_String_0;

		// Token: 0x040016F5 RID: 5877
		private static readonly IntPtr NativeMethodInfoPtr_Error_11001_Private_Static_Void_String_0;

		// Token: 0x040016F6 RID: 5878
		private static readonly IntPtr NativeMethodInfoPtr_hostent_to_IPHostEntry_Private_Static_IPHostEntry_String_String_Il2CppStringArray_Il2CppStringArray_0;

		// Token: 0x040016F7 RID: 5879
		private static readonly IntPtr NativeMethodInfoPtr_GetHostByAddressFromString_Private_Static_IPHostEntry_String_Boolean_0;

		// Token: 0x040016F8 RID: 5880
		private static readonly IntPtr NativeMethodInfoPtr_GetHostEntry_Public_Static_IPHostEntry_String_0;

		// Token: 0x040016F9 RID: 5881
		private static readonly IntPtr NativeMethodInfoPtr_GetHostEntry_Public_Static_IPHostEntry_IPAddress_0;

		// Token: 0x040016FA RID: 5882
		private static readonly IntPtr NativeMethodInfoPtr_GetHostAddresses_Public_Static_Il2CppReferenceArray_1_IPAddress_String_0;

		// Token: 0x040016FB RID: 5883
		private static readonly IntPtr NativeMethodInfoPtr_GetHostByName_Public_Static_IPHostEntry_String_0;

		// Token: 0x040016FC RID: 5884
		private static readonly IntPtr NativeMethodInfoPtr_GetHostName_Public_Static_String_0;

		// Token: 0x040016FD RID: 5885
		private static readonly IntPtr NativeMethodInfoPtr_GetHostAddressesAsync_Public_Static_Task_1_Il2CppReferenceArray_1_IPAddress_String_0;

		// Token: 0x020001EF RID: 495
		public sealed class GetHostAddressesCallback : MulticastDelegate
		{
			// Token: 0x06001C28 RID: 7208 RVA: 0x0008FECC File Offset: 0x0008E0CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GetHostAddressesCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Dns.GetHostAddressesCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.GetHostAddressesCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001C29 RID: 7209 RVA: 0x0008FF44 File Offset: 0x0008E144
			[CallerCount(0)]
			public unsafe Il2CppReferenceArray<IPAddress> Invoke(string hostName)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(hostName);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.GetHostAddressesCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppReferenceArray_1_IPAddress_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPAddress>>(intPtr3) : null;
				}
			}

			// Token: 0x06001C2A RID: 7210 RVA: 0x0008FFB4 File Offset: 0x0008E1B4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(string hostName, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(hostName);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.GetHostAddressesCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06001C2B RID: 7211 RVA: 0x00090054 File Offset: 0x0008E254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppReferenceArray<IPAddress> EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Dns.GetHostAddressesCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppReferenceArray_1_IPAddress_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPAddress>>(intPtr3) : null;
				}
			}

			// Token: 0x06001C2C RID: 7212 RVA: 0x000900C4 File Offset: 0x0008E2C4
			// Note: this type is marked as 'beforefieldinit'.
			static GetHostAddressesCallback()
			{
				Il2CppClassPointerStore<Dns.GetHostAddressesCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Dns>.NativeClassPtr, "GetHostAddressesCallback");
				Dns.GetHostAddressesCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns.GetHostAddressesCallback>.NativeClassPtr, 100666885);
				Dns.GetHostAddressesCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppReferenceArray_1_IPAddress_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns.GetHostAddressesCallback>.NativeClassPtr, 100666886);
				Dns.GetHostAddressesCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns.GetHostAddressesCallback>.NativeClassPtr, 100666887);
				Dns.GetHostAddressesCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppReferenceArray_1_IPAddress_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Dns.GetHostAddressesCallback>.NativeClassPtr, 100666888);
			}

			// Token: 0x06001C2D RID: 7213 RVA: 0x00003A93 File Offset: 0x00001C93
			public GetHostAddressesCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001C2E RID: 7214 RVA: 0x00090135 File Offset: 0x0008E335
			public static implicit operator Dns.GetHostAddressesCallback(Func<string, Il2CppReferenceArray<IPAddress>> A_0)
			{
				return DelegateSupport.ConvertDelegate<Dns.GetHostAddressesCallback>(A_0);
			}

			// Token: 0x06001C2F RID: 7215 RVA: 0x0009013D File Offset: 0x0008E33D
			public static Dns.GetHostAddressesCallback operator +(Dns.GetHostAddressesCallback A_0, Dns.GetHostAddressesCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Dns.GetHostAddressesCallback>();
			}

			// Token: 0x06001C30 RID: 7216 RVA: 0x0009014B File Offset: 0x0008E34B
			public static Dns.GetHostAddressesCallback operator -(Dns.GetHostAddressesCallback A_0, Dns.GetHostAddressesCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Dns.GetHostAddressesCallback>();
				}
				return delegate2;
			}

			// Token: 0x040016FE RID: 5886
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040016FF RID: 5887
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppReferenceArray_1_IPAddress_String_0;

			// Token: 0x04001700 RID: 5888
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0;

			// Token: 0x04001701 RID: 5889
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Il2CppReferenceArray_1_IPAddress_IAsyncResult_0;
		}
	}
}
