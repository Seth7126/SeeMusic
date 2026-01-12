using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x020009A1 RID: 2465
	[StructLayout(2)]
	public struct CameraPlayable
	{
		// Token: 0x06003452 RID: 13394 RVA: 0x000AB084 File Offset: 0x000A9284
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.Playables.PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003453 RID: 13395 RVA: 0x000AB0C8 File Offset: 0x000A92C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846718, XrefRangeEnd = 846725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(CameraPlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CameraPlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003454 RID: 13396 RVA: 0x000AB11C File Offset: 0x000A931C
		// Note: this type is marked as 'beforefieldinit'.
		static CameraPlayable()
		{
			Il2CppClassPointerStore<CameraPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.Playables", "CameraPlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraPlayable>.NativeClassPtr);
			CameraPlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraPlayable>.NativeClassPtr, "m_Handle");
			CameraPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraPlayable>.NativeClassPtr, 100667221);
			CameraPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CameraPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraPlayable>.NativeClassPtr, 100667222);
			CameraPlayable.GetCameraInternalDelegateField = IL2CPP.ResolveICall<CameraPlayable.GetCameraInternalDelegate>("UnityEngine.Experimental.Playables.CameraPlayable::GetCameraInternal");
			CameraPlayable.SetCameraInternalDelegateField = IL2CPP.ResolveICall<CameraPlayable.SetCameraInternalDelegate>("UnityEngine.Experimental.Playables.CameraPlayable::SetCameraInternal");
			CameraPlayable.InternalCreateCameraPlayableDelegateField = IL2CPP.ResolveICall<CameraPlayable.InternalCreateCameraPlayableDelegate>("UnityEngine.Experimental.Playables.CameraPlayable::InternalCreateCameraPlayable");
			CameraPlayable.ValidateTypeDelegateField = IL2CPP.ResolveICall<CameraPlayable.ValidateTypeDelegate>("UnityEngine.Experimental.Playables.CameraPlayable::ValidateType");
		}

		// Token: 0x06003455 RID: 13397 RVA: 0x000AB1C4 File Offset: 0x000A93C4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CameraPlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x06003456 RID: 13398 RVA: 0x000AB1D8 File Offset: 0x000A93D8
		public static CameraPlayable Create(UnityEngine.Playables.PlayableGraph graph, Camera camera)
		{
			UnityEngine.Playables.PlayableHandle playableHandle = CameraPlayable.CreateHandle(graph, camera);
			return new CameraPlayable(playableHandle);
		}

		// Token: 0x06003457 RID: 13399 RVA: 0x000AB1F8 File Offset: 0x000A93F8
		public static UnityEngine.Playables.PlayableHandle CreateHandle(UnityEngine.Playables.PlayableGraph graph, Camera camera)
		{
			UnityEngine.Playables.PlayableHandle @null = UnityEngine.Playables.PlayableHandle.Null;
			bool flag = !CameraPlayable.InternalCreateCameraPlayable(ref graph, camera, ref @null);
			UnityEngine.Playables.PlayableHandle playableHandle;
			if (flag)
			{
				playableHandle = UnityEngine.Playables.PlayableHandle.Null;
			}
			else
			{
				playableHandle = @null;
			}
			return playableHandle;
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x000AB22C File Offset: 0x000A942C
		public static implicit operator UnityEngine.Playables.Playable(CameraPlayable playable)
		{
			return new UnityEngine.Playables.Playable(playable.GetHandle());
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x000AB24C File Offset: 0x000A944C
		public static explicit operator CameraPlayable(UnityEngine.Playables.Playable playable)
		{
			return new CameraPlayable(playable.GetHandle());
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x000AB26C File Offset: 0x000A946C
		public Camera GetCamera()
		{
			return CameraPlayable.GetCameraInternal(ref this.m_Handle);
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x000AB289 File Offset: 0x000A9489
		public void SetCamera(Camera value)
		{
			CameraPlayable.SetCameraInternal(ref this.m_Handle, value);
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x000AB29C File Offset: 0x000A949C
		public static Camera GetCameraInternal(ref UnityEngine.Playables.PlayableHandle hdl)
		{
			IntPtr intPtr = CameraPlayable.GetCameraInternalDelegateField(ref hdl);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x000AB2CF File Offset: 0x000A94CF
		public static void SetCameraInternal(ref UnityEngine.Playables.PlayableHandle hdl, Camera camera)
		{
			CameraPlayable.SetCameraInternalDelegateField(ref hdl, IL2CPP.Il2CppObjectBaseToPtr(camera));
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x000AB2E8 File Offset: 0x000A94E8
		public static bool InternalCreateCameraPlayable(ref UnityEngine.Playables.PlayableGraph graph, Camera camera, ref UnityEngine.Playables.PlayableHandle handle)
		{
			return CameraPlayable.InternalCreateCameraPlayableDelegateField(ref graph, IL2CPP.Il2CppObjectBaseToPtr(camera), ref handle);
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x000AB305 File Offset: 0x000A9505
		public static bool ValidateType(ref UnityEngine.Playables.PlayableHandle hdl)
		{
			return CameraPlayable.ValidateTypeDelegateField(ref hdl);
		}

		// Token: 0x040021F9 RID: 8697
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x040021FA RID: 8698
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x040021FB RID: 8699
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CameraPlayable_0;

		// Token: 0x040021FC RID: 8700
		[FieldOffset(0)]
		public UnityEngine.Playables.PlayableHandle m_Handle;

		// Token: 0x040021FD RID: 8701
		private static readonly CameraPlayable.GetCameraInternalDelegate GetCameraInternalDelegateField;

		// Token: 0x040021FE RID: 8702
		private static readonly CameraPlayable.SetCameraInternalDelegate SetCameraInternalDelegateField;

		// Token: 0x040021FF RID: 8703
		private static readonly CameraPlayable.InternalCreateCameraPlayableDelegate InternalCreateCameraPlayableDelegateField;

		// Token: 0x04002200 RID: 8704
		private static readonly CameraPlayable.ValidateTypeDelegate ValidateTypeDelegateField;

		// Token: 0x020009A2 RID: 2466
		// (Invoke) Token: 0x06003461 RID: 13409
		private delegate IntPtr GetCameraInternalDelegate(IntPtr hdl);

		// Token: 0x020009A3 RID: 2467
		// (Invoke) Token: 0x06003463 RID: 13411
		private delegate void SetCameraInternalDelegate(IntPtr hdl, IntPtr camera);

		// Token: 0x020009A4 RID: 2468
		// (Invoke) Token: 0x06003465 RID: 13413
		private delegate bool InternalCreateCameraPlayableDelegate(IntPtr graph, IntPtr camera, IntPtr handle);

		// Token: 0x020009A5 RID: 2469
		// (Invoke) Token: 0x06003467 RID: 13415
		private delegate bool ValidateTypeDelegate(IntPtr hdl);
	}
}
