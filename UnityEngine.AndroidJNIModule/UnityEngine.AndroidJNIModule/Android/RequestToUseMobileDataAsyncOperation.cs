using System;

namespace UnityEngine.Android
{
	// Token: 0x02000060 RID: 96
	public class RequestToUseMobileDataAsyncOperation : CustomYieldInstruction
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000D849 File Offset: 0x0000BA49
		public override bool keepWaiting
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000DA35 File Offset: 0x0000BC35
		public bool isDone
		{
			get
			{
				return !this.keepWaiting;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000D849 File Offset: 0x0000BA49
		public AndroidAssetPackUseMobileDataRequestResult result
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void OnResult(AndroidAssetPackUseMobileDataRequestResult result)
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
