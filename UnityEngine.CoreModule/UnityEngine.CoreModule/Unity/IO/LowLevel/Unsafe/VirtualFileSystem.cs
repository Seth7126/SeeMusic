using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000A5A RID: 2650
	public static class VirtualFileSystem
	{
		// Token: 0x06003685 RID: 13957 RVA: 0x000AF330 File Offset: 0x000AD530
		public unsafe static bool GetLocalFileSystemName(string vfsFileName, out string localFileName, out ulong localFileOffset, out ulong localFileSize)
		{
			VirtualFileSystem.GetLocalFileSystemNameDelegate getLocalFileSystemNameDelegateField = VirtualFileSystem.GetLocalFileSystemNameDelegateField;
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(vfsFileName);
			IntPtr intPtr2 = IL2CPP.ManagedStringToIl2Cpp(localFileName);
			return getLocalFileSystemNameDelegateField(intPtr, &intPtr2, out localFileOffset, out localFileSize);
		}

		// Token: 0x04002420 RID: 9248
		private static readonly VirtualFileSystem.GetLocalFileSystemNameDelegate GetLocalFileSystemNameDelegateField = IL2CPP.ResolveICall<VirtualFileSystem.GetLocalFileSystemNameDelegate>("Unity.IO.LowLevel.Unsafe.VirtualFileSystem::GetLocalFileSystemName");

		// Token: 0x02000A5B RID: 2651
		// (Invoke) Token: 0x06003688 RID: 13960
		private delegate bool GetLocalFileSystemNameDelegate(IntPtr vfsFileName, [Out] IntPtr localFileName, [Out] IntPtr localFileOffset, [Out] IntPtr localFileSize);
	}
}
