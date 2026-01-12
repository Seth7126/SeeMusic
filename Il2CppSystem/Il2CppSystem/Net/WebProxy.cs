using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Text.RegularExpressions;

namespace Il2CppSystem.Net
{
	// Token: 0x020001D9 RID: 473
	[Serializable]
	public class WebProxy : Object
	{
		// Token: 0x06001B42 RID: 6978 RVA: 0x0008B778 File Offset: 0x00089978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595593, XrefRangeEnd = 595597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebProxy()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebProxy>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x0008B7C4 File Offset: 0x000899C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595597, XrefRangeEnd = 595606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebProxy(Uri Address, bool BypassOnLocal, Il2CppStringArray BypassList, ICredentials Credentials)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebProxy>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(Address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref BypassOnLocal;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(BypassList);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(Credentials);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr__ctor_Public_Void_Uri_Boolean_Il2CppStringArray_ICredentials_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001B44 RID: 6980 RVA: 0x0008B86C File Offset: 0x00089A6C
		public unsafe virtual ICredentials Credentials
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_get_Credentials_Public_Virtual_Final_New_get_ICredentials_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr3) : null;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001B45 RID: 6981 RVA: 0x0008B8C4 File Offset: 0x00089AC4
		// (set) Token: 0x06001B46 RID: 6982 RVA: 0x0008B914 File Offset: 0x00089B14
		public unsafe bool UseDefaultCredentials
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595606, XrefRangeEnd = 595608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_get_UseDefaultCredentials_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595608, XrefRangeEnd = 595615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_set_UseDefaultCredentials_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x0008B968 File Offset: 0x00089B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595615, XrefRangeEnd = 595631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Uri GetProxy(Uri destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_GetProxy_Public_Virtual_Final_New_Uri_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x0008B9D8 File Offset: 0x00089BD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 595644, RefRangeEnd = 595646, XrefRangeStart = 595631, XrefRangeEnd = 595644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateRegExList(bool canThrow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref canThrow;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_UpdateRegExList_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x0008BA2C File Offset: 0x00089C2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 595663, RefRangeEnd = 595664, XrefRangeStart = 595646, XrefRangeEnd = 595663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsMatchInBypassList(Uri input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_IsMatchInBypassList_Private_Boolean_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x0008BA94 File Offset: 0x00089C94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595664, XrefRangeEnd = 595675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLocal(Uri host)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(host);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_IsLocal_Private_Boolean_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x0008BAFC File Offset: 0x00089CFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595675, XrefRangeEnd = 595682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLocalInProxyHash(Uri host)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(host);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_IsLocalInProxyHash_Private_Boolean_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x0008BB64 File Offset: 0x00089D64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595682, XrefRangeEnd = 595696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsBypassed(Uri host)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(host);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_IsBypassed_Public_Virtual_Final_New_Boolean_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x0008BBCC File Offset: 0x00089DCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 595724, RefRangeEnd = 595726, XrefRangeStart = 595696, XrefRangeEnd = 595724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsBypassedManual(Uri host)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(host);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_IsBypassedManual_Private_Boolean_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x0008BC34 File Offset: 0x00089E34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595726, XrefRangeEnd = 595768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebProxy(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebProxy>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x0008BCB4 File Offset: 0x00089EB4
		[CallerCount(0)]
		public unsafe virtual void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x0008BD2C File Offset: 0x00089F2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595768, XrefRangeEnd = 595787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WebProxy.NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001B51 RID: 6993 RVA: 0x0008BDB0 File Offset: 0x00089FB0
		public unsafe AutoWebProxyScriptEngine ScriptEngine
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_get_ScriptEngine_Internal_get_AutoWebProxyScriptEngine_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AutoWebProxyScriptEngine>(intPtr3) : null;
			}
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x0008BE08 File Offset: 0x0008A008
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 595791, RefRangeEnd = 595794, XrefRangeStart = 595787, XrefRangeEnd = 595791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWebProxy CreateDefaultProxy()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_CreateDefaultProxy_Public_Static_IWebProxy_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr3) : null;
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x0008BE50 File Offset: 0x0008A050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595794, XrefRangeEnd = 595795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebProxy(bool enableAutoproxy)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebProxy>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enableAutoproxy;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x0008BEB0 File Offset: 0x0008A0B0
		[CallerCount(0)]
		public unsafe void UnsafeUpdateFromRegistry()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_UnsafeUpdateFromRegistry_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x0008BEF4 File Offset: 0x0008A0F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595795, XrefRangeEnd = 595799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetProxyAuto(Uri destination, out Uri proxyUri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_GetProxyAuto_Private_Boolean_Uri_byref_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			proxyUri = ((intPtr4 == 0) ? null : new Uri(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x0008BF8C File Offset: 0x0008A18C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595799, XrefRangeEnd = 595801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsBypassedAuto(Uri destination, out bool isBypassed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isBypassed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_IsBypassedAuto_Private_Boolean_Uri_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x0008C008 File Offset: 0x0008A208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595801, XrefRangeEnd = 595820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AreAllBypassed(IEnumerable<string> proxies, bool checkFirstOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(proxies);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkFirstOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_AreAllBypassed_Private_Static_Boolean_IEnumerable_1_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x0008C074 File Offset: 0x0008A274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 595820, XrefRangeEnd = 595827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Uri ProxyUri(string proxyName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(proxyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebProxy.NativeMethodInfoPtr_ProxyUri_Private_Static_Uri_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x0008C0D4 File Offset: 0x0008A2D4
		// Note: this type is marked as 'beforefieldinit'.
		static WebProxy()
		{
			Il2CppClassPointerStore<WebProxy>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebProxy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebProxy>.NativeClassPtr);
			WebProxy.NativeFieldInfoPtr__UseRegistry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, "_UseRegistry");
			WebProxy.NativeFieldInfoPtr__BypassOnLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, "_BypassOnLocal");
			WebProxy.NativeFieldInfoPtr_m_EnableAutoproxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, "m_EnableAutoproxy");
			WebProxy.NativeFieldInfoPtr__ProxyAddress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, "_ProxyAddress");
			WebProxy.NativeFieldInfoPtr__BypassList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, "_BypassList");
			WebProxy.NativeFieldInfoPtr__Credentials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, "_Credentials");
			WebProxy.NativeFieldInfoPtr__RegExBypassList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, "_RegExBypassList");
			WebProxy.NativeFieldInfoPtr__ProxyHostAddresses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, "_ProxyHostAddresses");
			WebProxy.NativeFieldInfoPtr_m_ScriptEngine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, "m_ScriptEngine");
			WebProxy.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666779);
			WebProxy.NativeMethodInfoPtr__ctor_Public_Void_Uri_Boolean_Il2CppStringArray_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666780);
			WebProxy.NativeMethodInfoPtr_get_Credentials_Public_Virtual_Final_New_get_ICredentials_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666781);
			WebProxy.NativeMethodInfoPtr_get_UseDefaultCredentials_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666782);
			WebProxy.NativeMethodInfoPtr_set_UseDefaultCredentials_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666783);
			WebProxy.NativeMethodInfoPtr_GetProxy_Public_Virtual_Final_New_Uri_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666784);
			WebProxy.NativeMethodInfoPtr_UpdateRegExList_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666785);
			WebProxy.NativeMethodInfoPtr_IsMatchInBypassList_Private_Boolean_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666786);
			WebProxy.NativeMethodInfoPtr_IsLocal_Private_Boolean_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666787);
			WebProxy.NativeMethodInfoPtr_IsLocalInProxyHash_Private_Boolean_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666788);
			WebProxy.NativeMethodInfoPtr_IsBypassed_Public_Virtual_Final_New_Boolean_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666789);
			WebProxy.NativeMethodInfoPtr_IsBypassedManual_Private_Boolean_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666790);
			WebProxy.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666791);
			WebProxy.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666792);
			WebProxy.NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666793);
			WebProxy.NativeMethodInfoPtr_get_ScriptEngine_Internal_get_AutoWebProxyScriptEngine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666794);
			WebProxy.NativeMethodInfoPtr_CreateDefaultProxy_Public_Static_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666795);
			WebProxy.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666796);
			WebProxy.NativeMethodInfoPtr_UnsafeUpdateFromRegistry_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666797);
			WebProxy.NativeMethodInfoPtr_GetProxyAuto_Private_Boolean_Uri_byref_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666798);
			WebProxy.NativeMethodInfoPtr_IsBypassedAuto_Private_Boolean_Uri_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666799);
			WebProxy.NativeMethodInfoPtr_AreAllBypassed_Private_Static_Boolean_IEnumerable_1_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666800);
			WebProxy.NativeMethodInfoPtr_ProxyUri_Private_Static_Uri_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebProxy>.NativeClassPtr, 100666801);
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x0000257C File Offset: 0x0000077C
		public WebProxy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06001B5B RID: 7003 RVA: 0x0008C384 File Offset: 0x0008A584
		// (set) Token: 0x06001B5C RID: 7004 RVA: 0x0008C3AC File Offset: 0x0008A5AC
		public unsafe bool _UseRegistry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__UseRegistry);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__UseRegistry)) = value;
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001B5D RID: 7005 RVA: 0x0008C3D0 File Offset: 0x0008A5D0
		// (set) Token: 0x06001B5E RID: 7006 RVA: 0x0008C3F8 File Offset: 0x0008A5F8
		public unsafe bool _BypassOnLocal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__BypassOnLocal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__BypassOnLocal)) = value;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001B5F RID: 7007 RVA: 0x0008C41C File Offset: 0x0008A61C
		// (set) Token: 0x06001B60 RID: 7008 RVA: 0x0008C444 File Offset: 0x0008A644
		public unsafe bool m_EnableAutoproxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr_m_EnableAutoproxy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr_m_EnableAutoproxy)) = value;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001B61 RID: 7009 RVA: 0x0008C468 File Offset: 0x0008A668
		// (set) Token: 0x06001B62 RID: 7010 RVA: 0x0008C49C File Offset: 0x0008A69C
		public unsafe Uri _ProxyAddress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__ProxyAddress);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__ProxyAddress), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001B63 RID: 7011 RVA: 0x0008C4C4 File Offset: 0x0008A6C4
		// (set) Token: 0x06001B64 RID: 7012 RVA: 0x0008C4F8 File Offset: 0x0008A6F8
		public unsafe ArrayList _BypassList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__BypassList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__BypassList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001B65 RID: 7013 RVA: 0x0008C520 File Offset: 0x0008A720
		// (set) Token: 0x06001B66 RID: 7014 RVA: 0x0008C554 File Offset: 0x0008A754
		public unsafe ICredentials _Credentials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__Credentials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__Credentials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001B67 RID: 7015 RVA: 0x0008C57C File Offset: 0x0008A77C
		// (set) Token: 0x06001B68 RID: 7016 RVA: 0x0008C5B0 File Offset: 0x0008A7B0
		public unsafe Il2CppReferenceArray<Regex> _RegExBypassList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__RegExBypassList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Regex>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__RegExBypassList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001B69 RID: 7017 RVA: 0x0008C5D8 File Offset: 0x0008A7D8
		// (set) Token: 0x06001B6A RID: 7018 RVA: 0x0008C60C File Offset: 0x0008A80C
		public unsafe Hashtable _ProxyHostAddresses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__ProxyHostAddresses);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr__ProxyHostAddresses), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001B6B RID: 7019 RVA: 0x0008C634 File Offset: 0x0008A834
		// (set) Token: 0x06001B6C RID: 7020 RVA: 0x0008C668 File Offset: 0x0008A868
		public unsafe AutoWebProxyScriptEngine m_ScriptEngine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr_m_ScriptEngine);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AutoWebProxyScriptEngine>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebProxy.NativeFieldInfoPtr_m_ScriptEngine), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001668 RID: 5736
		private static readonly IntPtr NativeFieldInfoPtr__UseRegistry;

		// Token: 0x04001669 RID: 5737
		private static readonly IntPtr NativeFieldInfoPtr__BypassOnLocal;

		// Token: 0x0400166A RID: 5738
		private static readonly IntPtr NativeFieldInfoPtr_m_EnableAutoproxy;

		// Token: 0x0400166B RID: 5739
		private static readonly IntPtr NativeFieldInfoPtr__ProxyAddress;

		// Token: 0x0400166C RID: 5740
		private static readonly IntPtr NativeFieldInfoPtr__BypassList;

		// Token: 0x0400166D RID: 5741
		private static readonly IntPtr NativeFieldInfoPtr__Credentials;

		// Token: 0x0400166E RID: 5742
		private static readonly IntPtr NativeFieldInfoPtr__RegExBypassList;

		// Token: 0x0400166F RID: 5743
		private static readonly IntPtr NativeFieldInfoPtr__ProxyHostAddresses;

		// Token: 0x04001670 RID: 5744
		private static readonly IntPtr NativeFieldInfoPtr_m_ScriptEngine;

		// Token: 0x04001671 RID: 5745
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001672 RID: 5746
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Uri_Boolean_Il2CppStringArray_ICredentials_0;

		// Token: 0x04001673 RID: 5747
		private static readonly IntPtr NativeMethodInfoPtr_get_Credentials_Public_Virtual_Final_New_get_ICredentials_0;

		// Token: 0x04001674 RID: 5748
		private static readonly IntPtr NativeMethodInfoPtr_get_UseDefaultCredentials_Public_get_Boolean_0;

		// Token: 0x04001675 RID: 5749
		private static readonly IntPtr NativeMethodInfoPtr_set_UseDefaultCredentials_Public_set_Void_Boolean_0;

		// Token: 0x04001676 RID: 5750
		private static readonly IntPtr NativeMethodInfoPtr_GetProxy_Public_Virtual_Final_New_Uri_Uri_0;

		// Token: 0x04001677 RID: 5751
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRegExList_Private_Void_Boolean_0;

		// Token: 0x04001678 RID: 5752
		private static readonly IntPtr NativeMethodInfoPtr_IsMatchInBypassList_Private_Boolean_Uri_0;

		// Token: 0x04001679 RID: 5753
		private static readonly IntPtr NativeMethodInfoPtr_IsLocal_Private_Boolean_Uri_0;

		// Token: 0x0400167A RID: 5754
		private static readonly IntPtr NativeMethodInfoPtr_IsLocalInProxyHash_Private_Boolean_Uri_0;

		// Token: 0x0400167B RID: 5755
		private static readonly IntPtr NativeMethodInfoPtr_IsBypassed_Public_Virtual_Final_New_Boolean_Uri_0;

		// Token: 0x0400167C RID: 5756
		private static readonly IntPtr NativeMethodInfoPtr_IsBypassedManual_Private_Boolean_Uri_0;

		// Token: 0x0400167D RID: 5757
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400167E RID: 5758
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400167F RID: 5759
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Protected_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001680 RID: 5760
		private static readonly IntPtr NativeMethodInfoPtr_get_ScriptEngine_Internal_get_AutoWebProxyScriptEngine_0;

		// Token: 0x04001681 RID: 5761
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefaultProxy_Public_Static_IWebProxy_0;

		// Token: 0x04001682 RID: 5762
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0;

		// Token: 0x04001683 RID: 5763
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeUpdateFromRegistry_Internal_Void_0;

		// Token: 0x04001684 RID: 5764
		private static readonly IntPtr NativeMethodInfoPtr_GetProxyAuto_Private_Boolean_Uri_byref_Uri_0;

		// Token: 0x04001685 RID: 5765
		private static readonly IntPtr NativeMethodInfoPtr_IsBypassedAuto_Private_Boolean_Uri_byref_Boolean_0;

		// Token: 0x04001686 RID: 5766
		private static readonly IntPtr NativeMethodInfoPtr_AreAllBypassed_Private_Static_Boolean_IEnumerable_1_String_Boolean_0;

		// Token: 0x04001687 RID: 5767
		private static readonly IntPtr NativeMethodInfoPtr_ProxyUri_Private_Static_Uri_String_0;
	}
}
