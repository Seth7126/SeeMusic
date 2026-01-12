using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine.Networking.Types;

namespace UnityEngine.Networking.Match
{
	// Token: 0x020000A2 RID: 162
	public class MatchInfo
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600026E RID: 622 RVA: 0x00002050 File Offset: 0x00000250
		public string address
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000270 RID: 624 RVA: 0x00002050 File Offset: 0x00000250
		public int port
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000272 RID: 626 RVA: 0x00002050 File Offset: 0x00000250
		public int domain
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000274 RID: 628 RVA: 0x00002050 File Offset: 0x00000250
		public UnityEngine.Networking.Types.NetworkID networkId
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000276 RID: 630 RVA: 0x00002050 File Offset: 0x00000250
		public UnityEngine.Networking.Types.NetworkAccessToken accessToken
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000278 RID: 632 RVA: 0x00002050 File Offset: 0x00000250
		public UnityEngine.Networking.Types.NodeID nodeId
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600027A RID: 634 RVA: 0x00002050 File Offset: 0x00000250
		public bool usingRelay
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00003E5C File Offset: 0x0000205C
		public override string ToString()
		{
			string text = "{0} @ {1}:{2} [{3},{4}]";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(5L);
			il2CppReferenceArray[0] = this.networkId;
			il2CppReferenceArray[1] = this.address;
			il2CppReferenceArray[2] = this.port;
			il2CppReferenceArray[3] = this.nodeId;
			il2CppReferenceArray[4] = this.usingRelay;
			return UnityString.Format(text, il2CppReferenceArray);
		}
	}
}
