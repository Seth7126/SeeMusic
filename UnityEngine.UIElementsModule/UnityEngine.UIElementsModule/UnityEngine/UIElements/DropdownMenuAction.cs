using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000023 RID: 35
	public class DropdownMenuAction : DropdownMenuItem
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00008FE4 File Offset: 0x000071E4
		public unsafe DropdownMenuAction.Status status
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenuAction.NativeMethodInfoPtr_set_status_Private_set_Void_Status_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00009038 File Offset: 0x00007238
		public unsafe DropdownMenuEventInfo eventInfo
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenuAction.NativeMethodInfoPtr_set_eventInfo_Private_set_Void_DropdownMenuEventInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00009094 File Offset: 0x00007294
		public unsafe Object userData
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenuAction.NativeMethodInfoPtr_set_userData_Private_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000090F0 File Offset: 0x000072F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621775, XrefRangeEnd = 621780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DropdownMenuAction(string actionName, Action<DropdownMenuAction> actionCallback, Func<DropdownMenuAction, DropdownMenuAction.Status> actionStatusCallback, Object userData = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(actionName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actionCallback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actionStatusCallback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenuAction.NativeMethodInfoPtr__ctor_Public_Void_String_Action_1_DropdownMenuAction_Func_2_DropdownMenuAction_Status_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000919C File Offset: 0x0000739C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621781, RefRangeEnd = 621782, XrefRangeStart = 621780, XrefRangeEnd = 621781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateActionStatus(DropdownMenuEventInfo eventInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenuAction.NativeMethodInfoPtr_UpdateActionStatus_Public_Void_DropdownMenuEventInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000091F8 File Offset: 0x000073F8
		// Note: this type is marked as 'beforefieldinit'.
		static DropdownMenuAction()
		{
			Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DropdownMenuAction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr);
			DropdownMenuAction.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr, "<name>k__BackingField");
			DropdownMenuAction.NativeFieldInfoPtr_field_Private_Status_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr, "<status>k__BackingField");
			DropdownMenuAction.NativeFieldInfoPtr_field_Private_DropdownMenuEventInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr, "<eventInfo>k__BackingField");
			DropdownMenuAction.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr, "<userData>k__BackingField");
			DropdownMenuAction.NativeFieldInfoPtr_actionCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr, "actionCallback");
			DropdownMenuAction.NativeFieldInfoPtr_actionStatusCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr, "actionStatusCallback");
			DropdownMenuAction.NativeMethodInfoPtr_set_status_Private_set_Void_Status_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr, 100663468);
			DropdownMenuAction.NativeMethodInfoPtr_set_eventInfo_Private_set_Void_DropdownMenuEventInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr, 100663469);
			DropdownMenuAction.NativeMethodInfoPtr_set_userData_Private_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr, 100663470);
			DropdownMenuAction.NativeMethodInfoPtr__ctor_Public_Void_String_Action_1_DropdownMenuAction_Func_2_DropdownMenuAction_Status_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr, 100663471);
			DropdownMenuAction.NativeMethodInfoPtr_UpdateActionStatus_Public_Void_DropdownMenuEventInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenuAction>.NativeClassPtr, 100663472);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00008F88 File Offset: 0x00007188
		public DropdownMenuAction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00009304 File Offset: 0x00007504
		// (set) Token: 0x06000190 RID: 400 RVA: 0x0000932D File Offset: 0x0000752D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00009354 File Offset: 0x00007554
		// (set) Token: 0x06000192 RID: 402 RVA: 0x0000937C File Offset: 0x0000757C
		public unsafe DropdownMenuAction.Status field_Private_Status_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_field_Private_Status_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_field_Private_Status_0)) = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000193 RID: 403 RVA: 0x000093A0 File Offset: 0x000075A0
		// (set) Token: 0x06000194 RID: 404 RVA: 0x000093D4 File Offset: 0x000075D4
		public unsafe DropdownMenuEventInfo field_Private_DropdownMenuEventInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_field_Private_DropdownMenuEventInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DropdownMenuEventInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_field_Private_DropdownMenuEventInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000195 RID: 405 RVA: 0x000093FC File Offset: 0x000075FC
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00009430 File Offset: 0x00007630
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00009458 File Offset: 0x00007658
		// (set) Token: 0x06000198 RID: 408 RVA: 0x0000948C File Offset: 0x0000768C
		public unsafe Action<DropdownMenuAction> actionCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_actionCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DropdownMenuAction>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_actionCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000199 RID: 409 RVA: 0x000094B4 File Offset: 0x000076B4
		// (set) Token: 0x0600019A RID: 410 RVA: 0x000094E8 File Offset: 0x000076E8
		public unsafe Func<DropdownMenuAction, DropdownMenuAction.Status> actionStatusCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_actionStatusCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DropdownMenuAction, DropdownMenuAction.Status>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuAction.NativeFieldInfoPtr_actionStatusCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00003789 File Offset: 0x00001989
		public string name
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00009510 File Offset: 0x00007710
		public static DropdownMenuAction.Status AlwaysEnabled(DropdownMenuAction a)
		{
			return DropdownMenuAction.Status.Normal;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00009524 File Offset: 0x00007724
		public static DropdownMenuAction.Status AlwaysDisabled(DropdownMenuAction a)
		{
			return DropdownMenuAction.Status.Disabled;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00003789 File Offset: 0x00001989
		public void Execute()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Status_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DropdownMenuEventInfo_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeFieldInfoPtr_actionCallback;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeFieldInfoPtr_actionStatusCallback;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_set_status_Private_set_Void_Status_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_set_eventInfo_Private_set_Void_DropdownMenuEventInfo_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_set_userData_Private_set_Void_Object_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Action_1_DropdownMenuAction_Func_2_DropdownMenuAction_Status_Object_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_UpdateActionStatus_Public_Void_DropdownMenuEventInfo_0;

		// Token: 0x02000024 RID: 36
		[Flags]
		public enum Status
		{
			// Token: 0x0400010C RID: 268
			None = 0,
			// Token: 0x0400010D RID: 269
			Normal = 1,
			// Token: 0x0400010E RID: 270
			Disabled = 2,
			// Token: 0x0400010F RID: 271
			Checked = 4,
			// Token: 0x04000110 RID: 272
			Hidden = 8
		}
	}
}
