using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000037 RID: 55
	public class IBufferedDisplay : Il2CppObjectBase
	{
		// Token: 0x0600056D RID: 1389 RVA: 0x0001BFDC File Offset: 0x0001A1DC
		[CallerCount(0)]
		public unsafe virtual long UpdateBufferedDisplay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBufferedDisplay.NativeMethodInfoPtr_UpdateBufferedDisplay_Public_Abstract_Virtual_New_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001C038 File Offset: 0x0001A238
		[CallerCount(0)]
		public unsafe virtual BufferedFramesState GetBufferedFramesState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBufferedDisplay.NativeMethodInfoPtr_GetBufferedFramesState_Public_Abstract_Virtual_New_BufferedFramesState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001C094 File Offset: 0x0001A294
		[CallerCount(0)]
		public unsafe virtual void SetSlaves(Il2CppReferenceArray<IBufferedDisplay> slaves)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slaves);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBufferedDisplay.NativeMethodInfoPtr_SetSlaves_Public_Abstract_Virtual_New_Void_Il2CppReferenceArray_1_IBufferedDisplay_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001C0F8 File Offset: 0x0001A2F8
		[CallerCount(0)]
		public unsafe virtual void SetBufferedDisplayMode(BufferedFrameSelectionMode mode, IBufferedDisplay master = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(master);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBufferedDisplay.NativeMethodInfoPtr_SetBufferedDisplayMode_Public_Abstract_Virtual_New_Void_BufferedFrameSelectionMode_IBufferedDisplay_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001C170 File Offset: 0x0001A370
		[CallerCount(0)]
		public unsafe virtual void SetBufferedDisplayOptions(bool pauseOnPrerollComplete)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pauseOnPrerollComplete;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBufferedDisplay.NativeMethodInfoPtr_SetBufferedDisplayOptions_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001C1D0 File Offset: 0x0001A3D0
		// Note: this type is marked as 'beforefieldinit'.
		static IBufferedDisplay()
		{
			Il2CppClassPointerStore<IBufferedDisplay>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "IBufferedDisplay");
			IBufferedDisplay.NativeMethodInfoPtr_UpdateBufferedDisplay_Public_Abstract_Virtual_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBufferedDisplay>.NativeClassPtr, 100663959);
			IBufferedDisplay.NativeMethodInfoPtr_GetBufferedFramesState_Public_Abstract_Virtual_New_BufferedFramesState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBufferedDisplay>.NativeClassPtr, 100663960);
			IBufferedDisplay.NativeMethodInfoPtr_SetSlaves_Public_Abstract_Virtual_New_Void_Il2CppReferenceArray_1_IBufferedDisplay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBufferedDisplay>.NativeClassPtr, 100663961);
			IBufferedDisplay.NativeMethodInfoPtr_SetBufferedDisplayMode_Public_Abstract_Virtual_New_Void_BufferedFrameSelectionMode_IBufferedDisplay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBufferedDisplay>.NativeClassPtr, 100663962);
			IBufferedDisplay.NativeMethodInfoPtr_SetBufferedDisplayOptions_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBufferedDisplay>.NativeClassPtr, 100663963);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001BE46 File Offset: 0x0001A046
		public IBufferedDisplay(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000471 RID: 1137
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBufferedDisplay_Public_Abstract_Virtual_New_Int64_0;

		// Token: 0x04000472 RID: 1138
		private static readonly IntPtr NativeMethodInfoPtr_GetBufferedFramesState_Public_Abstract_Virtual_New_BufferedFramesState_0;

		// Token: 0x04000473 RID: 1139
		private static readonly IntPtr NativeMethodInfoPtr_SetSlaves_Public_Abstract_Virtual_New_Void_Il2CppReferenceArray_1_IBufferedDisplay_0;

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeMethodInfoPtr_SetBufferedDisplayMode_Public_Abstract_Virtual_New_Void_BufferedFrameSelectionMode_IBufferedDisplay_0;

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeMethodInfoPtr_SetBufferedDisplayOptions_Public_Abstract_Virtual_New_Void_Boolean_0;
	}
}
