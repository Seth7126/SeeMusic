using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Networking
{
	// Token: 0x0200002C RID: 44
	public sealed class UploadHandlerFile : UploadHandler
	{
		// Token: 0x06000198 RID: 408 RVA: 0x00007CF5 File Offset: 0x00005EF5
		public static IntPtr Create(UploadHandlerFile self, string filePath)
		{
			return UploadHandlerFile.CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self), IL2CPP.ManagedStringToIl2Cpp(filePath));
		}

		// Token: 0x040000F5 RID: 245
		private static readonly UploadHandlerFile.CreateDelegate CreateDelegateField = IL2CPP.ResolveICall<UploadHandlerFile.CreateDelegate>("UnityEngine.Networking.UploadHandlerFile::Create");

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x0600019B RID: 411
		private delegate IntPtr CreateDelegate(IntPtr self, IntPtr filePath);
	}
}
