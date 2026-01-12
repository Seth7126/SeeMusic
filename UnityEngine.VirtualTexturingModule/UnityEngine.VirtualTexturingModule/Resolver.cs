using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.VirtualTexturing
{
	// Token: 0x02000013 RID: 19
	public class Resolver
	{
		// Token: 0x0600002F RID: 47 RVA: 0x0000226C File Offset: 0x0000046C
		public override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002282 File Offset: 0x00000482
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002294 File Offset: 0x00000494
		public virtual void Dispose(bool disposing)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000022A1 File Offset: 0x000004A1
		public static IntPtr InitNative()
		{
			return Resolver.InitNativeDelegateField();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000022EB File Offset: 0x000004EB
		public static void ReleaseNative(IntPtr ptr)
		{
			Resolver.ReleaseNativeDelegateField(ptr);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000022FB File Offset: 0x000004FB
		public void Flush_Internal()
		{
			Resolver.Flush_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000230D File Offset: 0x0000050D
		public void Init_Internal(int width, int height)
		{
			Resolver.Init_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), width, height);
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002294 File Offset: 0x00000494
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002294 File Offset: 0x00000494
		public int CurrentWidth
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002294 File Offset: 0x00000494
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002294 File Offset: 0x00000494
		public int CurrentHeight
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

		// Token: 0x0600003B RID: 59 RVA: 0x00002328 File Offset: 0x00000528
		public void UpdateSize(int width, int height)
		{
			bool flag = this.CurrentWidth != width || this.CurrentHeight != height;
			if (flag)
			{
				bool flag2 = width <= 0 || height <= 0;
				if (flag2)
				{
					throw new ArgumentException(string.Format("Zero sized dimensions are invalid (width: {0}, height: {1}.", width, height));
				}
				this.CurrentWidth = width;
				this.CurrentHeight = height;
				this.Flush_Internal();
				this.Init_Internal(this.CurrentWidth, this.CurrentHeight);
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000023B0 File Offset: 0x000005B0
		public void Process(CommandBuffer cmd, RenderTargetIdentifier rt)
		{
			this.Process(cmd, rt, 0, this.CurrentWidth, 0, this.CurrentHeight, 0, 0);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002294 File Offset: 0x00000494
		public void Process(CommandBuffer cmd, RenderTargetIdentifier rt, int x, int width, int y, int height, int mip, int slice)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400000F RID: 15
		private static readonly Resolver.InitNativeDelegate InitNativeDelegateField = IL2CPP.ResolveICall<Resolver.InitNativeDelegate>("UnityEngine.Rendering.VirtualTexturing.Resolver::InitNative");

		// Token: 0x04000010 RID: 16
		private static readonly Resolver.ReleaseNativeDelegate ReleaseNativeDelegateField = IL2CPP.ResolveICall<Resolver.ReleaseNativeDelegate>("UnityEngine.Rendering.VirtualTexturing.Resolver::ReleaseNative");

		// Token: 0x04000011 RID: 17
		private static readonly Resolver.Flush_InternalDelegate Flush_InternalDelegateField = IL2CPP.ResolveICall<Resolver.Flush_InternalDelegate>("UnityEngine.Rendering.VirtualTexturing.Resolver::Flush_Internal");

		// Token: 0x04000012 RID: 18
		private static readonly Resolver.Init_InternalDelegate Init_InternalDelegateField = IL2CPP.ResolveICall<Resolver.Init_InternalDelegate>("UnityEngine.Rendering.VirtualTexturing.Resolver::Init_Internal");

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x0600003F RID: 63
		private delegate IntPtr InitNativeDelegate();

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x06000041 RID: 65
		private delegate void ReleaseNativeDelegate(IntPtr ptr);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000043 RID: 67
		private delegate void Flush_InternalDelegate(IntPtr @this);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000045 RID: 69
		private delegate void Init_InternalDelegate(IntPtr @this, int width, int height);
	}
}
