using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000034 RID: 52
	public class IMediaPlayer : Il2CppObjectBase
	{
		// Token: 0x06000560 RID: 1376 RVA: 0x0001BBBC File Offset: 0x00019DBC
		[CallerCount(0)]
		public unsafe virtual void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaPlayer.NativeMethodInfoPtr_OnEnable_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0001BC0C File Offset: 0x00019E0C
		[CallerCount(0)]
		public unsafe virtual void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaPlayer.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0001BC5C File Offset: 0x00019E5C
		[CallerCount(0)]
		public unsafe virtual void EndUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaPlayer.NativeMethodInfoPtr_EndUpdate_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001BCAC File Offset: 0x00019EAC
		[CallerCount(0)]
		public unsafe virtual void BeginRender()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaPlayer.NativeMethodInfoPtr_BeginRender_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0001BCFC File Offset: 0x00019EFC
		[CallerCount(0)]
		public unsafe virtual void Render()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaPlayer.NativeMethodInfoPtr_Render_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0001BD4C File Offset: 0x00019F4C
		[CallerCount(0)]
		public unsafe virtual IntPtr GetNativePlayerHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaPlayer.NativeMethodInfoPtr_GetNativePlayerHandle_Public_Abstract_Virtual_New_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001BDA8 File Offset: 0x00019FA8
		// Note: this type is marked as 'beforefieldinit'.
		static IMediaPlayer()
		{
			Il2CppClassPointerStore<IMediaPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "IMediaPlayer");
			IMediaPlayer.NativeMethodInfoPtr_OnEnable_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaPlayer>.NativeClassPtr, 100663950);
			IMediaPlayer.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaPlayer>.NativeClassPtr, 100663951);
			IMediaPlayer.NativeMethodInfoPtr_EndUpdate_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaPlayer>.NativeClassPtr, 100663952);
			IMediaPlayer.NativeMethodInfoPtr_BeginRender_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaPlayer>.NativeClassPtr, 100663953);
			IMediaPlayer.NativeMethodInfoPtr_Render_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaPlayer>.NativeClassPtr, 100663954);
			IMediaPlayer.NativeMethodInfoPtr_GetNativePlayerHandle_Public_Abstract_Virtual_New_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaPlayer>.NativeClassPtr, 100663955);
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0001BE46 File Offset: 0x0001A046
		public IMediaPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400045F RID: 1119
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000460 RID: 1120
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000461 RID: 1121
		private static readonly IntPtr NativeMethodInfoPtr_EndUpdate_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000462 RID: 1122
		private static readonly IntPtr NativeMethodInfoPtr_BeginRender_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000463 RID: 1123
		private static readonly IntPtr NativeMethodInfoPtr_Render_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000464 RID: 1124
		private static readonly IntPtr NativeMethodInfoPtr_GetNativePlayerHandle_Public_Abstract_Virtual_New_IntPtr_0;
	}
}
