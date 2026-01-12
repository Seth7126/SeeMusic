using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Core.Internal
{
	// Token: 0x02000121 RID: 289
	public class IParseFileController : Il2CppObjectBase
	{
		// Token: 0x06000A8F RID: 2703 RVA: 0x00037558 File Offset: 0x00035758
		[CallerCount(0)]
		public unsafe virtual Task<FileState> SaveAsync(FileState state, Stream dataStream, string sessionToken, IProgress<ParseUploadProgressEventArgs> progress, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataStream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(progress);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseFileController.NativeMethodInfoPtr_SaveAsync_Public_Abstract_Virtual_New_Task_1_FileState_FileState_Stream_String_IProgress_1_ParseUploadProgressEventArgs_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<FileState>>(intPtr3) : null;
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00037635 File Offset: 0x00035835
		// Note: this type is marked as 'beforefieldinit'.
		static IParseFileController()
		{
			Il2CppClassPointerStore<IParseFileController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseFileController");
			IParseFileController.NativeMethodInfoPtr_SaveAsync_Public_Abstract_Virtual_New_Task_1_FileState_FileState_Stream_String_IProgress_1_ParseUploadProgressEventArgs_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseFileController>.NativeClassPtr, 100664560);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseFileController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400072B RID: 1835
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Public_Abstract_Virtual_New_Task_1_FileState_FileState_Stream_String_IProgress_1_ParseUploadProgressEventArgs_CancellationToken_0;
	}
}
