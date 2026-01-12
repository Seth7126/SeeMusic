using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace VideoKit.Utilities
{
	// Token: 0x0200002A RID: 42
	public sealed class SharedSignal : Object
	{
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00009408 File Offset: 0x00007608
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00009458 File Offset: 0x00007658
		public unsafe bool signaled
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedSignal.NativeMethodInfoPtr_get_signaled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedSignal.NativeMethodInfoPtr_set_signaled_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x000094AC File Offset: 0x000076AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110163, XrefRangeEnd = 1110167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnSignal(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedSignal.NativeMethodInfoPtr_add_OnSignal_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00009508 File Offset: 0x00007708
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110167, XrefRangeEnd = 1110171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnSignal(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedSignal.NativeMethodInfoPtr_remove_OnSignal_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00009564 File Offset: 0x00007764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110171, XrefRangeEnd = 1110179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SharedSignal(int count)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedSignal.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x000095C4 File Offset: 0x000077C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1110183, RefRangeEnd = 1110185, XrefRangeStart = 1110179, XrefRangeEnd = 1110183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Signal(Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SharedSignal.NativeMethodInfoPtr_Signal_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00009620 File Offset: 0x00007820
		// Note: this type is marked as 'beforefieldinit'.
		static SharedSignal()
		{
			Il2CppClassPointerStore<SharedSignal>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Utilities", "SharedSignal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr);
			SharedSignal.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr, "<signaled>k__BackingField");
			SharedSignal.NativeFieldInfoPtr_OnSignal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr, "OnSignal");
			SharedSignal.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr, "count");
			SharedSignal.NativeFieldInfoPtr_record = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr, "record");
			SharedSignal.NativeMethodInfoPtr_get_signaled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr, 100663432);
			SharedSignal.NativeMethodInfoPtr_set_signaled_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr, 100663433);
			SharedSignal.NativeMethodInfoPtr_add_OnSignal_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr, 100663434);
			SharedSignal.NativeMethodInfoPtr_remove_OnSignal_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr, 100663435);
			SharedSignal.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr, 100663436);
			SharedSignal.NativeMethodInfoPtr_Signal_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SharedSignal>.NativeClassPtr, 100663437);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000030C0 File Offset: 0x000012C0
		public SharedSignal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00009718 File Offset: 0x00007918
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00009740 File Offset: 0x00007940
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedSignal.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedSignal.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00009764 File Offset: 0x00007964
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x00009798 File Offset: 0x00007998
		public unsafe Action OnSignal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedSignal.NativeFieldInfoPtr_OnSignal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedSignal.NativeFieldInfoPtr_OnSignal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x000097C0 File Offset: 0x000079C0
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x000097E8 File Offset: 0x000079E8
		public unsafe int count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedSignal.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedSignal.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000980C File Offset: 0x00007A0C
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x00009840 File Offset: 0x00007A40
		public unsafe HashSet<Object> record
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedSignal.NativeFieldInfoPtr_record);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SharedSignal.NativeFieldInfoPtr_record), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeFieldInfoPtr_OnSignal;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeFieldInfoPtr_record;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_get_signaled_Public_get_Boolean_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_set_signaled_Private_set_Void_Boolean_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_add_OnSignal_Public_add_Void_Action_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnSignal_Public_rem_Void_Action_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_Signal_Public_Void_Object_0;
	}
}
