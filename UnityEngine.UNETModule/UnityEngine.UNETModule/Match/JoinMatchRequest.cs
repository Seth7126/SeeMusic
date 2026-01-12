using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine.Networking.Types;

namespace UnityEngine.Networking.Match
{
	// Token: 0x02000097 RID: 151
	public class JoinMatchRequest : Request
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600023B RID: 571 RVA: 0x00002050 File Offset: 0x00000250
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

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600023D RID: 573 RVA: 0x00002050 File Offset: 0x00000250
		public string publicAddress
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

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00002050 File Offset: 0x00000250
		public string privateAddress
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

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000240 RID: 576 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000241 RID: 577 RVA: 0x00002050 File Offset: 0x00000250
		public int eloScore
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

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000242 RID: 578 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000243 RID: 579 RVA: 0x00002050 File Offset: 0x00000250
		public string password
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

		// Token: 0x06000244 RID: 580 RVA: 0x00003AE8 File Offset: 0x00001CE8
		public override string ToString()
		{
			string text = "[{0}]-networkId:0x{1},publicAddress:{2},privateAddress:{3},eloScore:{4},HasPassword:{5}";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(6L);
			il2CppReferenceArray[0] = base.ToString();
			il2CppReferenceArray[1] = this.networkId.ToString("X");
			il2CppReferenceArray[2] = this.publicAddress;
			il2CppReferenceArray[3] = this.privateAddress;
			il2CppReferenceArray[4] = this.eloScore;
			il2CppReferenceArray[5] = (string.IsNullOrEmpty(this.password) ? "NO" : "YES");
			return UnityString.Format(text, il2CppReferenceArray);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00003B68 File Offset: 0x00001D68
		public override bool IsValid()
		{
			return base.IsValid() && this.networkId != UnityEngine.Networking.Types.NetworkID.Invalid;
		}
	}
}
