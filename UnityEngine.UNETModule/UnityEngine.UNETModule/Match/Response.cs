using System;

namespace UnityEngine.Networking.Match
{
	// Token: 0x02000093 RID: 147
	[Serializable]
	public abstract class Response
	{
		// Token: 0x06000224 RID: 548 RVA: 0x00002050 File Offset: 0x00000250
		public void SetSuccess()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00002050 File Offset: 0x00000250
		public void SetFailure(string info)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00002050 File Offset: 0x00000250
		public override string ToString()
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
