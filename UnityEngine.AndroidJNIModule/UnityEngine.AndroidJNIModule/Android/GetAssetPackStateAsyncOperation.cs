using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine.Android
{
	// Token: 0x0200005F RID: 95
	public class GetAssetPackStateAsyncOperation : CustomYieldInstruction
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000D849 File Offset: 0x0000BA49
		public override bool keepWaiting
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000DA35 File Offset: 0x0000BC35
		public bool isDone
		{
			get
			{
				return !this.keepWaiting;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000D849 File Offset: 0x0000BA49
		public ulong size
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000D849 File Offset: 0x0000BA49
		public Il2CppReferenceArray<AndroidAssetPackState> states
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void OnResult(ulong size, Il2CppReferenceArray<AndroidAssetPackState> states)
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
