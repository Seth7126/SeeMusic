using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.IO;
using Unity.Collections;

namespace UnityEngine.Networking
{
	// Token: 0x02000028 RID: 40
	public sealed class DownloadHandlerFile : DownloadHandler
	{
		// Token: 0x0600018A RID: 394 RVA: 0x00007C29 File Offset: 0x00005E29
		public static IntPtr Create(DownloadHandlerFile obj, string path, bool append)
		{
			return DownloadHandlerFile.CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(obj), IL2CPP.ManagedStringToIl2Cpp(path), append);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00007C7C File Offset: 0x00005E7C
		public void InternalCreateVFS(string path, bool append)
		{
			string directoryName = Path.GetDirectoryName(path);
			bool flag = !Directory.Exists(directoryName);
			if (flag)
			{
				Directory.CreateDirectory(directoryName);
			}
			base.m_Ptr = DownloadHandlerFile.Create(this, path, append);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00007CB3 File Offset: 0x00005EB3
		public override NativeArray<byte> GetNativeData()
		{
			throw new NotSupportedException("Raw data access is not supported");
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00007CB3 File Offset: 0x00005EB3
		public override Il2CppStructArray<byte> GetData()
		{
			throw new NotSupportedException("Raw data access is not supported");
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00007CC0 File Offset: 0x00005EC0
		public override string GetText()
		{
			throw new NotSupportedException("String access is not supported");
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00007CCD File Offset: 0x00005ECD
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00007CDF File Offset: 0x00005EDF
		public bool removeFileOnAbort
		{
			get
			{
				return DownloadHandlerFile.get_removeFileOnAbortDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				DownloadHandlerFile.set_removeFileOnAbortDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x040000F2 RID: 242
		private static readonly DownloadHandlerFile.CreateDelegate CreateDelegateField = IL2CPP.ResolveICall<DownloadHandlerFile.CreateDelegate>("UnityEngine.Networking.DownloadHandlerFile::Create");

		// Token: 0x040000F3 RID: 243
		private static readonly DownloadHandlerFile.get_removeFileOnAbortDelegate get_removeFileOnAbortDelegateField = IL2CPP.ResolveICall<DownloadHandlerFile.get_removeFileOnAbortDelegate>("UnityEngine.Networking.DownloadHandlerFile::get_removeFileOnAbort");

		// Token: 0x040000F4 RID: 244
		private static readonly DownloadHandlerFile.set_removeFileOnAbortDelegate set_removeFileOnAbortDelegateField = IL2CPP.ResolveICall<DownloadHandlerFile.set_removeFileOnAbortDelegate>("UnityEngine.Networking.DownloadHandlerFile::set_removeFileOnAbort");

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x06000193 RID: 403
		private delegate IntPtr CreateDelegate(IntPtr obj, IntPtr path, bool append);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x06000195 RID: 405
		private delegate bool get_removeFileOnAbortDelegate(IntPtr @this);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x06000197 RID: 407
		private delegate void set_removeFileOnAbortDelegate(IntPtr @this, bool value);
	}
}
