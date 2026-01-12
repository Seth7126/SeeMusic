using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x020001DB RID: 475
	[StructLayout(2)]
	public struct RenderBuffer
	{
		// Token: 0x06000969 RID: 2409 RVA: 0x0001DF74 File Offset: 0x0001C174
		// Note: this type is marked as 'beforefieldinit'.
		static RenderBuffer()
		{
			Il2CppClassPointerStore<RenderBuffer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "RenderBuffer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderBuffer>.NativeClassPtr);
			RenderBuffer.NativeFieldInfoPtr_m_RenderTextureInstanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderBuffer>.NativeClassPtr, "m_RenderTextureInstanceID");
			RenderBuffer.NativeFieldInfoPtr_m_BufferPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderBuffer>.NativeClassPtr, "m_BufferPtr");
			RenderBuffer.SetLoadAction_InjectedDelegateField = IL2CPP.ResolveICall<RenderBuffer.SetLoadAction_InjectedDelegate>("UnityEngine.RenderBuffer::SetLoadAction_Injected");
			RenderBuffer.SetStoreAction_InjectedDelegateField = IL2CPP.ResolveICall<RenderBuffer.SetStoreAction_InjectedDelegate>("UnityEngine.RenderBuffer::SetStoreAction_Injected");
			RenderBuffer.GetLoadAction_InjectedDelegateField = IL2CPP.ResolveICall<RenderBuffer.GetLoadAction_InjectedDelegate>("UnityEngine.RenderBuffer::GetLoadAction_Injected");
			RenderBuffer.GetStoreAction_InjectedDelegateField = IL2CPP.ResolveICall<RenderBuffer.GetStoreAction_InjectedDelegate>("UnityEngine.RenderBuffer::GetStoreAction_Injected");
			RenderBuffer.GetNativeRenderBufferPtr_InjectedDelegateField = IL2CPP.ResolveICall<RenderBuffer.GetNativeRenderBufferPtr_InjectedDelegate>("UnityEngine.RenderBuffer::GetNativeRenderBufferPtr_Injected");
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0001E017 File Offset: 0x0001C217
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RenderBuffer>.NativeClassPtr, ref this));
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x0001E02C File Offset: 0x0001C22C
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x0001E044 File Offset: 0x0001C244
		public UnityEngine.Rendering.RenderBufferLoadAction loadAction
		{
			get
			{
				return this.GetLoadAction();
			}
			set
			{
				this.SetLoadAction(value);
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x0001E050 File Offset: 0x0001C250
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x0001E068 File Offset: 0x0001C268
		public UnityEngine.Rendering.RenderBufferStoreAction storeAction
		{
			get
			{
				return this.GetStoreAction();
			}
			set
			{
				this.SetStoreAction(value);
			}
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0001E073 File Offset: 0x0001C273
		public void SetLoadAction(UnityEngine.Rendering.RenderBufferLoadAction action)
		{
			RenderBuffer.SetLoadAction_Injected(ref this, action);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0001E07C File Offset: 0x0001C27C
		public void SetStoreAction(UnityEngine.Rendering.RenderBufferStoreAction action)
		{
			RenderBuffer.SetStoreAction_Injected(ref this, action);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0001E085 File Offset: 0x0001C285
		public UnityEngine.Rendering.RenderBufferLoadAction GetLoadAction()
		{
			return RenderBuffer.GetLoadAction_Injected(ref this);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0001E08D File Offset: 0x0001C28D
		public UnityEngine.Rendering.RenderBufferStoreAction GetStoreAction()
		{
			return RenderBuffer.GetStoreAction_Injected(ref this);
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0001E095 File Offset: 0x0001C295
		public IntPtr GetNativeRenderBufferPtr()
		{
			return RenderBuffer.GetNativeRenderBufferPtr_Injected(ref this);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0001E09D File Offset: 0x0001C29D
		public static void SetLoadAction_Injected(ref RenderBuffer _unity_self, UnityEngine.Rendering.RenderBufferLoadAction action)
		{
			RenderBuffer.SetLoadAction_InjectedDelegateField(ref _unity_self, action);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0001E0B1 File Offset: 0x0001C2B1
		public static void SetStoreAction_Injected(ref RenderBuffer _unity_self, UnityEngine.Rendering.RenderBufferStoreAction action)
		{
			RenderBuffer.SetStoreAction_InjectedDelegateField(ref _unity_self, action);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0001E0C5 File Offset: 0x0001C2C5
		public static UnityEngine.Rendering.RenderBufferLoadAction GetLoadAction_Injected(ref RenderBuffer _unity_self)
		{
			return RenderBuffer.GetLoadAction_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0001E0D5 File Offset: 0x0001C2D5
		public static UnityEngine.Rendering.RenderBufferStoreAction GetStoreAction_Injected(ref RenderBuffer _unity_self)
		{
			return RenderBuffer.GetStoreAction_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0001E0E5 File Offset: 0x0001C2E5
		public static IntPtr GetNativeRenderBufferPtr_Injected(ref RenderBuffer _unity_self)
		{
			return RenderBuffer.GetNativeRenderBufferPtr_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderTextureInstanceID;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeFieldInfoPtr_m_BufferPtr;

		// Token: 0x040005DD RID: 1501
		[FieldOffset(0)]
		public int m_RenderTextureInstanceID;

		// Token: 0x040005DE RID: 1502
		[FieldOffset(8)]
		public IntPtr m_BufferPtr;

		// Token: 0x040005DF RID: 1503
		private static readonly RenderBuffer.SetLoadAction_InjectedDelegate SetLoadAction_InjectedDelegateField;

		// Token: 0x040005E0 RID: 1504
		private static readonly RenderBuffer.SetStoreAction_InjectedDelegate SetStoreAction_InjectedDelegateField;

		// Token: 0x040005E1 RID: 1505
		private static readonly RenderBuffer.GetLoadAction_InjectedDelegate GetLoadAction_InjectedDelegateField;

		// Token: 0x040005E2 RID: 1506
		private static readonly RenderBuffer.GetStoreAction_InjectedDelegate GetStoreAction_InjectedDelegateField;

		// Token: 0x040005E3 RID: 1507
		private static readonly RenderBuffer.GetNativeRenderBufferPtr_InjectedDelegate GetNativeRenderBufferPtr_InjectedDelegateField;

		// Token: 0x020001DC RID: 476
		// (Invoke) Token: 0x0600097A RID: 2426
		private delegate void SetLoadAction_InjectedDelegate(IntPtr _unity_self, UnityEngine.Rendering.RenderBufferLoadAction action);

		// Token: 0x020001DD RID: 477
		// (Invoke) Token: 0x0600097C RID: 2428
		private delegate void SetStoreAction_InjectedDelegate(IntPtr _unity_self, UnityEngine.Rendering.RenderBufferStoreAction action);

		// Token: 0x020001DE RID: 478
		// (Invoke) Token: 0x0600097E RID: 2430
		private delegate UnityEngine.Rendering.RenderBufferLoadAction GetLoadAction_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x020001DF RID: 479
		// (Invoke) Token: 0x06000980 RID: 2432
		private delegate UnityEngine.Rendering.RenderBufferStoreAction GetStoreAction_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x020001E0 RID: 480
		// (Invoke) Token: 0x06000982 RID: 2434
		private delegate IntPtr GetNativeRenderBufferPtr_InjectedDelegate(IntPtr _unity_self);
	}
}
