using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine.Networking.Types;

namespace UnityEngine.Networking.Match
{
	// Token: 0x02000099 RID: 153
	public class DestroyMatchRequest : Request
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000248 RID: 584 RVA: 0x00002050 File Offset: 0x00000250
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

		// Token: 0x06000249 RID: 585 RVA: 0x00003B94 File Offset: 0x00001D94
		public override string ToString()
		{
			string text = "[{0}]-networkId:0x{1}";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(2L);
			il2CppReferenceArray[0] = base.ToString();
			il2CppReferenceArray[1] = this.networkId.ToString("X");
			return UnityString.Format(text, il2CppReferenceArray);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00003BD8 File Offset: 0x00001DD8
		public override bool IsValid()
		{
			return base.IsValid() && this.networkId != UnityEngine.Networking.Types.NetworkID.Invalid;
		}
	}
}
