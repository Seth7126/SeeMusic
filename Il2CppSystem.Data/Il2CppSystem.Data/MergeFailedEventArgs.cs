using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000072 RID: 114
	public class MergeFailedEventArgs : EventArgs
	{
		// Token: 0x060009D7 RID: 2519 RVA: 0x0003A7E0 File Offset: 0x000389E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695705, RefRangeEnd = 695706, XrefRangeStart = 695699, XrefRangeEnd = 695705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MergeFailedEventArgs(DataTable table, string conflict)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MergeFailedEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(conflict);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MergeFailedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_DataTable_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x0003A85C File Offset: 0x00038A5C
		public unsafe string Conflict
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MergeFailedEventArgs.NativeMethodInfoPtr_get_Conflict_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0003A8A8 File Offset: 0x00038AA8
		// Note: this type is marked as 'beforefieldinit'.
		static MergeFailedEventArgs()
		{
			Il2CppClassPointerStore<MergeFailedEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "MergeFailedEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MergeFailedEventArgs>.NativeClassPtr);
			MergeFailedEventArgs.NativeFieldInfoPtr_field_Private_DataTable_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MergeFailedEventArgs>.NativeClassPtr, "<Table>k__BackingField");
			MergeFailedEventArgs.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MergeFailedEventArgs>.NativeClassPtr, "<Conflict>k__BackingField");
			MergeFailedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_DataTable_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MergeFailedEventArgs>.NativeClassPtr, 100664853);
			MergeFailedEventArgs.NativeMethodInfoPtr_get_Conflict_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MergeFailedEventArgs>.NativeClassPtr, 100664854);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		public MergeFailedEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x0003A928 File Offset: 0x00038B28
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x0003A95C File Offset: 0x00038B5C
		public unsafe DataTable field_Private_DataTable_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MergeFailedEventArgs.NativeFieldInfoPtr_field_Private_DataTable_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MergeFailedEventArgs.NativeFieldInfoPtr_field_Private_DataTable_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x0003A984 File Offset: 0x00038B84
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x0003A9AD File Offset: 0x00038BAD
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MergeFailedEventArgs.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MergeFailedEventArgs.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000849 RID: 2121
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DataTable_0;

		// Token: 0x0400084A RID: 2122
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400084B RID: 2123
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataTable_String_0;

		// Token: 0x0400084C RID: 2124
		private static readonly IntPtr NativeMethodInfoPtr_get_Conflict_Public_get_String_0;
	}
}
