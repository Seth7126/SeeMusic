using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B4 RID: 436
	public sealed class StartDragArgs : ValueType
	{
		// Token: 0x060017B7 RID: 6071 RVA: 0x00070244 File Offset: 0x0006E444
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647852, XrefRangeEnd = 647855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StartDragArgs(string title, DragVisualMode visualMode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref visualMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StartDragArgs.NativeMethodInfoPtr__ctor_Public_Void_String_DragVisualMode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060017B8 RID: 6072 RVA: 0x000702C0 File Offset: 0x0006E4C0
		public unsafe string title
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StartDragArgs.NativeMethodInfoPtr_get_title_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x060017B9 RID: 6073 RVA: 0x00070310 File Offset: 0x0006E510
		public unsafe DragVisualMode visualMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StartDragArgs.NativeMethodInfoPtr_get_visualMode_Public_get_DragVisualMode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x060017BA RID: 6074 RVA: 0x00070368 File Offset: 0x0006E568
		// (set) Token: 0x060017BB RID: 6075 RVA: 0x000703C4 File Offset: 0x0006E5C4
		public unsafe Hashtable genericData
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StartDragArgs.NativeMethodInfoPtr_get_genericData_Internal_get_Hashtable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StartDragArgs.NativeMethodInfoPtr_set_genericData_Private_set_Void_Hashtable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x060017BC RID: 6076 RVA: 0x00070424 File Offset: 0x0006E624
		// (set) Token: 0x060017BD RID: 6077 RVA: 0x00070480 File Offset: 0x0006E680
		public unsafe IEnumerable<Object> unityObjectReferences
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StartDragArgs.NativeMethodInfoPtr_get_unityObjectReferences_Internal_get_IEnumerable_1_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StartDragArgs.NativeMethodInfoPtr_set_unityObjectReferences_Private_set_Void_IEnumerable_1_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x000704E0 File Offset: 0x0006E6E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647855, XrefRangeEnd = 647861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGenericData(string key, Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StartDragArgs.NativeMethodInfoPtr_SetGenericData_Public_Void_String_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x00070558 File Offset: 0x0006E758
		// Note: this type is marked as 'beforefieldinit'.
		static StartDragArgs()
		{
			Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StartDragArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr);
			StartDragArgs.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, "<title>k__BackingField");
			StartDragArgs.NativeFieldInfoPtr_field_Private_DragVisualMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, "<visualMode>k__BackingField");
			StartDragArgs.NativeFieldInfoPtr_field_Private_Hashtable_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, "<genericData>k__BackingField");
			StartDragArgs.NativeFieldInfoPtr_field_Private_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, "<unityObjectReferences>k__BackingField");
			StartDragArgs.NativeMethodInfoPtr__ctor_Public_Void_String_DragVisualMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, 100665981);
			StartDragArgs.NativeMethodInfoPtr_get_title_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, 100665982);
			StartDragArgs.NativeMethodInfoPtr_get_visualMode_Public_get_DragVisualMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, 100665983);
			StartDragArgs.NativeMethodInfoPtr_get_genericData_Internal_get_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, 100665984);
			StartDragArgs.NativeMethodInfoPtr_set_genericData_Private_set_Void_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, 100665985);
			StartDragArgs.NativeMethodInfoPtr_get_unityObjectReferences_Internal_get_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, 100665986);
			StartDragArgs.NativeMethodInfoPtr_set_unityObjectReferences_Private_set_Void_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, 100665987);
			StartDragArgs.NativeMethodInfoPtr_SetGenericData_Public_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr, 100665988);
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x0000679C File Offset: 0x0000499C
		public StartDragArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x00070678 File Offset: 0x0006E878
		public StartDragArgs()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StartDragArgs>.NativeClassPtr))
		{
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x060017C2 RID: 6082 RVA: 0x0007068C File Offset: 0x0006E88C
		// (set) Token: 0x060017C3 RID: 6083 RVA: 0x000706B5 File Offset: 0x0006E8B5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StartDragArgs.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StartDragArgs.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x060017C4 RID: 6084 RVA: 0x000706DC File Offset: 0x0006E8DC
		// (set) Token: 0x060017C5 RID: 6085 RVA: 0x00070704 File Offset: 0x0006E904
		public unsafe DragVisualMode field_Private_DragVisualMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StartDragArgs.NativeFieldInfoPtr_field_Private_DragVisualMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StartDragArgs.NativeFieldInfoPtr_field_Private_DragVisualMode_0)) = value;
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x060017C6 RID: 6086 RVA: 0x00070728 File Offset: 0x0006E928
		// (set) Token: 0x060017C7 RID: 6087 RVA: 0x0007075C File Offset: 0x0006E95C
		public unsafe Hashtable field_Private_Hashtable_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StartDragArgs.NativeFieldInfoPtr_field_Private_Hashtable_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StartDragArgs.NativeFieldInfoPtr_field_Private_Hashtable_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060017C8 RID: 6088 RVA: 0x00070784 File Offset: 0x0006E984
		// (set) Token: 0x060017C9 RID: 6089 RVA: 0x000707B8 File Offset: 0x0006E9B8
		public unsafe IEnumerable<Object> field_Private_IEnumerable_1_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StartDragArgs.NativeFieldInfoPtr_field_Private_IEnumerable_1_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StartDragArgs.NativeFieldInfoPtr_field_Private_IEnumerable_1_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x000707DD File Offset: 0x0006E9DD
		public void SetUnityObjectReferences(IEnumerable<Object> references)
		{
			this.unityObjectReferences = references;
		}

		// Token: 0x04001032 RID: 4146
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04001033 RID: 4147
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DragVisualMode_0;

		// Token: 0x04001034 RID: 4148
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Hashtable_0;

		// Token: 0x04001035 RID: 4149
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IEnumerable_1_Object_0;

		// Token: 0x04001036 RID: 4150
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_DragVisualMode_0;

		// Token: 0x04001037 RID: 4151
		private static readonly IntPtr NativeMethodInfoPtr_get_title_Public_get_String_0;

		// Token: 0x04001038 RID: 4152
		private static readonly IntPtr NativeMethodInfoPtr_get_visualMode_Public_get_DragVisualMode_0;

		// Token: 0x04001039 RID: 4153
		private static readonly IntPtr NativeMethodInfoPtr_get_genericData_Internal_get_Hashtable_0;

		// Token: 0x0400103A RID: 4154
		private static readonly IntPtr NativeMethodInfoPtr_set_genericData_Private_set_Void_Hashtable_0;

		// Token: 0x0400103B RID: 4155
		private static readonly IntPtr NativeMethodInfoPtr_get_unityObjectReferences_Internal_get_IEnumerable_1_Object_0;

		// Token: 0x0400103C RID: 4156
		private static readonly IntPtr NativeMethodInfoPtr_set_unityObjectReferences_Private_set_Void_IEnumerable_1_Object_0;

		// Token: 0x0400103D RID: 4157
		private static readonly IntPtr NativeMethodInfoPtr_SetGenericData_Public_Void_String_Object_0;
	}
}
