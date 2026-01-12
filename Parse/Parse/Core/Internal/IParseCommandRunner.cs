using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Net;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x0200010D RID: 269
	public class IParseCommandRunner : Il2CppObjectBase
	{
		// Token: 0x060009DE RID: 2526 RVA: 0x00034048 File Offset: 0x00032248
		[CallerCount(0)]
		public unsafe virtual Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> RunCommandAsync(ParseCommand command, IProgress<ParseUploadProgressEventArgs> uploadProgress = null, IProgress<ParseDownloadProgressEventArgs> downloadProgress = null, CancellationToken cancellationToken = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(command);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uploadProgress);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(downloadProgress);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCommandRunner.NativeMethodInfoPtr_RunCommandAsync_Public_Abstract_Virtual_New_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_ParseCommand_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Tuple<HttpStatusCode, IDictionary<string, Object>>>>(intPtr3) : null;
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0003410D File Offset: 0x0003230D
		// Note: this type is marked as 'beforefieldinit'.
		static IParseCommandRunner()
		{
			Il2CppClassPointerStore<IParseCommandRunner>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseCommandRunner");
			IParseCommandRunner.NativeMethodInfoPtr_RunCommandAsync_Public_Abstract_Virtual_New_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_ParseCommand_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCommandRunner>.NativeClassPtr, 100664480);
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseCommandRunner(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040006C0 RID: 1728
		private static readonly IntPtr NativeMethodInfoPtr_RunCommandAsync_Public_Abstract_Virtual_New_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_ParseCommand_IProgress_1_ParseUploadProgressEventArgs_IProgress_1_ParseDownloadProgressEventArgs_CancellationToken_0;
	}
}
