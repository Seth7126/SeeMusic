using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;

namespace UnityEngine.Networking
{
	// Token: 0x02000006 RID: 6
	public class UnityWebRequest : Object
	{
		// Token: 0x06000067 RID: 103 RVA: 0x000038C8 File Offset: 0x00001AC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1164148, RefRangeEnd = 1164151, XrefRangeStart = 1164146, XrefRangeEnd = 1164148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetWebErrorString(UnityWebRequest.UnityWebRequestError err)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref err;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_GetWebErrorString_Private_Static_String_UnityWebRequestError_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003918 File Offset: 0x00001B18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1164153, RefRangeEnd = 1164154, XrefRangeStart = 1164151, XrefRangeEnd = 1164153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetHTTPStatusString(long responseCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref responseCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_GetHTTPStatusString_Internal_Static_String_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003968 File Offset: 0x00001B68
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000039B8 File Offset: 0x00001BB8
		public unsafe bool disposeCertificateHandlerOnDispose
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_disposeCertificateHandlerOnDispose_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_disposeCertificateHandlerOnDispose_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003A0C File Offset: 0x00001C0C
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00003A5C File Offset: 0x00001C5C
		public unsafe bool disposeDownloadHandlerOnDispose
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_disposeDownloadHandlerOnDispose_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_disposeDownloadHandlerOnDispose_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003AB0 File Offset: 0x00001CB0
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00003B00 File Offset: 0x00001D00
		public unsafe bool disposeUploadHandlerOnDispose
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_disposeUploadHandlerOnDispose_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_disposeUploadHandlerOnDispose_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003B54 File Offset: 0x00001D54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164154, XrefRangeEnd = 1164156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_Create_Internal_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003B98 File Offset: 0x00001D98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164156, XrefRangeEnd = 1164158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_Release_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003BDC File Offset: 0x00001DDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1164166, RefRangeEnd = 1164168, XrefRangeStart = 1164158, XrefRangeEnd = 1164166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_InternalDestroy_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003C20 File Offset: 0x00001E20
		[CallerCount(0)]
		public unsafe void InternalSetDefaults()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_InternalSetDefaults_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003C64 File Offset: 0x00001E64
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1164173, RefRangeEnd = 1164192, XrefRangeStart = 1164168, XrefRangeEnd = 1164173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest(string url, string method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003CE0 File Offset: 0x00001EE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1164212, RefRangeEnd = 1164213, XrefRangeStart = 1164192, XrefRangeEnd = 1164212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest(Uri uri, string method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr__ctor_Public_Void_Uri_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003D5C File Offset: 0x00001F5C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1164220, RefRangeEnd = 1164223, XrefRangeStart = 1164213, XrefRangeEnd = 1164220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest(string url, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(downloadHandler);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uploadHandler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr__ctor_Public_Void_String_String_DownloadHandler_UploadHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003E08 File Offset: 0x00002008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164223, XrefRangeEnd = 1164228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnityWebRequest.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003E58 File Offset: 0x00002058
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1164234, RefRangeEnd = 1164235, XrefRangeStart = 1164228, XrefRangeEnd = 1164234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003E9C File Offset: 0x0000209C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1164241, RefRangeEnd = 1164243, XrefRangeStart = 1164235, XrefRangeEnd = 1164241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisposeHandlers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_DisposeHandlers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003EE0 File Offset: 0x000020E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164243, XrefRangeEnd = 1164245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequestAsyncOperation BeginWebRequest()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_BeginWebRequest_Internal_UnityWebRequestAsyncOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityWebRequestAsyncOperation>(intPtr3) : null;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003F38 File Offset: 0x00002138
		[CallerCount(57)]
		[CachedScanResults(RefRangeStart = 1164248, RefRangeEnd = 1164305, XrefRangeStart = 1164245, XrefRangeEnd = 1164248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncOperation Send()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_Send_Public_AsyncOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsyncOperation>(intPtr3) : null;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003F90 File Offset: 0x00002190
		[CallerCount(57)]
		[CachedScanResults(RefRangeStart = 1164248, RefRangeEnd = 1164305, XrefRangeStart = 1164248, XrefRangeEnd = 1164305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequestAsyncOperation SendWebRequest()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_SendWebRequest_Public_UnityWebRequestAsyncOperation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityWebRequestAsyncOperation>(intPtr3) : null;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003FE8 File Offset: 0x000021E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164305, XrefRangeEnd = 1164307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Abort()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_Abort_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000402C File Offset: 0x0000222C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164307, XrefRangeEnd = 1164309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest.UnityWebRequestError SetMethod(UnityWebRequest.UnityWebRequestMethod methodType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref methodType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_SetMethod_Private_UnityWebRequestError_UnityWebRequestMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004090 File Offset: 0x00002290
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1164313, RefRangeEnd = 1164314, XrefRangeStart = 1164309, XrefRangeEnd = 1164313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalSetMethod(UnityWebRequest.UnityWebRequestMethod methodType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref methodType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_InternalSetMethod_Internal_Void_UnityWebRequestMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000040E4 File Offset: 0x000022E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164314, XrefRangeEnd = 1164316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest.UnityWebRequestError SetCustomMethod(string customMethodName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(customMethodName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_SetCustomMethod_Private_UnityWebRequestError_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000414C File Offset: 0x0000234C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164316, XrefRangeEnd = 1164320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalSetCustomMethod(string customMethodName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(customMethodName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_InternalSetCustomMethod_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00005C68 File Offset: 0x00003E68
		// (set) Token: 0x06000081 RID: 129 RVA: 0x000041A8 File Offset: 0x000023A8
		public unsafe string method
		{
			get
			{
				string text;
				switch (this.GetMethod())
				{
				case UnityWebRequest.UnityWebRequestMethod.Get:
					text = "GET";
					break;
				case UnityWebRequest.UnityWebRequestMethod.Post:
					text = "POST";
					break;
				case UnityWebRequest.UnityWebRequestMethod.Put:
					text = "PUT";
					break;
				case UnityWebRequest.UnityWebRequestMethod.Head:
					text = "HEAD";
					break;
				default:
					text = this.GetCustomMethod();
					break;
				}
				return text;
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1164329, RefRangeEnd = 1164334, XrefRangeStart = 1164320, XrefRangeEnd = 1164329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_method_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004204 File Offset: 0x00002404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164334, XrefRangeEnd = 1164336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest.UnityWebRequestError GetError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_GetError_Private_UnityWebRequestError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00004254 File Offset: 0x00002454
		public unsafe string error
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 1164340, RefRangeEnd = 1164420, XrefRangeStart = 1164336, XrefRangeEnd = 1164340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_error_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00005CC3 File Offset: 0x00003EC3
		// (set) Token: 0x06000084 RID: 132 RVA: 0x000042A0 File Offset: 0x000024A0
		public unsafe bool use100Continue
		{
			get
			{
				return UnityWebRequest.get_use100ContinueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164420, XrefRangeEnd = 1164422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_use100Continue_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005CD8 File Offset: 0x00003ED8
		// (set) Token: 0x06000085 RID: 133 RVA: 0x000042F4 File Offset: 0x000024F4
		public unsafe bool useHttpContinue
		{
			get
			{
				return this.use100Continue;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1164433, RefRangeEnd = 1164434, XrefRangeStart = 1164422, XrefRangeEnd = 1164433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_useHttpContinue_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004348 File Offset: 0x00002548
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00004394 File Offset: 0x00002594
		public unsafe string url
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1164436, RefRangeEnd = 1164441, XrefRangeStart = 1164434, XrefRangeEnd = 1164436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_url_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1164448, RefRangeEnd = 1164452, XrefRangeStart = 1164441, XrefRangeEnd = 1164448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_url_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005CF0 File Offset: 0x00003EF0
		// (set) Token: 0x06000088 RID: 136 RVA: 0x000043F0 File Offset: 0x000025F0
		public unsafe Uri uri
		{
			get
			{
				return new Uri(this.GetUrl());
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164452, XrefRangeEnd = 1164468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_uri_Public_set_Void_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000444C File Offset: 0x0000264C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1164436, RefRangeEnd = 1164441, XrefRangeStart = 1164436, XrefRangeEnd = 1164441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetUrl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_GetUrl_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004498 File Offset: 0x00002698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164468, XrefRangeEnd = 1164470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest.UnityWebRequestError SetUrl(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_SetUrl_Private_UnityWebRequestError_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004500 File Offset: 0x00002700
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1164474, RefRangeEnd = 1164477, XrefRangeStart = 1164470, XrefRangeEnd = 1164474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalSetUrl(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_InternalSetUrl_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600008C RID: 140 RVA: 0x0000455C File Offset: 0x0000275C
		public unsafe long responseCode
		{
			[CallerCount(52)]
			[CachedScanResults(RefRangeStart = 1164479, RefRangeEnd = 1164531, XrefRangeStart = 1164477, XrefRangeEnd = 1164479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_responseCode_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000045AC File Offset: 0x000027AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164531, XrefRangeEnd = 1164533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetUploadProgress()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_GetUploadProgress_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000045FC File Offset: 0x000027FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164533, XrefRangeEnd = 1164535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsExecuting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_IsExecuting_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600008F RID: 143 RVA: 0x0000464C File Offset: 0x0000284C
		public unsafe float uploadProgress
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 1164539, RefRangeEnd = 1164556, XrefRangeStart = 1164535, XrefRangeEnd = 1164539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_uploadProgress_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000090 RID: 144 RVA: 0x0000469C File Offset: 0x0000289C
		public unsafe bool isModifiable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164556, XrefRangeEnd = 1164558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_isModifiable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000046EC File Offset: 0x000028EC
		public unsafe bool isDone
		{
			[CallerCount(79)]
			[CachedScanResults(RefRangeStart = 1164560, RefRangeEnd = 1164639, XrefRangeStart = 1164558, XrefRangeEnd = 1164560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_isDone_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000092 RID: 146 RVA: 0x0000473C File Offset: 0x0000293C
		public unsafe bool isNetworkError
		{
			[CallerCount(43)]
			[CachedScanResults(RefRangeStart = 1164641, RefRangeEnd = 1164684, XrefRangeStart = 1164639, XrefRangeEnd = 1164641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_isNetworkError_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000478C File Offset: 0x0000298C
		public unsafe bool isHttpError
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1164686, RefRangeEnd = 1164690, XrefRangeStart = 1164684, XrefRangeEnd = 1164686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_isHttpError_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000047DC File Offset: 0x000029DC
		public unsafe UnityWebRequest.Result result
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 1164692, RefRangeEnd = 1164714, XrefRangeStart = 1164690, XrefRangeEnd = 1164692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_result_Public_get_Result_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000482C File Offset: 0x00002A2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164714, XrefRangeEnd = 1164716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetDownloadProgress()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_GetDownloadProgress_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000096 RID: 150 RVA: 0x0000487C File Offset: 0x00002A7C
		public unsafe float downloadProgress
		{
			[CallerCount(33)]
			[CachedScanResults(RefRangeStart = 1164720, RefRangeEnd = 1164753, XrefRangeStart = 1164716, XrefRangeEnd = 1164720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_downloadProgress_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000048CC File Offset: 0x00002ACC
		public unsafe ulong downloadedBytes
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 1164755, RefRangeEnd = 1164769, XrefRangeStart = 1164753, XrefRangeEnd = 1164755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_downloadedBytes_Public_get_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000491C File Offset: 0x00002B1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164769, XrefRangeEnd = 1164771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest.UnityWebRequestError InternalSetRequestHeader(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_InternalSetRequestHeader_Internal_UnityWebRequestError_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000499C File Offset: 0x00002B9C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1164776, RefRangeEnd = 1164800, XrefRangeStart = 1164771, XrefRangeEnd = 1164776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRequestHeader(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_SetRequestHeader_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004A10 File Offset: 0x00002C10
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1164802, RefRangeEnd = 1164807, XrefRangeStart = 1164800, XrefRangeEnd = 1164802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetResponseHeader(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_GetResponseHeader_Public_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004A74 File Offset: 0x00002C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164807, XrefRangeEnd = 1164809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetResponseHeaderKeys()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_GetResponseHeaderKeys_Internal_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004ACC File Offset: 0x00002CCC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1164830, RefRangeEnd = 1164836, XrefRangeStart = 1164809, XrefRangeEnd = 1164830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<string, string> GetResponseHeaders()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_GetResponseHeaders_Public_Dictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr3) : null;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004B24 File Offset: 0x00002D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164836, XrefRangeEnd = 1164838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest.UnityWebRequestError SetUploadHandler(UploadHandler uh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uh);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_SetUploadHandler_Private_UnityWebRequestError_UploadHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00004B8C File Offset: 0x00002D8C
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00004BE4 File Offset: 0x00002DE4
		public unsafe UploadHandler uploadHandler
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 652911, RefRangeEnd = 652991, XrefRangeStart = 652911, XrefRangeEnd = 652991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_uploadHandler_Public_get_UploadHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UploadHandler>(intPtr3) : null;
			}
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 1164857, RefRangeEnd = 1164879, XrefRangeStart = 1164838, XrefRangeEnd = 1164857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_uploadHandler_Public_set_Void_UploadHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004C40 File Offset: 0x00002E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164879, XrefRangeEnd = 1164881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest.UnityWebRequestError SetDownloadHandler(DownloadHandler dh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dh);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_SetDownloadHandler_Private_UnityWebRequestError_DownloadHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00004CA8 File Offset: 0x00002EA8
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00004D00 File Offset: 0x00002F00
		public unsafe DownloadHandler downloadHandler
		{
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 635087, RefRangeEnd = 635193, XrefRangeStart = 635087, XrefRangeEnd = 635193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_downloadHandler_Public_get_DownloadHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DownloadHandler>(intPtr3) : null;
			}
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 1164900, RefRangeEnd = 1164922, XrefRangeStart = 1164881, XrefRangeEnd = 1164900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_downloadHandler_Public_set_Void_DownloadHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004D5C File Offset: 0x00002F5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164922, XrefRangeEnd = 1164924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest.UnityWebRequestError SetCertificateHandler(CertificateHandler ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ch);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_SetCertificateHandler_Private_UnityWebRequestError_CertificateHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00004DC4 File Offset: 0x00002FC4
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00004E1C File Offset: 0x0000301C
		public unsafe CertificateHandler certificateHandler
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 661828, RefRangeEnd = 661850, XrefRangeStart = 661828, XrefRangeEnd = 661850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_get_certificateHandler_Public_get_CertificateHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CertificateHandler>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1164943, RefRangeEnd = 1164944, XrefRangeStart = 1164924, XrefRangeEnd = 1164943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_certificateHandler_Public_set_Void_CertificateHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004E78 File Offset: 0x00003078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1164944, XrefRangeEnd = 1164946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityWebRequest.UnityWebRequestError SetTimeoutMsec(int timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_SetTimeoutMsec_Private_UnityWebRequestError_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00005E38 File Offset: 0x00004038
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00004EDC File Offset: 0x000030DC
		public unsafe int timeout
		{
			get
			{
				return this.GetTimeoutMsec() / 1000;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1164954, RefRangeEnd = 1164955, XrefRangeStart = 1164946, XrefRangeEnd = 1164954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_set_timeout_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004F30 File Offset: 0x00003130
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 1164973, RefRangeEnd = 1165000, XrefRangeStart = 1164955, XrefRangeEnd = 1164973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityWebRequest Get(string uri)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_Get_Public_Static_UnityWebRequest_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr3) : null;
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004F90 File Offset: 0x00003190
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1165011, RefRangeEnd = 1165012, XrefRangeStart = 1165000, XrefRangeEnd = 1165011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityWebRequest Post(string uri, WWWForm formData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_Post_Public_Static_UnityWebRequest_String_WWWForm_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr3) : null;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005008 File Offset: 0x00003208
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1165076, RefRangeEnd = 1165077, XrefRangeStart = 1165012, XrefRangeEnd = 1165076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupPost(UnityWebRequest request, WWWForm formData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequest.NativeMethodInfoPtr_SetupPost_Private_Static_Void_UnityWebRequest_WWWForm_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000506C File Offset: 0x0000326C
		// Note: this type is marked as 'beforefieldinit'.
		static UnityWebRequest()
		{
			Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityWebRequestModule.dll", "UnityEngine.Networking", "UnityWebRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr);
			UnityWebRequest.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "m_Ptr");
			UnityWebRequest.NativeFieldInfoPtr_m_DownloadHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "m_DownloadHandler");
			UnityWebRequest.NativeFieldInfoPtr_m_UploadHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "m_UploadHandler");
			UnityWebRequest.NativeFieldInfoPtr_m_CertificateHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "m_CertificateHandler");
			UnityWebRequest.NativeFieldInfoPtr_m_Uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "m_Uri");
			UnityWebRequest.NativeFieldInfoPtr_kHttpVerbGET = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "kHttpVerbGET");
			UnityWebRequest.NativeFieldInfoPtr_kHttpVerbHEAD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "kHttpVerbHEAD");
			UnityWebRequest.NativeFieldInfoPtr_kHttpVerbPOST = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "kHttpVerbPOST");
			UnityWebRequest.NativeFieldInfoPtr_kHttpVerbPUT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "kHttpVerbPUT");
			UnityWebRequest.NativeFieldInfoPtr_kHttpVerbCREATE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "kHttpVerbCREATE");
			UnityWebRequest.NativeFieldInfoPtr_kHttpVerbDELETE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "kHttpVerbDELETE");
			UnityWebRequest.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "<disposeCertificateHandlerOnDispose>k__BackingField");
			UnityWebRequest.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "<disposeDownloadHandlerOnDispose>k__BackingField");
			UnityWebRequest.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, "<disposeUploadHandlerOnDispose>k__BackingField");
			UnityWebRequest.NativeMethodInfoPtr_GetWebErrorString_Private_Static_String_UnityWebRequestError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663324);
			UnityWebRequest.NativeMethodInfoPtr_GetHTTPStatusString_Internal_Static_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663325);
			UnityWebRequest.NativeMethodInfoPtr_get_disposeCertificateHandlerOnDispose_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663326);
			UnityWebRequest.NativeMethodInfoPtr_set_disposeCertificateHandlerOnDispose_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663327);
			UnityWebRequest.NativeMethodInfoPtr_get_disposeDownloadHandlerOnDispose_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663328);
			UnityWebRequest.NativeMethodInfoPtr_set_disposeDownloadHandlerOnDispose_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663329);
			UnityWebRequest.NativeMethodInfoPtr_get_disposeUploadHandlerOnDispose_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663330);
			UnityWebRequest.NativeMethodInfoPtr_set_disposeUploadHandlerOnDispose_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663331);
			UnityWebRequest.NativeMethodInfoPtr_Create_Internal_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663332);
			UnityWebRequest.NativeMethodInfoPtr_Release_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663333);
			UnityWebRequest.NativeMethodInfoPtr_InternalDestroy_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663334);
			UnityWebRequest.NativeMethodInfoPtr_InternalSetDefaults_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663335);
			UnityWebRequest.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663336);
			UnityWebRequest.NativeMethodInfoPtr__ctor_Public_Void_Uri_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663337);
			UnityWebRequest.NativeMethodInfoPtr__ctor_Public_Void_String_String_DownloadHandler_UploadHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663338);
			UnityWebRequest.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663339);
			UnityWebRequest.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663340);
			UnityWebRequest.NativeMethodInfoPtr_DisposeHandlers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663341);
			UnityWebRequest.NativeMethodInfoPtr_BeginWebRequest_Internal_UnityWebRequestAsyncOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663342);
			UnityWebRequest.NativeMethodInfoPtr_Send_Public_AsyncOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663343);
			UnityWebRequest.NativeMethodInfoPtr_SendWebRequest_Public_UnityWebRequestAsyncOperation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663344);
			UnityWebRequest.NativeMethodInfoPtr_Abort_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663345);
			UnityWebRequest.NativeMethodInfoPtr_SetMethod_Private_UnityWebRequestError_UnityWebRequestMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663346);
			UnityWebRequest.NativeMethodInfoPtr_InternalSetMethod_Internal_Void_UnityWebRequestMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663347);
			UnityWebRequest.NativeMethodInfoPtr_SetCustomMethod_Private_UnityWebRequestError_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663348);
			UnityWebRequest.NativeMethodInfoPtr_InternalSetCustomMethod_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663349);
			UnityWebRequest.NativeMethodInfoPtr_set_method_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663350);
			UnityWebRequest.NativeMethodInfoPtr_GetError_Private_UnityWebRequestError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663351);
			UnityWebRequest.NativeMethodInfoPtr_get_error_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663352);
			UnityWebRequest.NativeMethodInfoPtr_set_use100Continue_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663353);
			UnityWebRequest.NativeMethodInfoPtr_set_useHttpContinue_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663354);
			UnityWebRequest.NativeMethodInfoPtr_get_url_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663355);
			UnityWebRequest.NativeMethodInfoPtr_set_url_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663356);
			UnityWebRequest.NativeMethodInfoPtr_set_uri_Public_set_Void_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663357);
			UnityWebRequest.NativeMethodInfoPtr_GetUrl_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663358);
			UnityWebRequest.NativeMethodInfoPtr_SetUrl_Private_UnityWebRequestError_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663359);
			UnityWebRequest.NativeMethodInfoPtr_InternalSetUrl_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663360);
			UnityWebRequest.NativeMethodInfoPtr_get_responseCode_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663361);
			UnityWebRequest.NativeMethodInfoPtr_GetUploadProgress_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663362);
			UnityWebRequest.NativeMethodInfoPtr_IsExecuting_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663363);
			UnityWebRequest.NativeMethodInfoPtr_get_uploadProgress_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663364);
			UnityWebRequest.NativeMethodInfoPtr_get_isModifiable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663365);
			UnityWebRequest.NativeMethodInfoPtr_get_isDone_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663366);
			UnityWebRequest.NativeMethodInfoPtr_get_isNetworkError_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663367);
			UnityWebRequest.NativeMethodInfoPtr_get_isHttpError_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663368);
			UnityWebRequest.NativeMethodInfoPtr_get_result_Public_get_Result_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663369);
			UnityWebRequest.NativeMethodInfoPtr_GetDownloadProgress_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663370);
			UnityWebRequest.NativeMethodInfoPtr_get_downloadProgress_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663371);
			UnityWebRequest.NativeMethodInfoPtr_get_downloadedBytes_Public_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663372);
			UnityWebRequest.NativeMethodInfoPtr_InternalSetRequestHeader_Internal_UnityWebRequestError_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663373);
			UnityWebRequest.NativeMethodInfoPtr_SetRequestHeader_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663374);
			UnityWebRequest.NativeMethodInfoPtr_GetResponseHeader_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663375);
			UnityWebRequest.NativeMethodInfoPtr_GetResponseHeaderKeys_Internal_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663376);
			UnityWebRequest.NativeMethodInfoPtr_GetResponseHeaders_Public_Dictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663377);
			UnityWebRequest.NativeMethodInfoPtr_SetUploadHandler_Private_UnityWebRequestError_UploadHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663378);
			UnityWebRequest.NativeMethodInfoPtr_get_uploadHandler_Public_get_UploadHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663379);
			UnityWebRequest.NativeMethodInfoPtr_set_uploadHandler_Public_set_Void_UploadHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663380);
			UnityWebRequest.NativeMethodInfoPtr_SetDownloadHandler_Private_UnityWebRequestError_DownloadHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663381);
			UnityWebRequest.NativeMethodInfoPtr_get_downloadHandler_Public_get_DownloadHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663382);
			UnityWebRequest.NativeMethodInfoPtr_set_downloadHandler_Public_set_Void_DownloadHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663383);
			UnityWebRequest.NativeMethodInfoPtr_SetCertificateHandler_Private_UnityWebRequestError_CertificateHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663384);
			UnityWebRequest.NativeMethodInfoPtr_get_certificateHandler_Public_get_CertificateHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663385);
			UnityWebRequest.NativeMethodInfoPtr_set_certificateHandler_Public_set_Void_CertificateHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663386);
			UnityWebRequest.NativeMethodInfoPtr_SetTimeoutMsec_Private_UnityWebRequestError_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663387);
			UnityWebRequest.NativeMethodInfoPtr_set_timeout_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663388);
			UnityWebRequest.NativeMethodInfoPtr_Get_Public_Static_UnityWebRequest_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663389);
			UnityWebRequest.NativeMethodInfoPtr_Post_Public_Static_UnityWebRequest_String_WWWForm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663390);
			UnityWebRequest.NativeMethodInfoPtr_SetupPost_Private_Static_Void_UnityWebRequest_WWWForm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequest>.NativeClassPtr, 100663391);
			UnityWebRequest.ClearCookieCacheDelegateField = IL2CPP.ResolveICall<UnityWebRequest.ClearCookieCacheDelegate>("UnityEngine.Networking.UnityWebRequest::ClearCookieCache");
			UnityWebRequest.GetMethodDelegateField = IL2CPP.ResolveICall<UnityWebRequest.GetMethodDelegate>("UnityEngine.Networking.UnityWebRequest::GetMethod");
			UnityWebRequest.GetCustomMethodDelegateField = IL2CPP.ResolveICall<UnityWebRequest.GetCustomMethodDelegate>("UnityEngine.Networking.UnityWebRequest::GetCustomMethod");
			UnityWebRequest.get_use100ContinueDelegateField = IL2CPP.ResolveICall<UnityWebRequest.get_use100ContinueDelegate>("UnityEngine.Networking.UnityWebRequest::get_use100Continue");
			UnityWebRequest.get_uploadedBytesDelegateField = IL2CPP.ResolveICall<UnityWebRequest.get_uploadedBytesDelegate>("UnityEngine.Networking.UnityWebRequest::get_uploadedBytes");
			UnityWebRequest.GetRedirectLimitDelegateField = IL2CPP.ResolveICall<UnityWebRequest.GetRedirectLimitDelegate>("UnityEngine.Networking.UnityWebRequest::GetRedirectLimit");
			UnityWebRequest.SetRedirectLimitFromScriptingDelegateField = IL2CPP.ResolveICall<UnityWebRequest.SetRedirectLimitFromScriptingDelegate>("UnityEngine.Networking.UnityWebRequest::SetRedirectLimitFromScripting");
			UnityWebRequest.GetChunkedDelegateField = IL2CPP.ResolveICall<UnityWebRequest.GetChunkedDelegate>("UnityEngine.Networking.UnityWebRequest::GetChunked");
			UnityWebRequest.SetChunkedDelegateField = IL2CPP.ResolveICall<UnityWebRequest.SetChunkedDelegate>("UnityEngine.Networking.UnityWebRequest::SetChunked");
			UnityWebRequest.GetRequestHeaderDelegateField = IL2CPP.ResolveICall<UnityWebRequest.GetRequestHeaderDelegate>("UnityEngine.Networking.UnityWebRequest::GetRequestHeader");
			UnityWebRequest.GetTimeoutMsecDelegateField = IL2CPP.ResolveICall<UnityWebRequest.GetTimeoutMsecDelegate>("UnityEngine.Networking.UnityWebRequest::GetTimeoutMsec");
			UnityWebRequest.GetSuppressErrorsToConsoleDelegateField = IL2CPP.ResolveICall<UnityWebRequest.GetSuppressErrorsToConsoleDelegate>("UnityEngine.Networking.UnityWebRequest::GetSuppressErrorsToConsole");
			UnityWebRequest.SetSuppressErrorsToConsoleDelegateField = IL2CPP.ResolveICall<UnityWebRequest.SetSuppressErrorsToConsoleDelegate>("UnityEngine.Networking.UnityWebRequest::SetSuppressErrorsToConsole");
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002290 File Offset: 0x00000490
		public UnityWebRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000057C8 File Offset: 0x000039C8
		// (set) Token: 0x060000AE RID: 174 RVA: 0x000057F0 File Offset: 0x000039F0
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00005814 File Offset: 0x00003A14
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00005848 File Offset: 0x00003A48
		public unsafe DownloadHandler m_DownloadHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_m_DownloadHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DownloadHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_m_DownloadHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00005870 File Offset: 0x00003A70
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x000058A4 File Offset: 0x00003AA4
		public unsafe UploadHandler m_UploadHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_m_UploadHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UploadHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_m_UploadHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x000058CC File Offset: 0x00003ACC
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00005900 File Offset: 0x00003B00
		public unsafe CertificateHandler m_CertificateHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_m_CertificateHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CertificateHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_m_CertificateHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00005928 File Offset: 0x00003B28
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x0000595C File Offset: 0x00003B5C
		public unsafe Uri m_Uri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_m_Uri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_m_Uri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00005984 File Offset: 0x00003B84
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000059A4 File Offset: 0x00003BA4
		public unsafe static string kHttpVerbGET
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbGET, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbGET, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000059BC File Offset: 0x00003BBC
		// (set) Token: 0x060000BA RID: 186 RVA: 0x000059DC File Offset: 0x00003BDC
		public unsafe static string kHttpVerbHEAD
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbHEAD, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbHEAD, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000059F4 File Offset: 0x00003BF4
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00005A14 File Offset: 0x00003C14
		public unsafe static string kHttpVerbPOST
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbPOST, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbPOST, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00005A2C File Offset: 0x00003C2C
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00005A4C File Offset: 0x00003C4C
		public unsafe static string kHttpVerbPUT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbPUT, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbPUT, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00005A64 File Offset: 0x00003C64
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00005A84 File Offset: 0x00003C84
		public unsafe static string kHttpVerbCREATE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbCREATE, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbCREATE, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005A9C File Offset: 0x00003C9C
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00005ABC File Offset: 0x00003CBC
		public unsafe static string kHttpVerbDELETE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbDELETE, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityWebRequest.NativeFieldInfoPtr_kHttpVerbDELETE, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00005AD4 File Offset: 0x00003CD4
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00005AFC File Offset: 0x00003CFC
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00005B20 File Offset: 0x00003D20
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00005B48 File Offset: 0x00003D48
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00005B6C File Offset: 0x00003D6C
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00005B94 File Offset: 0x00003D94
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityWebRequest.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00005BB5 File Offset: 0x00003DB5
		public static void ClearCookieCache()
		{
			UnityWebRequest.ClearCookieCache(null, null);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00005BC0 File Offset: 0x00003DC0
		public static void ClearCookieCache(Uri uri)
		{
			bool flag = uri == null;
			if (flag)
			{
				UnityWebRequest.ClearCookieCache(null, null);
			}
			else
			{
				string host = uri.Host;
				string text = uri.AbsolutePath;
				bool flag2 = text == "/";
				if (flag2)
				{
					text = null;
				}
				UnityWebRequest.ClearCookieCache(host, text);
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00005C0C File Offset: 0x00003E0C
		public static void ClearCookieCache(string domain, string path)
		{
			UnityWebRequest.ClearCookieCacheDelegateField(IL2CPP.ManagedStringToIl2Cpp(domain), IL2CPP.ManagedStringToIl2Cpp(path));
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00005C2A File Offset: 0x00003E2A
		public UnityWebRequest.UnityWebRequestMethod GetMethod()
		{
			return UnityWebRequest.GetMethodDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00005C3C File Offset: 0x00003E3C
		public string GetCustomMethod()
		{
			IntPtr intPtr = UnityWebRequest.GetCustomMethodDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005D0D File Offset: 0x00003F0D
		public ulong uploadedBytes
		{
			get
			{
				return UnityWebRequest.get_uploadedBytesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00005D1F File Offset: 0x00003F1F
		public int GetRedirectLimit()
		{
			return UnityWebRequest.GetRedirectLimitDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00005D31 File Offset: 0x00003F31
		public void SetRedirectLimitFromScripting(int limit)
		{
			UnityWebRequest.SetRedirectLimitFromScriptingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), limit);
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005D48 File Offset: 0x00003F48
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00005D60 File Offset: 0x00003F60
		public int redirectLimit
		{
			get
			{
				return this.GetRedirectLimit();
			}
			set
			{
				this.SetRedirectLimitFromScripting(value);
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00005D6B File Offset: 0x00003F6B
		public bool GetChunked()
		{
			return UnityWebRequest.GetChunkedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00005D7D File Offset: 0x00003F7D
		public UnityWebRequest.UnityWebRequestError SetChunked(bool chunked)
		{
			return UnityWebRequest.SetChunkedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), chunked);
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00005D94 File Offset: 0x00003F94
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00005DAC File Offset: 0x00003FAC
		public bool chunkedTransfer
		{
			get
			{
				return this.GetChunked();
			}
			set
			{
				bool flag = !this.isModifiable;
				if (flag)
				{
					throw new InvalidOperationException("UnityWebRequest has already been sent and its chunked transfer encoding setting cannot be altered");
				}
				UnityWebRequest.UnityWebRequestError unityWebRequestError = this.SetChunked(value);
				bool flag2 = unityWebRequestError > UnityWebRequest.UnityWebRequestError.OK;
				if (flag2)
				{
					throw new InvalidOperationException(UnityWebRequest.GetWebErrorString(unityWebRequestError));
				}
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005DF0 File Offset: 0x00003FF0
		public string GetRequestHeader(string name)
		{
			IntPtr intPtr = UnityWebRequest.GetRequestHeaderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005E23 File Offset: 0x00004023
		public int GetTimeoutMsec()
		{
			return UnityWebRequest.GetTimeoutMsecDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005E56 File Offset: 0x00004056
		public bool GetSuppressErrorsToConsole()
		{
			return UnityWebRequest.GetSuppressErrorsToConsoleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005E68 File Offset: 0x00004068
		public UnityWebRequest.UnityWebRequestError SetSuppressErrorsToConsole(bool suppress)
		{
			return UnityWebRequest.SetSuppressErrorsToConsoleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), suppress);
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00005E80 File Offset: 0x00004080
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00005E98 File Offset: 0x00004098
		public bool suppressErrorsToConsole
		{
			get
			{
				return this.GetSuppressErrorsToConsole();
			}
			set
			{
				bool flag = !this.isModifiable;
				if (flag)
				{
					throw new InvalidOperationException("UnityWebRequest has already been sent; cannot modify the timeout");
				}
				UnityWebRequest.UnityWebRequestError unityWebRequestError = this.SetSuppressErrorsToConsole(value);
				bool flag2 = unityWebRequestError > UnityWebRequest.UnityWebRequestError.OK;
				if (flag2)
				{
					throw new InvalidOperationException(UnityWebRequest.GetWebErrorString(unityWebRequestError));
				}
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005EDC File Offset: 0x000040DC
		public static UnityWebRequest Get(Uri uri)
		{
			return new UnityWebRequest(uri, "GET", new DownloadHandlerBuffer(), null);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00005F04 File Offset: 0x00004104
		public static UnityWebRequest Delete(string uri)
		{
			return new UnityWebRequest(uri, "DELETE");
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00005F24 File Offset: 0x00004124
		public static UnityWebRequest Delete(Uri uri)
		{
			return new UnityWebRequest(uri, "DELETE");
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005F44 File Offset: 0x00004144
		public static UnityWebRequest Head(string uri)
		{
			return new UnityWebRequest(uri, "HEAD");
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005F64 File Offset: 0x00004164
		public static UnityWebRequest Head(Uri uri)
		{
			return new UnityWebRequest(uri, "HEAD");
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00005F83 File Offset: 0x00004183
		public static UnityWebRequest GetTexture(string uri)
		{
			throw new NotSupportedException("UnityWebRequest.GetTexture is obsolete. Use UnityWebRequestTexture.GetTexture instead.");
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00005F83 File Offset: 0x00004183
		public static UnityWebRequest GetTexture(string uri, bool nonReadable)
		{
			throw new NotSupportedException("UnityWebRequest.GetTexture is obsolete. Use UnityWebRequestTexture.GetTexture instead.");
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00005F90 File Offset: 0x00004190
		public static UnityWebRequest GetAudioClip(string uri, AudioType audioType)
		{
			return null;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005FA4 File Offset: 0x000041A4
		public static UnityWebRequest GetAssetBundle(string uri)
		{
			return null;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00005FB8 File Offset: 0x000041B8
		public static UnityWebRequest GetAssetBundle(string uri, uint crc)
		{
			return null;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00005FCC File Offset: 0x000041CC
		public static UnityWebRequest GetAssetBundle(string uri, uint version, uint crc)
		{
			return null;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005FE0 File Offset: 0x000041E0
		public static UnityWebRequest GetAssetBundle(string uri, Hash128 hash, uint crc)
		{
			return null;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00005FF4 File Offset: 0x000041F4
		public static UnityWebRequest Put(string uri, Il2CppStructArray<byte> bodyData)
		{
			return new UnityWebRequest(uri, "PUT", new DownloadHandlerBuffer(), new UploadHandlerRaw(bodyData));
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006020 File Offset: 0x00004220
		public static UnityWebRequest Put(Uri uri, Il2CppStructArray<byte> bodyData)
		{
			return new UnityWebRequest(uri, "PUT", new DownloadHandlerBuffer(), new UploadHandlerRaw(bodyData));
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000604C File Offset: 0x0000424C
		public static UnityWebRequest Put(string uri, string bodyData)
		{
			return new UnityWebRequest(uri, "PUT", new DownloadHandlerBuffer(), new UploadHandlerRaw(Encoding.UTF8.GetBytes(bodyData)));
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00006080 File Offset: 0x00004280
		public static UnityWebRequest Put(Uri uri, string bodyData)
		{
			return new UnityWebRequest(uri, "PUT", new DownloadHandlerBuffer(), new UploadHandlerRaw(Encoding.UTF8.GetBytes(bodyData)));
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000060B4 File Offset: 0x000042B4
		public static UnityWebRequest Post(string uri, string postData)
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(uri, "POST");
			UnityWebRequest.SetupPost(unityWebRequest, postData);
			return unityWebRequest;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000060DC File Offset: 0x000042DC
		public static UnityWebRequest Post(Uri uri, string postData)
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(uri, "POST");
			UnityWebRequest.SetupPost(unityWebRequest, postData);
			return unityWebRequest;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00006104 File Offset: 0x00004304
		public static void SetupPost(UnityWebRequest request, string postData)
		{
			request.downloadHandler = new DownloadHandlerBuffer();
			bool flag = string.IsNullOrEmpty(postData);
			if (!flag)
			{
				string text = WWWTranscoder.DataEncode(postData, Encoding.UTF8);
				Il2CppStructArray<byte> bytes = Encoding.UTF8.GetBytes(text);
				request.uploadHandler = new UploadHandlerRaw(bytes);
				request.uploadHandler.contentType = "application/x-www-form-urlencoded";
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00006164 File Offset: 0x00004364
		public static UnityWebRequest Post(Uri uri, WWWForm formData)
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(uri, "POST");
			UnityWebRequest.SetupPost(unityWebRequest, formData);
			return unityWebRequest;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000618C File Offset: 0x0000438C
		public static UnityWebRequest Post(string uri, List<IMultipartFormSection> multipartFormSections)
		{
			Il2CppStructArray<byte> il2CppStructArray = UnityWebRequest.GenerateBoundary();
			return UnityWebRequest.Post(uri, multipartFormSections, il2CppStructArray);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000061AC File Offset: 0x000043AC
		public static UnityWebRequest Post(Uri uri, List<IMultipartFormSection> multipartFormSections)
		{
			Il2CppStructArray<byte> il2CppStructArray = UnityWebRequest.GenerateBoundary();
			return UnityWebRequest.Post(uri, multipartFormSections, il2CppStructArray);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000061CC File Offset: 0x000043CC
		public static UnityWebRequest Post(string uri, List<IMultipartFormSection> multipartFormSections, Il2CppStructArray<byte> boundary)
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(uri, "POST");
			UnityWebRequest.SetupPost(unityWebRequest, multipartFormSections, boundary);
			return unityWebRequest;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000061F4 File Offset: 0x000043F4
		public static UnityWebRequest Post(Uri uri, List<IMultipartFormSection> multipartFormSections, Il2CppStructArray<byte> boundary)
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(uri, "POST");
			UnityWebRequest.SetupPost(unityWebRequest, multipartFormSections, boundary);
			return unityWebRequest;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000621C File Offset: 0x0000441C
		public static void SetupPost(UnityWebRequest request, List<IMultipartFormSection> multipartFormSections, Il2CppStructArray<byte> boundary)
		{
			request.downloadHandler = new DownloadHandlerBuffer();
			Il2CppStructArray<byte> il2CppStructArray = null;
			bool flag = multipartFormSections != null && multipartFormSections.Count != 0;
			if (flag)
			{
				il2CppStructArray = UnityWebRequest.SerializeFormSections(multipartFormSections, boundary);
			}
			bool flag2 = il2CppStructArray == null;
			if (!flag2)
			{
				request.uploadHandler = new UploadHandlerRaw(il2CppStructArray)
				{
					contentType = "multipart/form-data; boundary=" + Encoding.UTF8.GetString(boundary, 0, boundary.Length)
				};
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000628C File Offset: 0x0000448C
		public static UnityWebRequest Post(string uri, Dictionary<string, string> formFields)
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(uri, "POST");
			UnityWebRequest.SetupPost(unityWebRequest, formFields);
			return unityWebRequest;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000062B4 File Offset: 0x000044B4
		public static UnityWebRequest Post(Uri uri, Dictionary<string, string> formFields)
		{
			UnityWebRequest unityWebRequest = new UnityWebRequest(uri, "POST");
			UnityWebRequest.SetupPost(unityWebRequest, formFields);
			return unityWebRequest;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000062DC File Offset: 0x000044DC
		public static void SetupPost(UnityWebRequest request, Dictionary<string, string> formFields)
		{
			request.downloadHandler = new DownloadHandlerBuffer();
			Il2CppStructArray<byte> il2CppStructArray = null;
			bool flag = formFields != null && formFields.Count != 0;
			if (flag)
			{
				il2CppStructArray = UnityWebRequest.SerializeSimpleForm(formFields);
			}
			bool flag2 = il2CppStructArray == null;
			if (!flag2)
			{
				request.uploadHandler = new UploadHandlerRaw(il2CppStructArray)
				{
					contentType = "application/x-www-form-urlencoded"
				};
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00006338 File Offset: 0x00004538
		public static string EscapeURL(string s)
		{
			return UnityWebRequest.EscapeURL(s, Encoding.UTF8);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00006358 File Offset: 0x00004558
		public static string EscapeURL(string s, Encoding e)
		{
			bool flag = s == null;
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				bool flag2 = s == "";
				if (flag2)
				{
					text = "";
				}
				else
				{
					bool flag3 = e == null;
					if (flag3)
					{
						text = null;
					}
					else
					{
						Il2CppStructArray<byte> bytes = e.GetBytes(s);
						Il2CppStructArray<byte> il2CppStructArray = WWWTranscoder.URLEncode(bytes);
						text = e.GetString(il2CppStructArray);
					}
				}
			}
			return text;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000063B4 File Offset: 0x000045B4
		public static string UnEscapeURL(string s)
		{
			return UnityWebRequest.UnEscapeURL(s, Encoding.UTF8);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000063D4 File Offset: 0x000045D4
		public static string UnEscapeURL(string s, Encoding e)
		{
			bool flag = s == null;
			string text;
			if (flag)
			{
				text = null;
			}
			else
			{
				bool flag2 = s.IndexOf('%') == -1 && s.IndexOf('+') == -1;
				if (flag2)
				{
					text = s;
				}
				else
				{
					Il2CppStructArray<byte> bytes = e.GetBytes(s);
					Il2CppStructArray<byte> il2CppStructArray = WWWTranscoder.URLDecode(bytes);
					text = e.GetString(il2CppStructArray);
				}
			}
			return text;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00002B26 File Offset: 0x00000D26
		public static Il2CppStructArray<byte> SerializeFormSections(List<IMultipartFormSection> multipartFormSections, Il2CppStructArray<byte> boundary)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000642C File Offset: 0x0000462C
		public static Il2CppStructArray<byte> GenerateBoundary()
		{
			Il2CppStructArray<byte> il2CppStructArray = new byte[40];
			for (int i = 0; i < 40; i++)
			{
				int num = Random.Range(48, 110);
				bool flag = num > 57;
				if (flag)
				{
					num += 7;
				}
				bool flag2 = num > 90;
				if (flag2)
				{
					num += 6;
				}
				il2CppStructArray[i] = (byte)num;
			}
			return il2CppStructArray;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00002B26 File Offset: 0x00000D26
		public static Il2CppStructArray<byte> SerializeSimpleForm(Dictionary<string, string> formFields)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeFieldInfoPtr_m_DownloadHandler;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeFieldInfoPtr_m_UploadHandler;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeFieldInfoPtr_m_CertificateHandler;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeFieldInfoPtr_m_Uri;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeFieldInfoPtr_kHttpVerbGET;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeFieldInfoPtr_kHttpVerbHEAD;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeFieldInfoPtr_kHttpVerbPOST;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeFieldInfoPtr_kHttpVerbPUT;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr_kHttpVerbCREATE;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr_kHttpVerbDELETE;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_GetWebErrorString_Private_Static_String_UnityWebRequestError_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_GetHTTPStatusString_Internal_Static_String_Int64_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_get_disposeCertificateHandlerOnDispose_Public_get_Boolean_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_set_disposeCertificateHandlerOnDispose_Public_set_Void_Boolean_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_get_disposeDownloadHandlerOnDispose_Public_get_Boolean_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_set_disposeDownloadHandlerOnDispose_Public_set_Void_Boolean_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_get_disposeUploadHandlerOnDispose_Public_get_Boolean_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_set_disposeUploadHandlerOnDispose_Public_set_Void_Boolean_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_IntPtr_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_Release_Private_Void_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_InternalDestroy_Internal_Void_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetDefaults_Private_Void_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Uri_String_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_DownloadHandler_UploadHandler_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_DisposeHandlers_Private_Void_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_BeginWebRequest_Internal_UnityWebRequestAsyncOperation_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_Send_Public_AsyncOperation_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_SendWebRequest_Public_UnityWebRequestAsyncOperation_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_Abort_Public_Void_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_SetMethod_Private_UnityWebRequestError_UnityWebRequestMethod_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetMethod_Internal_Void_UnityWebRequestMethod_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_SetCustomMethod_Private_UnityWebRequestError_String_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetCustomMethod_Internal_Void_String_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_set_method_Public_set_Void_String_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_GetError_Private_UnityWebRequestError_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_get_error_Public_get_String_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_set_use100Continue_Private_set_Void_Boolean_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_set_useHttpContinue_Public_set_Void_Boolean_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_get_url_Public_get_String_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_set_url_Public_set_Void_String_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_set_uri_Public_set_Void_Uri_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_GetUrl_Private_String_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_SetUrl_Private_UnityWebRequestError_String_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetUrl_Private_Void_String_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_get_responseCode_Public_get_Int64_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_GetUploadProgress_Private_Single_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_IsExecuting_Private_Boolean_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_get_uploadProgress_Public_get_Single_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_get_isModifiable_Public_get_Boolean_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_get_isDone_Public_get_Boolean_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_get_isNetworkError_Public_get_Boolean_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_get_isHttpError_Public_get_Boolean_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_get_result_Public_get_Result_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_GetDownloadProgress_Private_Single_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_get_downloadProgress_Public_get_Single_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_get_downloadedBytes_Public_get_UInt64_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetRequestHeader_Internal_UnityWebRequestError_String_String_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_SetRequestHeader_Public_Void_String_String_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_GetResponseHeader_Public_String_String_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_GetResponseHeaderKeys_Internal_Il2CppStringArray_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_GetResponseHeaders_Public_Dictionary_2_String_String_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_SetUploadHandler_Private_UnityWebRequestError_UploadHandler_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_get_uploadHandler_Public_get_UploadHandler_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_set_uploadHandler_Public_set_Void_UploadHandler_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_SetDownloadHandler_Private_UnityWebRequestError_DownloadHandler_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_get_downloadHandler_Public_get_DownloadHandler_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_set_downloadHandler_Public_set_Void_DownloadHandler_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_SetCertificateHandler_Private_UnityWebRequestError_CertificateHandler_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_get_certificateHandler_Public_get_CertificateHandler_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_set_certificateHandler_Public_set_Void_CertificateHandler_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_SetTimeoutMsec_Private_UnityWebRequestError_Int32_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_set_timeout_Public_set_Void_Int32_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_UnityWebRequest_String_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_Post_Public_Static_UnityWebRequest_String_WWWForm_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_SetupPost_Private_Static_Void_UnityWebRequest_WWWForm_0;

		// Token: 0x04000084 RID: 132
		private static readonly UnityWebRequest.ClearCookieCacheDelegate ClearCookieCacheDelegateField;

		// Token: 0x04000085 RID: 133
		private static readonly UnityWebRequest.GetMethodDelegate GetMethodDelegateField;

		// Token: 0x04000086 RID: 134
		private static readonly UnityWebRequest.GetCustomMethodDelegate GetCustomMethodDelegateField;

		// Token: 0x04000087 RID: 135
		private static readonly UnityWebRequest.get_use100ContinueDelegate get_use100ContinueDelegateField;

		// Token: 0x04000088 RID: 136
		private static readonly UnityWebRequest.get_uploadedBytesDelegate get_uploadedBytesDelegateField;

		// Token: 0x04000089 RID: 137
		private static readonly UnityWebRequest.GetRedirectLimitDelegate GetRedirectLimitDelegateField;

		// Token: 0x0400008A RID: 138
		private static readonly UnityWebRequest.SetRedirectLimitFromScriptingDelegate SetRedirectLimitFromScriptingDelegateField;

		// Token: 0x0400008B RID: 139
		private static readonly UnityWebRequest.GetChunkedDelegate GetChunkedDelegateField;

		// Token: 0x0400008C RID: 140
		private static readonly UnityWebRequest.SetChunkedDelegate SetChunkedDelegateField;

		// Token: 0x0400008D RID: 141
		private static readonly UnityWebRequest.GetRequestHeaderDelegate GetRequestHeaderDelegateField;

		// Token: 0x0400008E RID: 142
		private static readonly UnityWebRequest.GetTimeoutMsecDelegate GetTimeoutMsecDelegateField;

		// Token: 0x0400008F RID: 143
		private static readonly UnityWebRequest.GetSuppressErrorsToConsoleDelegate GetSuppressErrorsToConsoleDelegateField;

		// Token: 0x04000090 RID: 144
		private static readonly UnityWebRequest.SetSuppressErrorsToConsoleDelegate SetSuppressErrorsToConsoleDelegateField;

		// Token: 0x02000007 RID: 7
		public enum UnityWebRequestMethod
		{
			// Token: 0x04000092 RID: 146
			Get,
			// Token: 0x04000093 RID: 147
			Post,
			// Token: 0x04000094 RID: 148
			Put,
			// Token: 0x04000095 RID: 149
			Head,
			// Token: 0x04000096 RID: 150
			Custom
		}

		// Token: 0x02000008 RID: 8
		public enum UnityWebRequestError
		{
			// Token: 0x04000098 RID: 152
			OK,
			// Token: 0x04000099 RID: 153
			Unknown,
			// Token: 0x0400009A RID: 154
			SDKError,
			// Token: 0x0400009B RID: 155
			UnsupportedProtocol,
			// Token: 0x0400009C RID: 156
			MalformattedUrl,
			// Token: 0x0400009D RID: 157
			CannotResolveProxy,
			// Token: 0x0400009E RID: 158
			CannotResolveHost,
			// Token: 0x0400009F RID: 159
			CannotConnectToHost,
			// Token: 0x040000A0 RID: 160
			AccessDenied,
			// Token: 0x040000A1 RID: 161
			GenericHttpError,
			// Token: 0x040000A2 RID: 162
			WriteError,
			// Token: 0x040000A3 RID: 163
			ReadError,
			// Token: 0x040000A4 RID: 164
			OutOfMemory,
			// Token: 0x040000A5 RID: 165
			Timeout,
			// Token: 0x040000A6 RID: 166
			HTTPPostError,
			// Token: 0x040000A7 RID: 167
			SSLCannotConnect,
			// Token: 0x040000A8 RID: 168
			Aborted,
			// Token: 0x040000A9 RID: 169
			TooManyRedirects,
			// Token: 0x040000AA RID: 170
			ReceivedNoData,
			// Token: 0x040000AB RID: 171
			SSLNotSupported,
			// Token: 0x040000AC RID: 172
			FailedToSendData,
			// Token: 0x040000AD RID: 173
			FailedToReceiveData,
			// Token: 0x040000AE RID: 174
			SSLCertificateError,
			// Token: 0x040000AF RID: 175
			SSLCipherNotAvailable,
			// Token: 0x040000B0 RID: 176
			SSLCACertError,
			// Token: 0x040000B1 RID: 177
			UnrecognizedContentEncoding,
			// Token: 0x040000B2 RID: 178
			LoginFailed,
			// Token: 0x040000B3 RID: 179
			SSLShutdownFailed,
			// Token: 0x040000B4 RID: 180
			NoInternetConnection
		}

		// Token: 0x02000009 RID: 9
		public enum Result
		{
			// Token: 0x040000B6 RID: 182
			InProgress,
			// Token: 0x040000B7 RID: 183
			Success,
			// Token: 0x040000B8 RID: 184
			ConnectionError,
			// Token: 0x040000B9 RID: 185
			ProtocolError,
			// Token: 0x040000BA RID: 186
			DataProcessingError
		}

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000106 RID: 262
		private delegate void ClearCookieCacheDelegate(IntPtr domain, IntPtr path);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000108 RID: 264
		private delegate UnityWebRequest.UnityWebRequestMethod GetMethodDelegate(IntPtr @this);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x0600010A RID: 266
		private delegate IntPtr GetCustomMethodDelegate(IntPtr @this);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x0600010C RID: 268
		private delegate bool get_use100ContinueDelegate(IntPtr @this);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x0600010E RID: 270
		private delegate ulong get_uploadedBytesDelegate(IntPtr @this);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x06000110 RID: 272
		private delegate int GetRedirectLimitDelegate(IntPtr @this);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x06000112 RID: 274
		private delegate void SetRedirectLimitFromScriptingDelegate(IntPtr @this, int limit);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000114 RID: 276
		private delegate bool GetChunkedDelegate(IntPtr @this);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000116 RID: 278
		private delegate UnityWebRequest.UnityWebRequestError SetChunkedDelegate(IntPtr @this, bool chunked);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000118 RID: 280
		private delegate IntPtr GetRequestHeaderDelegate(IntPtr @this, IntPtr name);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x0600011A RID: 282
		private delegate int GetTimeoutMsecDelegate(IntPtr @this);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600011C RID: 284
		private delegate bool GetSuppressErrorsToConsoleDelegate(IntPtr @this);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x0600011E RID: 286
		private delegate UnityWebRequest.UnityWebRequestError SetSuppressErrorsToConsoleDelegate(IntPtr @this, bool suppress);
	}
}
