using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B6 RID: 438
	public sealed class DragAndDropArgs : ValueType
	{
		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x060017EC RID: 6124 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060017D2 RID: 6098 RVA: 0x00070A48 File Offset: 0x0006EC48
		public unsafe Object target
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropArgs.NativeMethodInfoPtr_set_target_Public_set_Void_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x060017D3 RID: 6099 RVA: 0x00070AA8 File Offset: 0x0006ECA8
		// (set) Token: 0x060017D4 RID: 6100 RVA: 0x00070B00 File Offset: 0x0006ED00
		public unsafe int insertAtIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropArgs.NativeMethodInfoPtr_get_insertAtIndex_Public_Virtual_Final_New_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 172954, RefRangeEnd = 172966, XrefRangeStart = 172954, XrefRangeEnd = 172966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropArgs.NativeMethodInfoPtr_set_insertAtIndex_Public_set_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x060017D5 RID: 6101 RVA: 0x00070B5C File Offset: 0x0006ED5C
		// (set) Token: 0x060017D6 RID: 6102 RVA: 0x00070BB4 File Offset: 0x0006EDB4
		public unsafe int parentId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropArgs.NativeMethodInfoPtr_get_parentId_Public_Virtual_Final_New_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 172974, RefRangeEnd = 172985, XrefRangeStart = 172974, XrefRangeEnd = 172985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropArgs.NativeMethodInfoPtr_set_parentId_Public_set_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x060017D7 RID: 6103 RVA: 0x00070C10 File Offset: 0x0006EE10
		// (set) Token: 0x060017D8 RID: 6104 RVA: 0x00070C68 File Offset: 0x0006EE68
		public unsafe int childIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropArgs.NativeMethodInfoPtr_get_childIndex_Public_Virtual_Final_New_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropArgs.NativeMethodInfoPtr_set_childIndex_Public_set_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x060017D9 RID: 6105 RVA: 0x00070CC4 File Offset: 0x0006EEC4
		// (set) Token: 0x060017DA RID: 6106 RVA: 0x00070D1C File Offset: 0x0006EF1C
		public unsafe DragAndDropPosition dragAndDropPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropArgs.NativeMethodInfoPtr_get_dragAndDropPosition_Public_Virtual_Final_New_get_DragAndDropPosition_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropArgs.NativeMethodInfoPtr_set_dragAndDropPosition_Public_set_Void_DragAndDropPosition_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x060017DB RID: 6107 RVA: 0x00070D78 File Offset: 0x0006EF78
		// (set) Token: 0x060017DC RID: 6108 RVA: 0x00070DD4 File Offset: 0x0006EFD4
		public unsafe IDragAndDropData dragAndDropData
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropArgs.NativeMethodInfoPtr_get_dragAndDropData_Public_Virtual_Final_New_get_IDragAndDropData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDragAndDropData>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropArgs.NativeMethodInfoPtr_set_dragAndDropData_Public_set_Void_IDragAndDropData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x00070E34 File Offset: 0x0006F034
		// Note: this type is marked as 'beforefieldinit'.
		static DragAndDropArgs()
		{
			Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DragAndDropArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr);
			DragAndDropArgs.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, "<target>k__BackingField");
			DragAndDropArgs.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, "<insertAtIndex>k__BackingField");
			DragAndDropArgs.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, "<parentId>k__BackingField");
			DragAndDropArgs.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, "<childIndex>k__BackingField");
			DragAndDropArgs.NativeFieldInfoPtr_field_Private_DragAndDropPosition_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, "<dragAndDropPosition>k__BackingField");
			DragAndDropArgs.NativeFieldInfoPtr_field_Private_IDragAndDropData_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, "<dragAndDropData>k__BackingField");
			DragAndDropArgs.NativeMethodInfoPtr_set_target_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, 100665994);
			DragAndDropArgs.NativeMethodInfoPtr_get_insertAtIndex_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, 100665995);
			DragAndDropArgs.NativeMethodInfoPtr_set_insertAtIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, 100665996);
			DragAndDropArgs.NativeMethodInfoPtr_get_parentId_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, 100665997);
			DragAndDropArgs.NativeMethodInfoPtr_set_parentId_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, 100665998);
			DragAndDropArgs.NativeMethodInfoPtr_get_childIndex_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, 100665999);
			DragAndDropArgs.NativeMethodInfoPtr_set_childIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, 100666000);
			DragAndDropArgs.NativeMethodInfoPtr_get_dragAndDropPosition_Public_Virtual_Final_New_get_DragAndDropPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, 100666001);
			DragAndDropArgs.NativeMethodInfoPtr_set_dragAndDropPosition_Public_set_Void_DragAndDropPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, 100666002);
			DragAndDropArgs.NativeMethodInfoPtr_get_dragAndDropData_Public_Virtual_Final_New_get_IDragAndDropData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, 100666003);
			DragAndDropArgs.NativeMethodInfoPtr_set_dragAndDropData_Public_set_Void_IDragAndDropData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr, 100666004);
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x0000679C File Offset: 0x0000499C
		public DragAndDropArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x00070FB8 File Offset: 0x0006F1B8
		public DragAndDropArgs()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DragAndDropArgs>.NativeClassPtr))
		{
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x060017E0 RID: 6112 RVA: 0x00070FCC File Offset: 0x0006F1CC
		// (set) Token: 0x060017E1 RID: 6113 RVA: 0x00071000 File Offset: 0x0006F200
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x060017E2 RID: 6114 RVA: 0x00071028 File Offset: 0x0006F228
		// (set) Token: 0x060017E3 RID: 6115 RVA: 0x00071050 File Offset: 0x0006F250
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x00071074 File Offset: 0x0006F274
		// (set) Token: 0x060017E5 RID: 6117 RVA: 0x0007109C File Offset: 0x0006F29C
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x060017E6 RID: 6118 RVA: 0x000710C0 File Offset: 0x0006F2C0
		// (set) Token: 0x060017E7 RID: 6119 RVA: 0x000710E8 File Offset: 0x0006F2E8
		public unsafe int field_Private_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x060017E8 RID: 6120 RVA: 0x0007110C File Offset: 0x0006F30C
		// (set) Token: 0x060017E9 RID: 6121 RVA: 0x00071134 File Offset: 0x0006F334
		public unsafe DragAndDropPosition field_Private_DragAndDropPosition_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_DragAndDropPosition_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_DragAndDropPosition_0)) = value;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x060017EA RID: 6122 RVA: 0x00071158 File Offset: 0x0006F358
		// (set) Token: 0x060017EB RID: 6123 RVA: 0x0007118C File Offset: 0x0006F38C
		public unsafe IDragAndDropData field_Private_IDragAndDropData_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_IDragAndDropData_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDragAndDropData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragAndDropArgs.NativeFieldInfoPtr_field_Private_IDragAndDropData_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001043 RID: 4163
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04001044 RID: 4164
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04001045 RID: 4165
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x04001046 RID: 4166
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x04001047 RID: 4167
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DragAndDropPosition_0;

		// Token: 0x04001048 RID: 4168
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDragAndDropData_0;

		// Token: 0x04001049 RID: 4169
		private static readonly IntPtr NativeMethodInfoPtr_set_target_Public_set_Void_Object_0;

		// Token: 0x0400104A RID: 4170
		private static readonly IntPtr NativeMethodInfoPtr_get_insertAtIndex_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400104B RID: 4171
		private static readonly IntPtr NativeMethodInfoPtr_set_insertAtIndex_Public_set_Void_Int32_0;

		// Token: 0x0400104C RID: 4172
		private static readonly IntPtr NativeMethodInfoPtr_get_parentId_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400104D RID: 4173
		private static readonly IntPtr NativeMethodInfoPtr_set_parentId_Public_set_Void_Int32_0;

		// Token: 0x0400104E RID: 4174
		private static readonly IntPtr NativeMethodInfoPtr_get_childIndex_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400104F RID: 4175
		private static readonly IntPtr NativeMethodInfoPtr_set_childIndex_Public_set_Void_Int32_0;

		// Token: 0x04001050 RID: 4176
		private static readonly IntPtr NativeMethodInfoPtr_get_dragAndDropPosition_Public_Virtual_Final_New_get_DragAndDropPosition_0;

		// Token: 0x04001051 RID: 4177
		private static readonly IntPtr NativeMethodInfoPtr_set_dragAndDropPosition_Public_set_Void_DragAndDropPosition_0;

		// Token: 0x04001052 RID: 4178
		private static readonly IntPtr NativeMethodInfoPtr_get_dragAndDropData_Public_Virtual_Final_New_get_IDragAndDropData_0;

		// Token: 0x04001053 RID: 4179
		private static readonly IntPtr NativeMethodInfoPtr_set_dragAndDropData_Public_set_Void_IDragAndDropData_0;
	}
}
