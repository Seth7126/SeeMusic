using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001AF RID: 431
	public class IDragAndDrop : Il2CppObjectBase
	{
		// Token: 0x0600179E RID: 6046 RVA: 0x0006F8FC File Offset: 0x0006DAFC
		[CallerCount(0)]
		public unsafe virtual void StartDrag(StartDragArgs args, Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(args));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDrop.NativeMethodInfoPtr_StartDrag_Public_Abstract_Virtual_New_Void_StartDragArgs_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x0006F978 File Offset: 0x0006DB78
		[CallerCount(0)]
		public unsafe virtual void UpdateDrag(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDrop.NativeMethodInfoPtr_UpdateDrag_Public_Abstract_Virtual_New_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x0006F9D8 File Offset: 0x0006DBD8
		[CallerCount(0)]
		public unsafe virtual void AcceptDrag()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDrop.NativeMethodInfoPtr_AcceptDrag_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x0006FA28 File Offset: 0x0006DC28
		[CallerCount(0)]
		public unsafe virtual void DragCleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDrop.NativeMethodInfoPtr_DragCleanup_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x0006FA78 File Offset: 0x0006DC78
		[CallerCount(0)]
		public unsafe virtual void SetVisualMode(DragVisualMode visualMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref visualMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDrop.NativeMethodInfoPtr_SetVisualMode_Public_Abstract_Virtual_New_Void_DragVisualMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060017A3 RID: 6051 RVA: 0x0006FAD8 File Offset: 0x0006DCD8
		public unsafe virtual DragAndDropData data
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDrop.NativeMethodInfoPtr_get_data_Public_Abstract_Virtual_New_get_DragAndDropData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DragAndDropData>(intPtr3) : null;
			}
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x0006FB3C File Offset: 0x0006DD3C
		// Note: this type is marked as 'beforefieldinit'.
		static IDragAndDrop()
		{
			Il2CppClassPointerStore<IDragAndDrop>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IDragAndDrop");
			IDragAndDrop.NativeMethodInfoPtr_StartDrag_Public_Abstract_Virtual_New_Void_StartDragArgs_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDrop>.NativeClassPtr, 100665964);
			IDragAndDrop.NativeMethodInfoPtr_UpdateDrag_Public_Abstract_Virtual_New_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDrop>.NativeClassPtr, 100665965);
			IDragAndDrop.NativeMethodInfoPtr_AcceptDrag_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDrop>.NativeClassPtr, 100665966);
			IDragAndDrop.NativeMethodInfoPtr_DragCleanup_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDrop>.NativeClassPtr, 100665967);
			IDragAndDrop.NativeMethodInfoPtr_SetVisualMode_Public_Abstract_Virtual_New_Void_DragVisualMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDrop>.NativeClassPtr, 100665968);
			IDragAndDrop.NativeMethodInfoPtr_get_data_Public_Abstract_Virtual_New_get_DragAndDropData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDrop>.NativeClassPtr, 100665969);
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IDragAndDrop(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400101C RID: 4124
		private static readonly IntPtr NativeMethodInfoPtr_StartDrag_Public_Abstract_Virtual_New_Void_StartDragArgs_Vector3_0;

		// Token: 0x0400101D RID: 4125
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDrag_Public_Abstract_Virtual_New_Void_Vector3_0;

		// Token: 0x0400101E RID: 4126
		private static readonly IntPtr NativeMethodInfoPtr_AcceptDrag_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400101F RID: 4127
		private static readonly IntPtr NativeMethodInfoPtr_DragCleanup_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04001020 RID: 4128
		private static readonly IntPtr NativeMethodInfoPtr_SetVisualMode_Public_Abstract_Virtual_New_Void_DragVisualMode_0;

		// Token: 0x04001021 RID: 4129
		private static readonly IntPtr NativeMethodInfoPtr_get_data_Public_Abstract_Virtual_New_get_DragAndDropData_0;
	}
}
