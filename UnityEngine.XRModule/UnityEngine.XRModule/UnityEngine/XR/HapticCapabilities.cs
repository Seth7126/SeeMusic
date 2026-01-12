using System;
using Il2CppSystem;

namespace UnityEngine.XR
{
	// Token: 0x0200007B RID: 123
	public struct HapticCapabilities
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00007924 File Offset: 0x00005B24
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000793C File Offset: 0x00005B3C
		public uint numChannels
		{
			get
			{
				return this.m_NumChannels;
			}
			set
			{
				this.m_NumChannels = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00007948 File Offset: 0x00005B48
		// (set) Token: 0x0600024F RID: 591 RVA: 0x00007960 File Offset: 0x00005B60
		public bool supportsImpulse
		{
			get
			{
				return this.m_SupportsImpulse;
			}
			set
			{
				this.m_SupportsImpulse = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000796C File Offset: 0x00005B6C
		// (set) Token: 0x06000251 RID: 593 RVA: 0x00007984 File Offset: 0x00005B84
		public bool supportsBuffer
		{
			get
			{
				return this.m_SupportsBuffer;
			}
			set
			{
				this.m_SupportsBuffer = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00007990 File Offset: 0x00005B90
		// (set) Token: 0x06000253 RID: 595 RVA: 0x000079A8 File Offset: 0x00005BA8
		public uint bufferFrequencyHz
		{
			get
			{
				return this.m_BufferFrequencyHz;
			}
			set
			{
				this.m_BufferFrequencyHz = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000254 RID: 596 RVA: 0x000079B4 File Offset: 0x00005BB4
		// (set) Token: 0x06000255 RID: 597 RVA: 0x000079CC File Offset: 0x00005BCC
		public uint bufferMaxSize
		{
			get
			{
				return this.m_BufferMaxSize;
			}
			set
			{
				this.m_BufferMaxSize = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000256 RID: 598 RVA: 0x000079D8 File Offset: 0x00005BD8
		// (set) Token: 0x06000257 RID: 599 RVA: 0x000079F0 File Offset: 0x00005BF0
		public uint bufferOptimalSize
		{
			get
			{
				return this.m_BufferOptimalSize;
			}
			set
			{
				this.m_BufferOptimalSize = value;
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x000079FC File Offset: 0x00005BFC
		public override bool Equals(Object obj)
		{
			bool flag = !(obj is HapticCapabilities);
			return !flag && this.Equals((HapticCapabilities)obj);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00007A30 File Offset: 0x00005C30
		public bool Equals(HapticCapabilities other)
		{
			return this.numChannels == other.numChannels && this.supportsImpulse == other.supportsImpulse && this.supportsBuffer == other.supportsBuffer && this.bufferFrequencyHz == other.bufferFrequencyHz && this.bufferMaxSize == other.bufferMaxSize && this.bufferOptimalSize == other.bufferOptimalSize;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00007AA0 File Offset: 0x00005CA0
		public override int GetHashCode()
		{
			return this.numChannels.GetHashCode() ^ (this.supportsImpulse.GetHashCode() << 1) ^ (this.supportsBuffer.GetHashCode() >> 1) ^ (this.bufferFrequencyHz.GetHashCode() << 2) ^ (this.bufferMaxSize.GetHashCode() >> 2) ^ (this.bufferOptimalSize.GetHashCode() << 3);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00007B18 File Offset: 0x00005D18
		public static bool operator ==(HapticCapabilities a, HapticCapabilities b)
		{
			return a.Equals(b);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00007B34 File Offset: 0x00005D34
		public static bool operator !=(HapticCapabilities a, HapticCapabilities b)
		{
			return !(a == b);
		}

		// Token: 0x04000161 RID: 353
		public uint m_NumChannels;

		// Token: 0x04000162 RID: 354
		public bool m_SupportsImpulse;

		// Token: 0x04000163 RID: 355
		public bool m_SupportsBuffer;

		// Token: 0x04000164 RID: 356
		public uint m_BufferFrequencyHz;

		// Token: 0x04000165 RID: 357
		public uint m_BufferMaxSize;

		// Token: 0x04000166 RID: 358
		public uint m_BufferOptimalSize;
	}
}
