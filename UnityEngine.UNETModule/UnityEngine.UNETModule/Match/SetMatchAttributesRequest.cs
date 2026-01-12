using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine.Networking.Types;

namespace UnityEngine.Networking.Match
{
	// Token: 0x020000A1 RID: 161
	public class SetMatchAttributesRequest : Request
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000267 RID: 615 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000268 RID: 616 RVA: 0x00002050 File Offset: 0x00000250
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

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000269 RID: 617 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600026A RID: 618 RVA: 0x00002050 File Offset: 0x00000250
		public bool isListed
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

		// Token: 0x0600026B RID: 619 RVA: 0x00003DDC File Offset: 0x00001FDC
		public override string ToString()
		{
			string text = "[{0}]-networkId:{1},isListed:{2}";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(3L);
			il2CppReferenceArray[0] = base.ToString();
			il2CppReferenceArray[1] = this.networkId.ToString("X");
			il2CppReferenceArray[2] = this.isListed;
			return UnityString.Format(text, il2CppReferenceArray);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00003E30 File Offset: 0x00002030
		public override bool IsValid()
		{
			return base.IsValid() && this.networkId != UnityEngine.Networking.Types.NetworkID.Invalid;
		}
	}
}
