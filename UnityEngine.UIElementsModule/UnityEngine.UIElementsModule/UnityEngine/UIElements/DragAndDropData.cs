using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B1 RID: 433
	public class DragAndDropData : Object
	{
		// Token: 0x060017A9 RID: 6057 RVA: 0x0006FC6C File Offset: 0x0006DE6C
		[CallerCount(0)]
		public unsafe virtual Object GetGenericData(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DragAndDropData.NativeMethodInfoPtr_GetGenericData_Public_Abstract_Virtual_New_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060017AA RID: 6058 RVA: 0x0006FCE4 File Offset: 0x0006DEE4
		public unsafe virtual Object UnityEngine.UIElements.IDragAndDropData.userData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647850, XrefRangeEnd = 647852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropData.NativeMethodInfoPtr_UnityEngine_UIElements_IDragAndDropData_get_userData_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060017AB RID: 6059 RVA: 0x0006FD3C File Offset: 0x0006DF3C
		public unsafe virtual Object source
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DragAndDropData.NativeMethodInfoPtr_get_source_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x0006FDA0 File Offset: 0x0006DFA0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DragAndDropData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DragAndDropData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropData.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x0006FDEC File Offset: 0x0006DFEC
		// Note: this type is marked as 'beforefieldinit'.
		static DragAndDropData()
		{
			Il2CppClassPointerStore<DragAndDropData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DragAndDropData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DragAndDropData>.NativeClassPtr);
			DragAndDropData.NativeMethodInfoPtr_GetGenericData_Public_Abstract_Virtual_New_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropData>.NativeClassPtr, 100665971);
			DragAndDropData.NativeMethodInfoPtr_UnityEngine_UIElements_IDragAndDropData_get_userData_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropData>.NativeClassPtr, 100665972);
			DragAndDropData.NativeMethodInfoPtr_get_source_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropData>.NativeClassPtr, 100665973);
			DragAndDropData.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropData>.NativeClassPtr, 100665974);
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x000022B4 File Offset: 0x000004B4
		public DragAndDropData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001023 RID: 4131
		private static readonly IntPtr NativeMethodInfoPtr_GetGenericData_Public_Abstract_Virtual_New_Object_String_0;

		// Token: 0x04001024 RID: 4132
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IDragAndDropData_get_userData_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04001025 RID: 4133
		private static readonly IntPtr NativeMethodInfoPtr_get_source_Public_Abstract_Virtual_New_get_Object_0;

		// Token: 0x04001026 RID: 4134
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
