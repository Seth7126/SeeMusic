using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine.Networking
{
	// Token: 0x02000025 RID: 37
	public class DownloadHandlerScript : DownloadHandler
	{
		// Token: 0x06000181 RID: 385 RVA: 0x00007BB7 File Offset: 0x00005DB7
		public static IntPtr Create(DownloadHandlerScript obj)
		{
			return DownloadHandlerScript.CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(obj));
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00007BEC File Offset: 0x00005DEC
		public static IntPtr CreatePreallocated(DownloadHandlerScript obj, Il2CppStructArray<byte> preallocatedBuffer)
		{
			return DownloadHandlerScript.CreatePreallocatedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(obj), IL2CPP.Il2CppObjectBaseToPtr(preallocatedBuffer));
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00007C0A File Offset: 0x00005E0A
		public void InternalCreateScript()
		{
			base.m_Ptr = DownloadHandlerScript.Create(this);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00007C19 File Offset: 0x00005E19
		public void InternalCreateScript(Il2CppStructArray<byte> preallocatedBuffer)
		{
			base.m_Ptr = DownloadHandlerScript.CreatePreallocated(this, preallocatedBuffer);
		}

		// Token: 0x040000F0 RID: 240
		private static readonly DownloadHandlerScript.CreateDelegate CreateDelegateField = IL2CPP.ResolveICall<DownloadHandlerScript.CreateDelegate>("UnityEngine.Networking.DownloadHandlerScript::Create");

		// Token: 0x040000F1 RID: 241
		private static readonly DownloadHandlerScript.CreatePreallocatedDelegate CreatePreallocatedDelegateField = IL2CPP.ResolveICall<DownloadHandlerScript.CreatePreallocatedDelegate>("UnityEngine.Networking.DownloadHandlerScript::CreatePreallocated");

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x06000187 RID: 391
		private delegate IntPtr CreateDelegate(IntPtr obj);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x06000189 RID: 393
		private delegate IntPtr CreatePreallocatedDelegate(IntPtr obj, IntPtr preallocatedBuffer);
	}
}
