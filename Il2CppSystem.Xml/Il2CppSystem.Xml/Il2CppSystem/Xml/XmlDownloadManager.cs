using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.IO;
using Il2CppSystem.Net;
using Il2CppSystem.Net.Cache;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000C9 RID: 201
	public class XmlDownloadManager : Object
	{
		// Token: 0x060012FB RID: 4859 RVA: 0x0006BDAC File Offset: 0x00069FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 512148, XrefRangeEnd = 512154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Stream GetStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(credentials);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(proxy);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachePolicy);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDownloadManager.NativeMethodInfoPtr_GetStream_Internal_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0006BE64 File Offset: 0x0006A064
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 512186, RefRangeEnd = 512188, XrefRangeStart = 512154, XrefRangeEnd = 512186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Stream GetNonFileStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(credentials);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(proxy);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachePolicy);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDownloadManager.NativeMethodInfoPtr_GetNonFileStream_Private_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0006BF1C File Offset: 0x0006A11C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 512194, RefRangeEnd = 512196, XrefRangeStart = 512188, XrefRangeEnd = 512194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(string host)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(host);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDownloadManager.NativeMethodInfoPtr_Remove_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x0006BF78 File Offset: 0x0006A178
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 512227, RefRangeEnd = 512228, XrefRangeStart = 512196, XrefRangeEnd = 512227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Stream> GetStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(credentials);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(proxy);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachePolicy);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDownloadManager.NativeMethodInfoPtr_GetStreamAsync_Internal_Task_1_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x0006C030 File Offset: 0x0006A230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 512228, XrefRangeEnd = 512246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Stream> GetNonFileStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(credentials);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(proxy);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachePolicy);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDownloadManager.NativeMethodInfoPtr_GetNonFileStreamAsync_Private_Task_1_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Stream>>(intPtr3) : null;
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x0006C0E8 File Offset: 0x0006A2E8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlDownloadManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDownloadManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x0006C134 File Offset: 0x0006A334
		// Note: this type is marked as 'beforefieldinit'.
		static XmlDownloadManager()
		{
			Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlDownloadManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr);
			XmlDownloadManager.NativeFieldInfoPtr_connections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr, "connections");
			XmlDownloadManager.NativeMethodInfoPtr_GetStream_Internal_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr, 100666103);
			XmlDownloadManager.NativeMethodInfoPtr_GetNonFileStream_Private_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr, 100666104);
			XmlDownloadManager.NativeMethodInfoPtr_Remove_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr, 100666105);
			XmlDownloadManager.NativeMethodInfoPtr_GetStreamAsync_Internal_Task_1_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr, 100666106);
			XmlDownloadManager.NativeMethodInfoPtr_GetNonFileStreamAsync_Private_Task_1_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr, 100666107);
			XmlDownloadManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr, 100666108);
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlDownloadManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001303 RID: 4867 RVA: 0x0006C1F0 File Offset: 0x0006A3F0
		// (set) Token: 0x06001304 RID: 4868 RVA: 0x0006C224 File Offset: 0x0006A424
		public unsafe Hashtable connections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager.NativeFieldInfoPtr_connections);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager.NativeFieldInfoPtr_connections), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001054 RID: 4180
		private static readonly IntPtr NativeFieldInfoPtr_connections;

		// Token: 0x04001055 RID: 4181
		private static readonly IntPtr NativeMethodInfoPtr_GetStream_Internal_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0;

		// Token: 0x04001056 RID: 4182
		private static readonly IntPtr NativeMethodInfoPtr_GetNonFileStream_Private_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0;

		// Token: 0x04001057 RID: 4183
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Internal_Void_String_0;

		// Token: 0x04001058 RID: 4184
		private static readonly IntPtr NativeMethodInfoPtr_GetStreamAsync_Internal_Task_1_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0;

		// Token: 0x04001059 RID: 4185
		private static readonly IntPtr NativeMethodInfoPtr_GetNonFileStreamAsync_Private_Task_1_Stream_Uri_ICredentials_IWebProxy_RequestCachePolicy_0;

		// Token: 0x0400105A RID: 4186
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000CA RID: 202
		[ObfuscatedName("System.Xml.XmlDownloadManager/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedUrurUnique : Object
		{
			// Token: 0x06001305 RID: 4869 RVA: 0x0006C24C File Offset: 0x0006A44C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedUrurUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001306 RID: 4870 RVA: 0x0006C298 File Offset: 0x0006A498
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 512068, XrefRangeEnd = 512073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Stream _GetStreamAsync_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique.NativeMethodInfoPtr__GetStreamAsync_b__0_Internal_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}

			// Token: 0x06001307 RID: 4871 RVA: 0x0006C2F0 File Offset: 0x0006A4F0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedUrurUnique()
			{
				Il2CppClassPointerStore<XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique>.NativeClassPtr);
				XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique.NativeFieldInfoPtr_uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique>.NativeClassPtr, "uri");
				XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique>.NativeClassPtr, 100666109);
				XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique.NativeMethodInfoPtr__GetStreamAsync_b__0_Internal_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique>.NativeClassPtr, 100666110);
			}

			// Token: 0x06001308 RID: 4872 RVA: 0x000021EC File Offset: 0x000003EC
			public ObjectCompilerGeneratedNPrivateSealedUrurUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000629 RID: 1577
			// (get) Token: 0x06001309 RID: 4873 RVA: 0x0006C358 File Offset: 0x0006A558
			// (set) Token: 0x0600130A RID: 4874 RVA: 0x0006C38C File Offset: 0x0006A58C
			public unsafe Uri uri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique.NativeFieldInfoPtr_uri);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager.ObjectCompilerGeneratedNPrivateSealedUrurUnique.NativeFieldInfoPtr_uri), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400105B RID: 4187
			private static readonly IntPtr NativeFieldInfoPtr_uri;

			// Token: 0x0400105C RID: 4188
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400105D RID: 4189
			private static readonly IntPtr NativeMethodInfoPtr__GetStreamAsync_b__0_Internal_Stream_0;
		}

		// Token: 0x020000CB RID: 203
		[ObfuscatedName("System.Xml.XmlDownloadManager/<GetNonFileStreamAsync>d__5")]
		public sealed class _GetNonFileStreamAsync_d__5 : ValueType
		{
			// Token: 0x0600130B RID: 4875 RVA: 0x0006C3B4 File Offset: 0x0006A5B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 512073, XrefRangeEnd = 512142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600130C RID: 4876 RVA: 0x0006C3FC File Offset: 0x0006A5FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 512142, XrefRangeEnd = 512148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600130D RID: 4877 RVA: 0x0006C45C File Offset: 0x0006A65C
			// Note: this type is marked as 'beforefieldinit'.
			static _GetNonFileStreamAsync_d__5()
			{
				Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlDownloadManager>.NativeClassPtr, "<GetNonFileStreamAsync>d__5");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr);
				XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr, "<>1__state");
				XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr, "<>t__builder");
				XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr, "uri");
				XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_credentials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr, "credentials");
				XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_proxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr, "proxy");
				XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_cachePolicy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr, "cachePolicy");
				XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_field_Public_XmlDownloadManager_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr, "<>4__this");
				XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr__req_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr, "<req>5__2");
				XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr, "<>u__1");
				XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr, 100666111);
				XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr, 100666112);
			}

			// Token: 0x0600130E RID: 4878 RVA: 0x0000A113 File Offset: 0x00008313
			public _GetNonFileStreamAsync_d__5(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600130F RID: 4879 RVA: 0x0006C563 File Offset: 0x0006A763
			public _GetNonFileStreamAsync_d__5()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDownloadManager._GetNonFileStreamAsync_d__5>.NativeClassPtr))
			{
			}

			// Token: 0x1700062A RID: 1578
			// (get) Token: 0x06001310 RID: 4880 RVA: 0x0006C578 File Offset: 0x0006A778
			// (set) Token: 0x06001311 RID: 4881 RVA: 0x0006C5A0 File Offset: 0x0006A7A0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700062B RID: 1579
			// (get) Token: 0x06001312 RID: 4882 RVA: 0x0006C5C4 File Offset: 0x0006A7C4
			// (set) Token: 0x06001313 RID: 4883 RVA: 0x0006C5F8 File Offset: 0x0006A7F8
			public unsafe AsyncTaskMethodBuilder<Stream> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Stream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700062C RID: 1580
			// (get) Token: 0x06001314 RID: 4884 RVA: 0x0006C620 File Offset: 0x0006A820
			// (set) Token: 0x06001315 RID: 4885 RVA: 0x0006C654 File Offset: 0x0006A854
			public unsafe Uri uri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_uri);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_uri), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700062D RID: 1581
			// (get) Token: 0x06001316 RID: 4886 RVA: 0x0006C67C File Offset: 0x0006A87C
			// (set) Token: 0x06001317 RID: 4887 RVA: 0x0006C6B0 File Offset: 0x0006A8B0
			public unsafe ICredentials credentials
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_credentials);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICredentials>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_credentials), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700062E RID: 1582
			// (get) Token: 0x06001318 RID: 4888 RVA: 0x0006C6D8 File Offset: 0x0006A8D8
			// (set) Token: 0x06001319 RID: 4889 RVA: 0x0006C70C File Offset: 0x0006A90C
			public unsafe IWebProxy proxy
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_proxy);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_proxy), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700062F RID: 1583
			// (get) Token: 0x0600131A RID: 4890 RVA: 0x0006C734 File Offset: 0x0006A934
			// (set) Token: 0x0600131B RID: 4891 RVA: 0x0006C768 File Offset: 0x0006A968
			public unsafe RequestCachePolicy cachePolicy
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_cachePolicy);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCachePolicy>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_cachePolicy), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000630 RID: 1584
			// (get) Token: 0x0600131C RID: 4892 RVA: 0x0006C790 File Offset: 0x0006A990
			// (set) Token: 0x0600131D RID: 4893 RVA: 0x0006C7C4 File Offset: 0x0006A9C4
			public unsafe XmlDownloadManager field_Public_XmlDownloadManager_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_field_Public_XmlDownloadManager_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlDownloadManager>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr_field_Public_XmlDownloadManager_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000631 RID: 1585
			// (get) Token: 0x0600131E RID: 4894 RVA: 0x0006C7EC File Offset: 0x0006A9EC
			// (set) Token: 0x0600131F RID: 4895 RVA: 0x0006C820 File Offset: 0x0006AA20
			public unsafe WebRequest _req_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr__req_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr__req_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000632 RID: 1586
			// (get) Token: 0x06001320 RID: 4896 RVA: 0x0006C848 File Offset: 0x0006AA48
			// (set) Token: 0x06001321 RID: 4897 RVA: 0x0006C87C File Offset: 0x0006AA7C
			public unsafe ConfiguredTaskAwaitable<WebResponse>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<WebResponse>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDownloadManager._GetNonFileStreamAsync_d__5.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400105E RID: 4190
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400105F RID: 4191
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001060 RID: 4192
			private static readonly IntPtr NativeFieldInfoPtr_uri;

			// Token: 0x04001061 RID: 4193
			private static readonly IntPtr NativeFieldInfoPtr_credentials;

			// Token: 0x04001062 RID: 4194
			private static readonly IntPtr NativeFieldInfoPtr_proxy;

			// Token: 0x04001063 RID: 4195
			private static readonly IntPtr NativeFieldInfoPtr_cachePolicy;

			// Token: 0x04001064 RID: 4196
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_XmlDownloadManager_0;

			// Token: 0x04001065 RID: 4197
			private static readonly IntPtr NativeFieldInfoPtr__req_5__2;

			// Token: 0x04001066 RID: 4198
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001067 RID: 4199
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001068 RID: 4200
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
