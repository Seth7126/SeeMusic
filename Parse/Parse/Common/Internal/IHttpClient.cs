using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Net;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Common.Internal
{
	// Token: 0x020000D1 RID: 209
	public class IHttpClient : Il2CppObjectBase
	{
		// Token: 0x060007AE RID: 1966 RVA: 0x0002936C File Offset: 0x0002756C
		[CallerCount(0)]
		public unsafe virtual Task<Tuple<HttpStatusCode, string>> ExecuteAsync(HttpRequest httpRequest, IProgress<ParseUploadProgressEventArgs> uploadProgress, IProgress<ParseDownloadProgressEventArgs> downloadProgress, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(httpRequest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uploadProgress);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(downloadProgress);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IHttpClient.NativeMethodInfoPtr_ExecuteAsync_Public_Abstract_Virtual_New_Task_1_Tuple_2_HttpStatusCode_String_HttpRequest_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Tuple<HttpStatusCode, string>>>(intPtr3) : null;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00029431 File Offset: 0x00027631
		// Note: this type is marked as 'beforefieldinit'.
		static IHttpClient()
		{
			Il2CppClassPointerStore<IHttpClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "IHttpClient");
			IHttpClient.NativeMethodInfoPtr_ExecuteAsync_Public_Abstract_Virtual_New_Task_1_Tuple_2_HttpStatusCode_String_HttpRequest_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IHttpClient>.NativeClassPtr, 100664236);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000072A0 File Offset: 0x000054A0
		public IHttpClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000562 RID: 1378
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteAsync_Public_Abstract_Virtual_New_Task_1_Tuple_2_HttpStatusCode_String_HttpRequest_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0;
	}
}
