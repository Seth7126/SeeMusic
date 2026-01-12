using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net
{
	// Token: 0x0200021D RID: 541
	public class WebConnectionTunnel : Object
	{
		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06002025 RID: 8229 RVA: 0x000A1E44 File Offset: 0x000A0044
		public unsafe HttpWebRequest Request
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_get_Request_Public_get_HttpWebRequest_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr3) : null;
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06002026 RID: 8230 RVA: 0x000A1E9C File Offset: 0x000A009C
		public unsafe Uri ConnectUri
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_get_ConnectUri_Public_get_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x000A1EF4 File Offset: 0x000A00F4
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebConnectionTunnel(HttpWebRequest request, Uri connectUri)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(connectUri);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06002028 RID: 8232 RVA: 0x000A1F70 File Offset: 0x000A0170
		// (set) Token: 0x06002029 RID: 8233 RVA: 0x000A1FC0 File Offset: 0x000A01C0
		public unsafe bool Success
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_get_Success_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_set_Success_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x0600202A RID: 8234 RVA: 0x000A2014 File Offset: 0x000A0214
		// (set) Token: 0x0600202B RID: 8235 RVA: 0x000A2064 File Offset: 0x000A0264
		public unsafe bool CloseConnection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_get_CloseConnection_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_set_CloseConnection_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x0600202C RID: 8236 RVA: 0x000A20B8 File Offset: 0x000A02B8
		// (set) Token: 0x0600202D RID: 8237 RVA: 0x000A2108 File Offset: 0x000A0308
		public unsafe int StatusCode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_get_StatusCode_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_set_StatusCode_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (set) Token: 0x0600202E RID: 8238 RVA: 0x000A215C File Offset: 0x000A035C
		public unsafe string StatusDescription
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_set_StatusDescription_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x0600202F RID: 8239 RVA: 0x000A21B8 File Offset: 0x000A03B8
		// (set) Token: 0x06002030 RID: 8240 RVA: 0x000A2210 File Offset: 0x000A0410
		public unsafe Il2CppStringArray Challenge
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_get_Challenge_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_set_Challenge_Private_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06002031 RID: 8241 RVA: 0x000A226C File Offset: 0x000A046C
		// (set) Token: 0x06002032 RID: 8242 RVA: 0x000A22C4 File Offset: 0x000A04C4
		public unsafe WebHeaderCollection Headers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_get_Headers_Public_get_WebHeaderCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_set_Headers_Private_set_Void_WebHeaderCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06002033 RID: 8243 RVA: 0x000A2320 File Offset: 0x000A0520
		// (set) Token: 0x06002034 RID: 8244 RVA: 0x000A2378 File Offset: 0x000A0578
		public unsafe Version ProxyVersion
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_get_ProxyVersion_Public_get_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Version>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_set_ProxyVersion_Private_set_Void_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06002035 RID: 8245 RVA: 0x000A23D4 File Offset: 0x000A05D4
		// (set) Token: 0x06002036 RID: 8246 RVA: 0x000A242C File Offset: 0x000A062C
		public unsafe Il2CppStructArray<byte> Data
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_set_Data_Private_set_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x000A2488 File Offset: 0x000A0688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600408, XrefRangeEnd = 600420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task Initialize(Stream stream, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_Initialize_Internal_Task_Stream_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x000A2514 File Offset: 0x000A0714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600420, XrefRangeEnd = 600436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ValueTuple<WebHeaderCollection, Il2CppStructArray<byte>, int>> ReadHeaders(Stream stream, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_ReadHeaders_Private_Task_1_ValueTuple_3_WebHeaderCollection_Il2CppStructArray_1_Byte_Int32_Stream_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ValueTuple<WebHeaderCollection, Il2CppStructArray<byte>, int>>>(intPtr3) : null;
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x000A25A0 File Offset: 0x000A07A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600436, XrefRangeEnd = 600439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlushContents(Stream stream, int contentLength)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contentLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel.NativeMethodInfoPtr_FlushContents_Private_Void_Stream_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000A260C File Offset: 0x000A080C
		// Note: this type is marked as 'beforefieldinit'.
		static WebConnectionTunnel()
		{
			Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebConnectionTunnel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr);
			WebConnectionTunnel.NativeFieldInfoPtr_field_Private_HttpWebRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<Request>k__BackingField");
			WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Uri_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<ConnectUri>k__BackingField");
			WebConnectionTunnel.NativeFieldInfoPtr_connectRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "connectRequest");
			WebConnectionTunnel.NativeFieldInfoPtr_ntlmAuthState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "ntlmAuthState");
			WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<Success>k__BackingField");
			WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<CloseConnection>k__BackingField");
			WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<StatusCode>k__BackingField");
			WebConnectionTunnel.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<StatusDescription>k__BackingField");
			WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<Challenge>k__BackingField");
			WebConnectionTunnel.NativeFieldInfoPtr_field_Private_WebHeaderCollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<Headers>k__BackingField");
			WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Version_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<ProxyVersion>k__BackingField");
			WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<Data>k__BackingField");
			WebConnectionTunnel.NativeMethodInfoPtr_get_Request_Public_get_HttpWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667232);
			WebConnectionTunnel.NativeMethodInfoPtr_get_ConnectUri_Public_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667233);
			WebConnectionTunnel.NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667234);
			WebConnectionTunnel.NativeMethodInfoPtr_get_Success_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667235);
			WebConnectionTunnel.NativeMethodInfoPtr_set_Success_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667236);
			WebConnectionTunnel.NativeMethodInfoPtr_get_CloseConnection_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667237);
			WebConnectionTunnel.NativeMethodInfoPtr_set_CloseConnection_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667238);
			WebConnectionTunnel.NativeMethodInfoPtr_get_StatusCode_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667239);
			WebConnectionTunnel.NativeMethodInfoPtr_set_StatusCode_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667240);
			WebConnectionTunnel.NativeMethodInfoPtr_set_StatusDescription_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667241);
			WebConnectionTunnel.NativeMethodInfoPtr_get_Challenge_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667242);
			WebConnectionTunnel.NativeMethodInfoPtr_set_Challenge_Private_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667243);
			WebConnectionTunnel.NativeMethodInfoPtr_get_Headers_Public_get_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667244);
			WebConnectionTunnel.NativeMethodInfoPtr_set_Headers_Private_set_Void_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667245);
			WebConnectionTunnel.NativeMethodInfoPtr_get_ProxyVersion_Public_get_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667246);
			WebConnectionTunnel.NativeMethodInfoPtr_set_ProxyVersion_Private_set_Void_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667247);
			WebConnectionTunnel.NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667248);
			WebConnectionTunnel.NativeMethodInfoPtr_set_Data_Private_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667249);
			WebConnectionTunnel.NativeMethodInfoPtr_Initialize_Internal_Task_Stream_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667250);
			WebConnectionTunnel.NativeMethodInfoPtr_ReadHeaders_Private_Task_1_ValueTuple_3_WebHeaderCollection_Il2CppStructArray_1_Byte_Int32_Stream_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667251);
			WebConnectionTunnel.NativeMethodInfoPtr_FlushContents_Private_Void_Stream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, 100667252);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x0000257C File Offset: 0x0000077C
		public WebConnectionTunnel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x0600203C RID: 8252 RVA: 0x000A28D0 File Offset: 0x000A0AD0
		// (set) Token: 0x0600203D RID: 8253 RVA: 0x000A2904 File Offset: 0x000A0B04
		public unsafe HttpWebRequest field_Private_HttpWebRequest_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_HttpWebRequest_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_HttpWebRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x0600203E RID: 8254 RVA: 0x000A292C File Offset: 0x000A0B2C
		// (set) Token: 0x0600203F RID: 8255 RVA: 0x000A2960 File Offset: 0x000A0B60
		public unsafe Uri field_Private_Uri_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Uri_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Uri_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06002040 RID: 8256 RVA: 0x000A2988 File Offset: 0x000A0B88
		// (set) Token: 0x06002041 RID: 8257 RVA: 0x000A29BC File Offset: 0x000A0BBC
		public unsafe HttpWebRequest connectRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_connectRequest);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_connectRequest), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06002042 RID: 8258 RVA: 0x000A29E4 File Offset: 0x000A0BE4
		// (set) Token: 0x06002043 RID: 8259 RVA: 0x000A2A0C File Offset: 0x000A0C0C
		public unsafe WebConnectionTunnel.NtlmAuthState ntlmAuthState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_ntlmAuthState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_ntlmAuthState)) = value;
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x000A2A30 File Offset: 0x000A0C30
		// (set) Token: 0x06002045 RID: 8261 RVA: 0x000A2A58 File Offset: 0x000A0C58
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06002046 RID: 8262 RVA: 0x000A2A7C File Offset: 0x000A0C7C
		// (set) Token: 0x06002047 RID: 8263 RVA: 0x000A2AA4 File Offset: 0x000A0CA4
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06002048 RID: 8264 RVA: 0x000A2AC8 File Offset: 0x000A0CC8
		// (set) Token: 0x06002049 RID: 8265 RVA: 0x000A2AF0 File Offset: 0x000A0CF0
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x0600204A RID: 8266 RVA: 0x000A2B14 File Offset: 0x000A0D14
		// (set) Token: 0x0600204B RID: 8267 RVA: 0x000A2B3D File Offset: 0x000A0D3D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x0600204C RID: 8268 RVA: 0x000A2B64 File Offset: 0x000A0D64
		// (set) Token: 0x0600204D RID: 8269 RVA: 0x000A2B98 File Offset: 0x000A0D98
		public unsafe Il2CppStringArray field_Private_Il2CppStringArray_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x0600204E RID: 8270 RVA: 0x000A2BC0 File Offset: 0x000A0DC0
		// (set) Token: 0x0600204F RID: 8271 RVA: 0x000A2BF4 File Offset: 0x000A0DF4
		public unsafe WebHeaderCollection field_Private_WebHeaderCollection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_WebHeaderCollection_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_WebHeaderCollection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06002050 RID: 8272 RVA: 0x000A2C1C File Offset: 0x000A0E1C
		// (set) Token: 0x06002051 RID: 8273 RVA: 0x000A2C50 File Offset: 0x000A0E50
		public unsafe Version field_Private_Version_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Version_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Version_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06002052 RID: 8274 RVA: 0x000A2C78 File Offset: 0x000A0E78
		// (set) Token: 0x06002053 RID: 8275 RVA: 0x000A2CAC File Offset: 0x000A0EAC
		public unsafe Il2CppStructArray<byte> field_Private_Il2CppStructArray_1_Byte_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001990 RID: 6544
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HttpWebRequest_0;

		// Token: 0x04001991 RID: 6545
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Uri_0;

		// Token: 0x04001992 RID: 6546
		private static readonly IntPtr NativeFieldInfoPtr_connectRequest;

		// Token: 0x04001993 RID: 6547
		private static readonly IntPtr NativeFieldInfoPtr_ntlmAuthState;

		// Token: 0x04001994 RID: 6548
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001995 RID: 6549
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04001996 RID: 6550
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04001997 RID: 6551
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04001998 RID: 6552
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStringArray_0;

		// Token: 0x04001999 RID: 6553
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_WebHeaderCollection_0;

		// Token: 0x0400199A RID: 6554
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Version_0;

		// Token: 0x0400199B RID: 6555
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400199C RID: 6556
		private static readonly IntPtr NativeMethodInfoPtr_get_Request_Public_get_HttpWebRequest_0;

		// Token: 0x0400199D RID: 6557
		private static readonly IntPtr NativeMethodInfoPtr_get_ConnectUri_Public_get_Uri_0;

		// Token: 0x0400199E RID: 6558
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_HttpWebRequest_Uri_0;

		// Token: 0x0400199F RID: 6559
		private static readonly IntPtr NativeMethodInfoPtr_get_Success_Public_get_Boolean_0;

		// Token: 0x040019A0 RID: 6560
		private static readonly IntPtr NativeMethodInfoPtr_set_Success_Private_set_Void_Boolean_0;

		// Token: 0x040019A1 RID: 6561
		private static readonly IntPtr NativeMethodInfoPtr_get_CloseConnection_Public_get_Boolean_0;

		// Token: 0x040019A2 RID: 6562
		private static readonly IntPtr NativeMethodInfoPtr_set_CloseConnection_Private_set_Void_Boolean_0;

		// Token: 0x040019A3 RID: 6563
		private static readonly IntPtr NativeMethodInfoPtr_get_StatusCode_Public_get_Int32_0;

		// Token: 0x040019A4 RID: 6564
		private static readonly IntPtr NativeMethodInfoPtr_set_StatusCode_Private_set_Void_Int32_0;

		// Token: 0x040019A5 RID: 6565
		private static readonly IntPtr NativeMethodInfoPtr_set_StatusDescription_Private_set_Void_String_0;

		// Token: 0x040019A6 RID: 6566
		private static readonly IntPtr NativeMethodInfoPtr_get_Challenge_Public_get_Il2CppStringArray_0;

		// Token: 0x040019A7 RID: 6567
		private static readonly IntPtr NativeMethodInfoPtr_set_Challenge_Private_set_Void_Il2CppStringArray_0;

		// Token: 0x040019A8 RID: 6568
		private static readonly IntPtr NativeMethodInfoPtr_get_Headers_Public_get_WebHeaderCollection_0;

		// Token: 0x040019A9 RID: 6569
		private static readonly IntPtr NativeMethodInfoPtr_set_Headers_Private_set_Void_WebHeaderCollection_0;

		// Token: 0x040019AA RID: 6570
		private static readonly IntPtr NativeMethodInfoPtr_get_ProxyVersion_Public_get_Version_0;

		// Token: 0x040019AB RID: 6571
		private static readonly IntPtr NativeMethodInfoPtr_set_ProxyVersion_Private_set_Void_Version_0;

		// Token: 0x040019AC RID: 6572
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x040019AD RID: 6573
		private static readonly IntPtr NativeMethodInfoPtr_set_Data_Private_set_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040019AE RID: 6574
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Internal_Task_Stream_CancellationToken_0;

		// Token: 0x040019AF RID: 6575
		private static readonly IntPtr NativeMethodInfoPtr_ReadHeaders_Private_Task_1_ValueTuple_3_WebHeaderCollection_Il2CppStructArray_1_Byte_Int32_Stream_CancellationToken_0;

		// Token: 0x040019B0 RID: 6576
		private static readonly IntPtr NativeMethodInfoPtr_FlushContents_Private_Void_Stream_Int32_0;

		// Token: 0x0200021E RID: 542
		public enum NtlmAuthState
		{
			// Token: 0x040019B2 RID: 6578
			None,
			// Token: 0x040019B3 RID: 6579
			Challenge,
			// Token: 0x040019B4 RID: 6580
			Response
		}

		// Token: 0x0200021F RID: 543
		[ObfuscatedName("System.Net.WebConnectionTunnel/<Initialize>d__42")]
		public sealed class _Initialize_d__42 : ValueType
		{
			// Token: 0x06002054 RID: 8276 RVA: 0x000A2CD4 File Offset: 0x000A0ED4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600157, XrefRangeEnd = 600316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel._Initialize_d__42.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002055 RID: 8277 RVA: 0x000A2D1C File Offset: 0x000A0F1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600316, XrefRangeEnd = 600320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel._Initialize_d__42.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002056 RID: 8278 RVA: 0x000A2D7C File Offset: 0x000A0F7C
			// Note: this type is marked as 'beforefieldinit'.
			static _Initialize_d__42()
			{
				Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<Initialize>d__42");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr);
				WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr, "<>1__state");
				WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr, "<>t__builder");
				WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_field_Public_WebConnectionTunnel_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr, "<>4__this");
				WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr, "stream");
				WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr, "cancellationToken");
				WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr__have_auth_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr, "<have_auth>5__2");
				WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr, "<>u__1");
				WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr, "<>u__2");
				WebConnectionTunnel._Initialize_d__42.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr, 100667253);
				WebConnectionTunnel._Initialize_d__42.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr, 100667254);
			}

			// Token: 0x06002057 RID: 8279 RVA: 0x000042F3 File Offset: 0x000024F3
			public _Initialize_d__42(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002058 RID: 8280 RVA: 0x000A2E6F File Offset: 0x000A106F
			public _Initialize_d__42()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebConnectionTunnel._Initialize_d__42>.NativeClassPtr))
			{
			}

			// Token: 0x17000A24 RID: 2596
			// (get) Token: 0x06002059 RID: 8281 RVA: 0x000A2E84 File Offset: 0x000A1084
			// (set) Token: 0x0600205A RID: 8282 RVA: 0x000A2EAC File Offset: 0x000A10AC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000A25 RID: 2597
			// (get) Token: 0x0600205B RID: 8283 RVA: 0x000A2ED0 File Offset: 0x000A10D0
			// (set) Token: 0x0600205C RID: 8284 RVA: 0x000A2F02 File Offset: 0x000A1102
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A26 RID: 2598
			// (get) Token: 0x0600205D RID: 8285 RVA: 0x000A2F38 File Offset: 0x000A1138
			// (set) Token: 0x0600205E RID: 8286 RVA: 0x000A2F6C File Offset: 0x000A116C
			public unsafe WebConnectionTunnel field_Public_WebConnectionTunnel_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_field_Public_WebConnectionTunnel_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebConnectionTunnel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_field_Public_WebConnectionTunnel_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A27 RID: 2599
			// (get) Token: 0x0600205F RID: 8287 RVA: 0x000A2F94 File Offset: 0x000A1194
			// (set) Token: 0x06002060 RID: 8288 RVA: 0x000A2FC8 File Offset: 0x000A11C8
			public unsafe Stream stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A28 RID: 2600
			// (get) Token: 0x06002061 RID: 8289 RVA: 0x000A2FF0 File Offset: 0x000A11F0
			// (set) Token: 0x06002062 RID: 8290 RVA: 0x000A3022 File Offset: 0x000A1222
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A29 RID: 2601
			// (get) Token: 0x06002063 RID: 8291 RVA: 0x000A3058 File Offset: 0x000A1258
			// (set) Token: 0x06002064 RID: 8292 RVA: 0x000A3080 File Offset: 0x000A1280
			public unsafe bool _have_auth_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr__have_auth_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr__have_auth_5__2)) = value;
				}
			}

			// Token: 0x17000A2A RID: 2602
			// (get) Token: 0x06002065 RID: 8293 RVA: 0x000A30A4 File Offset: 0x000A12A4
			// (set) Token: 0x06002066 RID: 8294 RVA: 0x000A30D6 File Offset: 0x000A12D6
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A2B RID: 2603
			// (get) Token: 0x06002067 RID: 8295 RVA: 0x000A310C File Offset: 0x000A130C
			// (set) Token: 0x06002068 RID: 8296 RVA: 0x000A3140 File Offset: 0x000A1340
			public unsafe ConfiguredTaskAwaitable<ValueTuple<WebHeaderCollection, Il2CppStructArray<byte>, int>>.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<ValueTuple<WebHeaderCollection, Il2CppStructArray<byte>, int>>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._Initialize_d__42.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040019B5 RID: 6581
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040019B6 RID: 6582
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040019B7 RID: 6583
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebConnectionTunnel_0;

			// Token: 0x040019B8 RID: 6584
			private static readonly IntPtr NativeFieldInfoPtr_stream;

			// Token: 0x040019B9 RID: 6585
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040019BA RID: 6586
			private static readonly IntPtr NativeFieldInfoPtr__have_auth_5__2;

			// Token: 0x040019BB RID: 6587
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040019BC RID: 6588
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x040019BD RID: 6589
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040019BE RID: 6590
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000220 RID: 544
		[ObfuscatedName("System.Net.WebConnectionTunnel/<ReadHeaders>d__43")]
		public sealed class _ReadHeaders_d__43 : ValueType
		{
			// Token: 0x06002069 RID: 8297 RVA: 0x000A3168 File Offset: 0x000A1368
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600320, XrefRangeEnd = 600402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel._ReadHeaders_d__43.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600206A RID: 8298 RVA: 0x000A31B0 File Offset: 0x000A13B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 600402, XrefRangeEnd = 600408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebConnectionTunnel._ReadHeaders_d__43.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600206B RID: 8299 RVA: 0x000A3210 File Offset: 0x000A1410
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadHeaders_d__43()
			{
				Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebConnectionTunnel>.NativeClassPtr, "<ReadHeaders>d__43");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr);
				WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, "<>1__state");
				WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, "<>t__builder");
				WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, "cancellationToken");
				WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, "stream");
				WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_field_Public_WebConnectionTunnel_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, "<>4__this");
				WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__retBuffer_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, "<retBuffer>5__2");
				WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__status_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, "<status>5__3");
				WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__buffer_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, "<buffer>5__4");
				WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__ms_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, "<ms>5__5");
				WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, "<>u__1");
				WebConnectionTunnel._ReadHeaders_d__43.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, 100667255);
				WebConnectionTunnel._ReadHeaders_d__43.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr, 100667256);
			}

			// Token: 0x0600206C RID: 8300 RVA: 0x000042F3 File Offset: 0x000024F3
			public _ReadHeaders_d__43(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600206D RID: 8301 RVA: 0x000A332B File Offset: 0x000A152B
			public _ReadHeaders_d__43()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebConnectionTunnel._ReadHeaders_d__43>.NativeClassPtr))
			{
			}

			// Token: 0x17000A2C RID: 2604
			// (get) Token: 0x0600206E RID: 8302 RVA: 0x000A3340 File Offset: 0x000A1540
			// (set) Token: 0x0600206F RID: 8303 RVA: 0x000A3368 File Offset: 0x000A1568
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000A2D RID: 2605
			// (get) Token: 0x06002070 RID: 8304 RVA: 0x000A338C File Offset: 0x000A158C
			// (set) Token: 0x06002071 RID: 8305 RVA: 0x000A33C0 File Offset: 0x000A15C0
			public unsafe AsyncTaskMethodBuilder<ValueTuple<WebHeaderCollection, Il2CppStructArray<byte>, int>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<ValueTuple<WebHeaderCollection, Il2CppStructArray<byte>, int>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A2E RID: 2606
			// (get) Token: 0x06002072 RID: 8306 RVA: 0x000A33E8 File Offset: 0x000A15E8
			// (set) Token: 0x06002073 RID: 8307 RVA: 0x000A341A File Offset: 0x000A161A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000A2F RID: 2607
			// (get) Token: 0x06002074 RID: 8308 RVA: 0x000A3450 File Offset: 0x000A1650
			// (set) Token: 0x06002075 RID: 8309 RVA: 0x000A3484 File Offset: 0x000A1684
			public unsafe Stream stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A30 RID: 2608
			// (get) Token: 0x06002076 RID: 8310 RVA: 0x000A34AC File Offset: 0x000A16AC
			// (set) Token: 0x06002077 RID: 8311 RVA: 0x000A34E0 File Offset: 0x000A16E0
			public unsafe WebConnectionTunnel field_Public_WebConnectionTunnel_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_field_Public_WebConnectionTunnel_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebConnectionTunnel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr_field_Public_WebConnectionTunnel_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A31 RID: 2609
			// (get) Token: 0x06002078 RID: 8312 RVA: 0x000A3508 File Offset: 0x000A1708
			// (set) Token: 0x06002079 RID: 8313 RVA: 0x000A353C File Offset: 0x000A173C
			public unsafe Il2CppStructArray<byte> _retBuffer_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__retBuffer_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__retBuffer_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A32 RID: 2610
			// (get) Token: 0x0600207A RID: 8314 RVA: 0x000A3564 File Offset: 0x000A1764
			// (set) Token: 0x0600207B RID: 8315 RVA: 0x000A358C File Offset: 0x000A178C
			public unsafe int _status_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__status_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__status_5__3)) = value;
				}
			}

			// Token: 0x17000A33 RID: 2611
			// (get) Token: 0x0600207C RID: 8316 RVA: 0x000A35B0 File Offset: 0x000A17B0
			// (set) Token: 0x0600207D RID: 8317 RVA: 0x000A35E4 File Offset: 0x000A17E4
			public unsafe Il2CppStructArray<byte> _buffer_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__buffer_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__buffer_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A34 RID: 2612
			// (get) Token: 0x0600207E RID: 8318 RVA: 0x000A360C File Offset: 0x000A180C
			// (set) Token: 0x0600207F RID: 8319 RVA: 0x000A3640 File Offset: 0x000A1840
			public unsafe MemoryStream _ms_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__ms_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr__ms_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A35 RID: 2613
			// (get) Token: 0x06002080 RID: 8320 RVA: 0x000A3668 File Offset: 0x000A1868
			// (set) Token: 0x06002081 RID: 8321 RVA: 0x000A369C File Offset: 0x000A189C
			public unsafe ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebConnectionTunnel._ReadHeaders_d__43.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040019BF RID: 6591
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040019C0 RID: 6592
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040019C1 RID: 6593
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040019C2 RID: 6594
			private static readonly IntPtr NativeFieldInfoPtr_stream;

			// Token: 0x040019C3 RID: 6595
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebConnectionTunnel_0;

			// Token: 0x040019C4 RID: 6596
			private static readonly IntPtr NativeFieldInfoPtr__retBuffer_5__2;

			// Token: 0x040019C5 RID: 6597
			private static readonly IntPtr NativeFieldInfoPtr__status_5__3;

			// Token: 0x040019C6 RID: 6598
			private static readonly IntPtr NativeFieldInfoPtr__buffer_5__4;

			// Token: 0x040019C7 RID: 6599
			private static readonly IntPtr NativeFieldInfoPtr__ms_5__5;

			// Token: 0x040019C8 RID: 6600
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040019C9 RID: 6601
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040019CA RID: 6602
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
