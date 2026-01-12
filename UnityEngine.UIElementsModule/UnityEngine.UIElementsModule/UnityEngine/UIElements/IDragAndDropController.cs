using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B2 RID: 434
	public class IDragAndDropController<TArgs> : Il2CppObjectBase
	{
		// Token: 0x060017AF RID: 6063 RVA: 0x0006FE6C File Offset: 0x0006E06C
		[CallerCount(0)]
		public unsafe virtual bool CanStartDrag(IEnumerable<int> itemIndices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(itemIndices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDropController<TArgs>.NativeMethodInfoPtr_CanStartDrag_Public_Abstract_Virtual_New_Boolean_IEnumerable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x0006FEE0 File Offset: 0x0006E0E0
		[CallerCount(0)]
		public unsafe virtual StartDragArgs SetupDragAndDrop(IEnumerable<int> itemIndices, bool skipText = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(itemIndices);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipText;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDropController<TArgs>.NativeMethodInfoPtr_SetupDragAndDrop_Public_Abstract_Virtual_New_StartDragArgs_IEnumerable_1_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new StartDragArgs(intPtr);
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x0006FF60 File Offset: 0x0006E160
		[CallerCount(0)]
		public unsafe virtual DragVisualMode HandleDragAndDrop(TArgs args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TArgs).IsValueType)
				{
					TArgs targs = args;
					intPtr = ((targs is string) ? IL2CPP.ManagedStringToIl2Cpp(targs as string) : IL2CPP.Il2CppObjectBaseToPtr(targs as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref args;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDropController<TArgs>.NativeMethodInfoPtr_HandleDragAndDrop_Public_Abstract_Virtual_New_DragVisualMode_TArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x00070010 File Offset: 0x0006E210
		[CallerCount(0)]
		public unsafe virtual void OnDrop(TArgs args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TArgs).IsValueType)
				{
					TArgs targs = args;
					intPtr = ((targs is string) ? IL2CPP.ManagedStringToIl2Cpp(targs as string) : IL2CPP.Il2CppObjectBaseToPtr(targs as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref args;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDropController<TArgs>.NativeMethodInfoPtr_OnDrop_Public_Abstract_Virtual_New_Void_TArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x000700B4 File Offset: 0x0006E2B4
		[CallerCount(0)]
		public unsafe virtual void DragCleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDropController<TArgs>.NativeMethodInfoPtr_DragCleanup_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x00070104 File Offset: 0x0006E304
		[CallerCount(0)]
		public unsafe virtual IEnumerable<int> GetSortedSelectedIds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDropController<TArgs>.NativeMethodInfoPtr_GetSortedSelectedIds_Public_Abstract_Virtual_New_IEnumerable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x00070168 File Offset: 0x0006E368
		// Note: this type is marked as 'beforefieldinit'.
		static IDragAndDropController()
		{
			Il2CppClassPointerStore<IDragAndDropController<TArgs>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IDragAndDropController`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArgs>.NativeClassPtr)) })).TypeHandle.value);
			IDragAndDropController<TArgs>.NativeMethodInfoPtr_CanStartDrag_Public_Abstract_Virtual_New_Boolean_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDropController<TArgs>>.NativeClassPtr, 100665975);
			IDragAndDropController<TArgs>.NativeMethodInfoPtr_SetupDragAndDrop_Public_Abstract_Virtual_New_StartDragArgs_IEnumerable_1_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDropController<TArgs>>.NativeClassPtr, 100665976);
			IDragAndDropController<TArgs>.NativeMethodInfoPtr_HandleDragAndDrop_Public_Abstract_Virtual_New_DragVisualMode_TArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDropController<TArgs>>.NativeClassPtr, 100665977);
			IDragAndDropController<TArgs>.NativeMethodInfoPtr_OnDrop_Public_Abstract_Virtual_New_Void_TArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDropController<TArgs>>.NativeClassPtr, 100665978);
			IDragAndDropController<TArgs>.NativeMethodInfoPtr_DragCleanup_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDropController<TArgs>>.NativeClassPtr, 100665979);
			IDragAndDropController<TArgs>.NativeMethodInfoPtr_GetSortedSelectedIds_Public_Abstract_Virtual_New_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDropController<TArgs>>.NativeClassPtr, 100665980);
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IDragAndDropController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001027 RID: 4135
		private static readonly IntPtr NativeMethodInfoPtr_CanStartDrag_Public_Abstract_Virtual_New_Boolean_IEnumerable_1_Int32_0;

		// Token: 0x04001028 RID: 4136
		private static readonly IntPtr NativeMethodInfoPtr_SetupDragAndDrop_Public_Abstract_Virtual_New_StartDragArgs_IEnumerable_1_Int32_Boolean_0;

		// Token: 0x04001029 RID: 4137
		private static readonly IntPtr NativeMethodInfoPtr_HandleDragAndDrop_Public_Abstract_Virtual_New_DragVisualMode_TArgs_0;

		// Token: 0x0400102A RID: 4138
		private static readonly IntPtr NativeMethodInfoPtr_OnDrop_Public_Abstract_Virtual_New_Void_TArgs_0;

		// Token: 0x0400102B RID: 4139
		private static readonly IntPtr NativeMethodInfoPtr_DragCleanup_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400102C RID: 4140
		private static readonly IntPtr NativeMethodInfoPtr_GetSortedSelectedIds_Public_Abstract_Virtual_New_IEnumerable_1_Int32_0;
	}
}
