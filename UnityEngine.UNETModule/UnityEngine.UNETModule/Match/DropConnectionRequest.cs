using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine.Networking.Types;

namespace UnityEngine.Networking.Match
{
	// Token: 0x0200009A RID: 154
	public class DropConnectionRequest : Request
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600024C RID: 588 RVA: 0x00002050 File Offset: 0x00000250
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

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600024E RID: 590 RVA: 0x00002050 File Offset: 0x00000250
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

		// Token: 0x0600024F RID: 591 RVA: 0x00003C04 File Offset: 0x00001E04
		public override string ToString()
		{
			string text = "[{0}]-networkId:0x{1},nodeId:0x{2}";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(3L);
			il2CppReferenceArray[0] = base.ToString();
			il2CppReferenceArray[1] = this.networkId.ToString("X");
			il2CppReferenceArray[2] = this.nodeId.ToString("X");
			return UnityString.Format(text, il2CppReferenceArray);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00003C60 File Offset: 0x00001E60
		public override bool IsValid()
		{
			return base.IsValid() && this.networkId != UnityEngine.Networking.Types.NetworkID.Invalid && this.nodeId > UnityEngine.Networking.Types.NodeID.Invalid;
		}
	}
}
