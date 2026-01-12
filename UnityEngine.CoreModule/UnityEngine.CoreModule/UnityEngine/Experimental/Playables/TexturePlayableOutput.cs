using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x020009AF RID: 2479
	[StructLayout(2)]
	public struct TexturePlayableOutput
	{
		// Token: 0x06003491 RID: 13457 RVA: 0x000AB7F4 File Offset: 0x000A99F4
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.Playables.PlayableOutputHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TexturePlayableOutput.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003492 RID: 13458 RVA: 0x000AB838 File Offset: 0x000A9A38
		// Note: this type is marked as 'beforefieldinit'.
		static TexturePlayableOutput()
		{
			Il2CppClassPointerStore<TexturePlayableOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.Playables", "TexturePlayableOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TexturePlayableOutput>.NativeClassPtr);
			TexturePlayableOutput.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TexturePlayableOutput>.NativeClassPtr, "m_Handle");
			TexturePlayableOutput.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TexturePlayableOutput>.NativeClassPtr, 100667227);
			TexturePlayableOutput.InternalGetTargetDelegateField = IL2CPP.ResolveICall<TexturePlayableOutput.InternalGetTargetDelegate>("UnityEngine.Experimental.Playables.TexturePlayableOutput::InternalGetTarget");
			TexturePlayableOutput.InternalSetTargetDelegateField = IL2CPP.ResolveICall<TexturePlayableOutput.InternalSetTargetDelegate>("UnityEngine.Experimental.Playables.TexturePlayableOutput::InternalSetTarget");
		}

		// Token: 0x06003493 RID: 13459 RVA: 0x000AB8AE File Offset: 0x000A9AAE
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TexturePlayableOutput>.NativeClassPtr, ref this));
		}

		// Token: 0x06003494 RID: 13460 RVA: 0x000AB8C0 File Offset: 0x000A9AC0
		public static TexturePlayableOutput Create(UnityEngine.Playables.PlayableGraph graph, string name, RenderTexture target)
		{
			UnityEngine.Playables.PlayableOutputHandle playableOutputHandle;
			bool flag = !TexturePlayableGraphExtensions.InternalCreateTextureOutput(ref graph, name, out playableOutputHandle);
			TexturePlayableOutput texturePlayableOutput;
			if (flag)
			{
				texturePlayableOutput = TexturePlayableOutput.Null;
			}
			else
			{
				TexturePlayableOutput texturePlayableOutput2 = new TexturePlayableOutput(playableOutputHandle);
				texturePlayableOutput2.SetTarget(target);
				texturePlayableOutput = texturePlayableOutput2;
			}
			return texturePlayableOutput;
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06003495 RID: 13461 RVA: 0x000AB900 File Offset: 0x000A9B00
		public static TexturePlayableOutput Null
		{
			get
			{
				return new TexturePlayableOutput(UnityEngine.Playables.PlayableOutputHandle.Null);
			}
		}

		// Token: 0x06003496 RID: 13462 RVA: 0x000AB91C File Offset: 0x000A9B1C
		public static implicit operator UnityEngine.Playables.PlayableOutput(TexturePlayableOutput output)
		{
			return new UnityEngine.Playables.PlayableOutput(output.GetHandle());
		}

		// Token: 0x06003497 RID: 13463 RVA: 0x000AB93C File Offset: 0x000A9B3C
		public static explicit operator TexturePlayableOutput(UnityEngine.Playables.PlayableOutput output)
		{
			return new TexturePlayableOutput(output.GetHandle());
		}

		// Token: 0x06003498 RID: 13464 RVA: 0x000AB95C File Offset: 0x000A9B5C
		public RenderTexture GetTarget()
		{
			return TexturePlayableOutput.InternalGetTarget(ref this.m_Handle);
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x000AB979 File Offset: 0x000A9B79
		public void SetTarget(RenderTexture value)
		{
			TexturePlayableOutput.InternalSetTarget(ref this.m_Handle, value);
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x000AB98C File Offset: 0x000A9B8C
		public static RenderTexture InternalGetTarget(ref UnityEngine.Playables.PlayableOutputHandle output)
		{
			IntPtr intPtr = TexturePlayableOutput.InternalGetTargetDelegateField(ref output);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
		}

		// Token: 0x0600349B RID: 13467 RVA: 0x000AB9BF File Offset: 0x000A9BBF
		public static void InternalSetTarget(ref UnityEngine.Playables.PlayableOutputHandle output, RenderTexture target)
		{
			TexturePlayableOutput.InternalSetTargetDelegateField(ref output, IL2CPP.Il2CppObjectBaseToPtr(target));
		}

		// Token: 0x04002210 RID: 8720
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04002211 RID: 8721
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0;

		// Token: 0x04002212 RID: 8722
		[FieldOffset(0)]
		public UnityEngine.Playables.PlayableOutputHandle m_Handle;

		// Token: 0x04002213 RID: 8723
		private static readonly TexturePlayableOutput.InternalGetTargetDelegate InternalGetTargetDelegateField;

		// Token: 0x04002214 RID: 8724
		private static readonly TexturePlayableOutput.InternalSetTargetDelegate InternalSetTargetDelegateField;

		// Token: 0x020009B0 RID: 2480
		// (Invoke) Token: 0x0600349D RID: 13469
		private delegate IntPtr InternalGetTargetDelegate(IntPtr output);

		// Token: 0x020009B1 RID: 2481
		// (Invoke) Token: 0x0600349F RID: 13471
		private delegate void InternalSetTargetDelegate(IntPtr output, IntPtr target);
	}
}
