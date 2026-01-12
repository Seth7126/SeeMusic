using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine.Networking.PlayerConnection;

namespace UnityEngine.Diagnostics
{
	// Token: 0x02000C45 RID: 3141
	public static class PlayerConnection
	{
		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06003C5A RID: 15450 RVA: 0x000B4E5C File Offset: 0x000B305C
		public static bool connected
		{
			get
			{
				return UnityEngine.Networking.PlayerConnection.PlayerConnection.instance.isConnected;
			}
		}

		// Token: 0x06003C5B RID: 15451 RVA: 0x0000854F File Offset: 0x0000674F
		public static void SendFile(string remoteFilePath, Il2CppStructArray<byte> data)
		{
		}
	}
}
